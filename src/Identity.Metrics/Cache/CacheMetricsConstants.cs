namespace Identity.Metrics.Cache;

/// <summary>
/// Константы для метрик кэширования.
/// </summary>
public static class CacheMetricsConstants
{
    /// <summary>
    /// Название Meter для метрик кэша.
    /// </summary>
    public const string MeterName = "Identity.Cache";

    /// <summary>
    /// Версия Meter.
    /// </summary>
    public const string MeterVersion = "1.0.0";

    /// <summary>
    /// Названия метрик.
    /// </summary>
    public static class MetricNames
    {
        /// <summary>
        /// Счетчик попаданий в кэш.
        /// </summary>
        public const string CacheHits = "cache.hits.total";

        /// <summary>
        /// Счетчик промахов кэша.
        /// </summary>
        public const string CacheMisses = "cache.misses.total";

        /// <summary>
        /// Гистограмма задержки доступа к кэшу.
        /// </summary>
        public const string CacheLatency = "cache.latency";

        /// <summary>
        /// Счетчик ошибок кэша.
        /// </summary>
        public const string CacheErrors = "cache.errors.total";
    }

    /// <summary>
    /// Единицы измерения метрик.
    /// </summary>
    public static class Units
    {
        /// <summary>
        /// Единица измерения для счетчиков.
        /// </summary>
        public const string Count = "count";

        /// <summary>
        /// Единица измерения для времени (миллисекунды).
        /// </summary>
        public const string Milliseconds = "ms";
    }

    /// <summary>
    /// Названия тегов для метрик.
    /// </summary>
    public static class TagNames
    {
        /// <summary>
        /// Тег типа сущности.
        /// </summary>
        public const string EntityType = "entity_type";

        /// <summary>
        /// Тег операции.
        /// </summary>
        public const string Operation = "operation";

        /// <summary>
        /// Тег результата (hit/miss).
        /// </summary>
        public const string Result = "result";
    }

    /// <summary>
    /// Значения тега результата.
    /// </summary>
    public static class ResultValues
    {
        /// <summary>
        /// Попадание в кэш.
        /// </summary>
        public const string Hit = "hit";

        /// <summary>
        /// Промах кэша.
        /// </summary>
        public const string Miss = "miss";
    }

    /// <summary>
    /// Названия операций кэширования.
    /// </summary>
    public static class Operations
    {
        /// <summary>
        /// Операция получения по идентификатору.
        /// </summary>
        public const string GetById = "GetById";

        /// <summary>
        /// Операция получения списка.
        /// </summary>
        public const string List = "List";

        /// <summary>
        /// Операция получения первого или значения по умолчанию.
        /// </summary>
        public const string FirstOrDefault = "FirstOrDefault";
    }
}
