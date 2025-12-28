namespace Identity.Metrics.Cache;

using System.Diagnostics.Metrics;

/// <summary>
/// Метрики для кэширования.
/// </summary>
public static class CacheMetrics
{
    private static readonly Meter _meter = new (CacheMetricsConstants.MeterName, CacheMetricsConstants.MeterVersion);

    /// <summary>
    /// Счетчик попаданий в кэш.
    /// </summary>
    public static readonly Counter<long> CacheHits = _meter.CreateCounter<long>(
        CacheMetricsConstants.MetricNames.CacheHits,
        CacheMetricsConstants.Units.Count,
        "Total number of cache hits");

    /// <summary>
    /// Счетчик промахов кэша.
    /// </summary>
    public static readonly Counter<long> CacheMisses = _meter.CreateCounter<long>(
        CacheMetricsConstants.MetricNames.CacheMisses,
        CacheMetricsConstants.Units.Count,
        "Total number of cache misses");

    /// <summary>
    /// Гистограмма задержки доступа к кэшу.
    /// </summary>
    public static readonly Histogram<double> CacheLatency = _meter.CreateHistogram<double>(
        CacheMetricsConstants.MetricNames.CacheLatency,
        CacheMetricsConstants.Units.Milliseconds,
        "Cache access latency in milliseconds");

    /// <summary>
    /// Счетчик ошибок кэша.
    /// </summary>
    public static readonly Counter<long> CacheErrors = _meter.CreateCounter<long>(
        CacheMetricsConstants.MetricNames.CacheErrors,
        CacheMetricsConstants.Units.Count,
        "Total number of cache errors");
}
