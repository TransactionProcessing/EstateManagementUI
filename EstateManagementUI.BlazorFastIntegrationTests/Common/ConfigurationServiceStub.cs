using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;

namespace EstateManagementUI.IntegrationTests.Common;

/// <summary>
/// Small in-process implementation of the configuration-service GET endpoint used by the UI.
/// </summary>
public sealed class ConfigurationServiceStub : IAsyncDisposable
{
    public const string ServiceId = "EstateManagementUI.IntegrationTest";
    public const string ApiKey = "fast-integration-tests";

    private readonly HttpListener _listener = new();
    private readonly CancellationTokenSource _stop = new();
    private Task? _serveTask;

    public Uri BaseAddress { get; private set; } = null!;

    public async Task StartAsync()
    {
        if (_serveTask is not null)
        {
            return;
        }

        var portListener = new TcpListener(IPAddress.Loopback, 0);
        portListener.Start();
        var port = ((IPEndPoint)portListener.LocalEndpoint).Port;
        portListener.Stop();

        BaseAddress = new Uri($"http://127.0.0.1:{port}/");
        _listener.Prefixes.Add(BaseAddress.AbsoluteUri);
        _listener.Start();
        _serveTask = ServeAsync(_stop.Token);

        // Ensure the listener is accepting requests before the app process starts.
        using var client = new HttpClient();
        using var response = await client.GetAsync(new Uri(BaseAddress, "__ready"));
        response.EnsureSuccessStatusCode();
    }

    public async ValueTask DisposeAsync()
    {
        _stop.Cancel();
        _listener.Close();

        if (_serveTask is not null)
        {
            try
            {
                await _serveTask;
            }
            catch (HttpListenerException)
            {
                // Closing the listener unblocks GetContextAsync during shutdown.
            }
            catch (ObjectDisposedException)
            {
                // Closing the listener unblocks GetContextAsync during shutdown.
            }
        }

        _stop.Dispose();
    }

    private async Task ServeAsync(CancellationToken cancellationToken)
    {
        while (!cancellationToken.IsCancellationRequested)
        {
            HttpListenerContext context;
            try
            {
                context = await _listener.GetContextAsync();
            }
            catch (HttpListenerException) when (cancellationToken.IsCancellationRequested)
            {
                break;
            }
            catch (ObjectDisposedException) when (cancellationToken.IsCancellationRequested)
            {
                break;
            }

            await RespondAsync(context, cancellationToken);
        }
    }

    private static async Task RespondAsync(HttpListenerContext context, CancellationToken cancellationToken)
    {
        if (context.Request.Url?.AbsolutePath == "/__ready")
        {
            context.Response.StatusCode = (int)HttpStatusCode.OK;
            context.Response.Close();
            return;
        }

        var expectedPath = $"/api/v1/configuration/{ServiceId}";
        if (!string.Equals(context.Request.HttpMethod, "GET", StringComparison.OrdinalIgnoreCase) ||
            !string.Equals(context.Request.Url?.AbsolutePath, expectedPath, StringComparison.Ordinal))
        {
            context.Response.StatusCode = (int)HttpStatusCode.NotFound;
            context.Response.Close();
            return;
        }

        // These are test-only values. The fast-test app uses in-memory backend services;
        // the URLs are only needed for configuration consumers such as health checks.
        var configuration = new
        {
            AppSettings = new
            {
                EstateReportingApi = "http://127.0.0.1:5011",
                TransactionProcessorApi = "http://127.0.0.1:5002",
                FileProcessorApi = "http://127.0.0.1:5009",
                SecurityService = "https://127.0.0.1:5001"
            },
            HealthMonitoring = new {
                                                     Service = new  {
                                                         ServiceId = "estate-management-ui",
                                                         Name = "Estate Management UI",
}
                                                 }
        };
        var json = JsonSerializer.Serialize(configuration);
        var body = Encoding.UTF8.GetBytes(json);
        context.Response.StatusCode = (int)HttpStatusCode.OK;
        context.Response.ContentType = "application/json";
        context.Response.ContentLength64 = body.Length;
        await context.Response.OutputStream.WriteAsync(body, cancellationToken);
        context.Response.Close();
    }
}
