using System.Net;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TransactionProcessing.CertificateDefaults;
using Xunit;

namespace EstateManagementUI.BlazorServer.Tests.Common;

public class CertificateRotationTests {
    [Fact]
    public async Task RenewedPfxIsPresentedAfterInvalidAndMissingFiles() {
        string directory = Directory.CreateTempSubdirectory("estate-tls-").FullName;
        string path = Path.Combine(directory, "server.pfx");
        const string password = "test-password";
        using X509Certificate2 original = CreateCertificate("original", 10);
        using X509Certificate2 renewed = CreateCertificate("renewed", 30);
        try {
            await File.WriteAllBytesAsync(path, original.Export(X509ContentType.Pfx, password));
            var builder = WebApplication.CreateBuilder();
            builder.Configuration.AddInMemoryCollection(new Dictionary<string, string?> {
                ["ServiceOptions:KestrelOptions:Path"] = path,
                ["ServiceOptions:KestrelOptions:Password"] = password,
                ["ServiceOptions:KestrelOptions:ReloadEnabled"] = "true",
                ["ServiceOptions:KestrelOptions:ReloadBeforeExpiry"] = "30.00:00:00"
            });
            builder.WebHost.UseUrls("https://127.0.0.1:0");
            builder.WebHost.ConfigureTransactionProcessingHttps();
            await using var app = builder.Build();
            app.MapGet("/", () => "ok");
            await app.StartAsync();
            string address = app.Services.GetRequiredService<IServer>().Features
                .Get<IServerAddressesFeature>()!.Addresses.Single();

            string? existingThumbprint = null;
            int existingHandshakes = 0;
            using HttpClient existing = CreateClient(thumbprint => {
                existingThumbprint = thumbprint;
                existingHandshakes++;
            });
            Assert.Equal("ok", await existing.GetStringAsync(address));
            Assert.Equal(original.Thumbprint, existingThumbprint);

            await File.WriteAllBytesAsync(path, [1, 2, 3]);
            await Task.Delay(TimeSpan.FromSeconds(7));
            Assert.Equal(original.Thumbprint, await GetThumbprintAsync(address));
            File.Delete(path);
            await Task.Delay(TimeSpan.FromSeconds(6));
            Assert.Equal(original.Thumbprint, await GetThumbprintAsync(address));

            string replacement = Path.Combine(directory, "replacement.pfx");
            await File.WriteAllBytesAsync(replacement, renewed.Export(X509ContentType.Pfx, password));
            File.Move(replacement, path, true);
            using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(25));
            string? presented;
            do {
                presented = await GetThumbprintAsync(address);
                if (presented != renewed.Thumbprint)
                    await Task.Delay(TimeSpan.FromMilliseconds(500), timeout.Token);
            } while (presented != renewed.Thumbprint);

            Assert.Equal("ok", await existing.GetStringAsync(address));
            Assert.Equal(1, existingHandshakes);
            Assert.Equal(original.Thumbprint, existingThumbprint);
            await app.StopAsync();
        } finally {
            Directory.Delete(directory, true);
        }
    }

    private static X509Certificate2 CreateCertificate(string name, int days) {
        using RSA key = RSA.Create(2048);
        var request = new CertificateRequest($"CN={name}", key, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
        request.CertificateExtensions.Add(new X509BasicConstraintsExtension(false, false, 0, true));
        request.CertificateExtensions.Add(new X509KeyUsageExtension(X509KeyUsageFlags.DigitalSignature, true));
        return request.CreateSelfSigned(DateTimeOffset.UtcNow.AddMinutes(-1), DateTimeOffset.UtcNow.AddDays(days));
    }

    private static HttpClient CreateClient(Action<string> onCertificate) {
        // The generated test certificates are self-signed. Capture the certificate on each handshake.
        return new HttpClient(new SocketsHttpHandler {
            SslOptions = new System.Net.Security.SslClientAuthenticationOptions {
                AllowTlsResume = false,
                RemoteCertificateValidationCallback = (_, certificate, _, _) => {
                    if (certificate is null) return false;
                    onCertificate(certificate.GetCertHashString());
                    return true;
                }
            }
        });
    }

    private static async Task<string?> GetThumbprintAsync(string address) {
        string? thumbprint = null;
        using HttpClient client = CreateClient(value => thumbprint = value);
        await client.GetStringAsync(address);
        return thumbprint;
    }
}
