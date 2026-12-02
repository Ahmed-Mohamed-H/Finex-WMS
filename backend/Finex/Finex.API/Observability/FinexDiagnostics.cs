using System.Diagnostics;
using System.Diagnostics.Metrics;
using Finex.Application.Common.Observability;

namespace Finex.API.Observability;

public static class FinexDiagnostics
{
    public const string ServiceName = FinexTelemetry.ServiceName;
    public const string BackgroundWorkersSourceName = FinexTelemetry.BackgroundWorkersSourceName;

    public static readonly string ServiceVersion = FinexTelemetry.ServiceVersion;

    public static readonly ActivitySource ActivitySource = FinexTelemetry.ActivitySource;

    public static readonly ActivitySource BackgroundActivitySource = FinexTelemetry.BackgroundActivitySource;

    public static readonly Meter Meter = FinexTelemetry.Meter;

    public static readonly Counter<long> SecurityViolationsCounter = Meter.CreateCounter<long>(
        name: "finex.security.violations",
        unit: "{violation}",
        description: "Counts HMAC signature failures, replay attacks, and timestamp drifts.");

    public static readonly Counter<long> VerifiedRequestsCounter = Meter.CreateCounter<long>(
        name: "finex.security.verified_requests",
        unit: "{request}",
        description: "Counts successfully authenticated HMAC requests.");

    public static readonly Counter<long> UnhandledExceptionsCounter = Meter.CreateCounter<long>(
        name: "finex.exceptions.unhandled",
        unit: "{exception}",
        description: "Counts unhandled server exceptions caught by GlobalExceptionHandler.");
}