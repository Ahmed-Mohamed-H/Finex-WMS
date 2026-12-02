using System.Diagnostics;
using System.Diagnostics.Metrics;

namespace Finex.Application.Common.Observability;

public static class FinexTelemetry
{
    public const string ServiceName = "Finex.WMS.API";
    public const string BackgroundWorkersSourceName = "Finex.WMS.API.BackgroundWorkers";

    public static readonly string ServiceVersion =
        typeof(FinexTelemetry).Assembly.GetName().Version?.ToString(3) ?? "1.0.0";

    public static readonly ActivitySource ActivitySource = new(ServiceName, ServiceVersion);

    public static readonly ActivitySource BackgroundActivitySource = new(BackgroundWorkersSourceName, ServiceVersion);

    public static readonly Meter Meter = new(ServiceName, ServiceVersion);
}