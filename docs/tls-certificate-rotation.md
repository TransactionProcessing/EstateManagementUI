# TLS certificate rotation

The Blazor Server host calls `ConfigureTransactionProcessingHttps()` at startup.
TransactionProcessing.CertificateDefaults 2026.12.4 loaded the configured
certificate once. Kestrel does not watch the PFX used by that setup.
Version 2026.12.5 provides shared, opt-in rotation.

## Deployment

Enable rotation through the deployment environment or a configuration provider
using the following keys. No application settings file changes are required.

| Environment variable | Value |
| --- | --- |
| `ServiceOptions__KestrelOptions__ReloadEnabled` | `true` |
| `ServiceOptions__KestrelOptions__ReloadBeforeExpiry` | `01:00:00` (default, one hour) |

The existing `ServiceOptions:KestrelOptions:Path` and `Password` values
continue to identify the PFX and its password. Keep the password in the
deployment secret provider. Enable rotation before starting the service.

Renew the certificate externally and atomically replace the file at the
configured path, preserving service read access. The shared package checks
every five seconds once the active certificate enters the configured expiry
window. It accepts a valid replacement with a matching private key, verified
supplied chain and later expiry. Failed loads retain the active certificate
and are retried. Changes outside the window are ignored until the window opens.

If the password changes, the running configuration provider must supply the
updated value. Environment variables generally require a restart to change.
For uninterrupted rotation, retain the password or use a refreshable secret
provider. For PEM deployments, switch the directory containing the chain and
matching key atomically.

New TLS handshakes use the replacement after a successful reload. Existing
connections remain usable, including Blazor circuits. TLS session resumption
can retain authentication state from an earlier session.

Monitor reload warnings and certificate expiry. If renewal never succeeds,
new clients can reject the expired certificate. Check file permissions,
password and chain validity, then replace the file again. If rotation is
disabled or the configuration cannot refresh, use a rolling restart after
installing the renewed certificate.

Rotation applies to shared Kestrel HTTPS defaults for HTTP/1.1 and HTTP/2.
Explicit endpoint certificates have their own configuration. HTTP/3 does not
support the callback used by the package, so configure HTTP/1.1 or HTTP/2 for
listeners relying on rotation.

## Verification

`CertificateRotationTests` starts a local Kestrel HTTPS listener, replaces
the PFX with invalid data, removes it, and then installs a renewed certificate.
It verifies the certificate presented on fresh connections and continued use
of an existing connection. The test uses generated self-signed certificates
and a test-only validation callback.
