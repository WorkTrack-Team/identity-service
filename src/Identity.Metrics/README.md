# Identity.Metrics

⚠️ **ВНИМАНИЕ**: Этот проект был вынесен в отдельный NuGet пакет `WorkTrack.Metrics`.

## Текущее состояние

Проект оставлен в шаблоне как **референс** для разработки пакета `WorkTrack.Metrics`. 

**В сгенерированных проектах этот проект НЕ создается** - вместо него используется пакет `WorkTrack.Metrics`.

## Структура (референс)

- `Cache/` - метрики для кэширования
  - `CacheMetricsConstants.cs` - константы для метрик
  - `CacheMetrics.cs` - класс метрик с Meter, Counters и Histogram

## Миграция

После создания пакета `WorkTrack.Metrics`:
1. ✅ Пакет уже добавлен в `Identity.Infrastructure.csproj`
2. ✅ `CachedRepository.cs` уже использует `using WorkTrack.Metrics.Cache;`
3. Этот проект можно удалить из шаблона (оставить только как референс для разработки пакета)

## Использование в пакете WorkTrack.Metrics

См. `/Users/mike/RiderProjects/WorkTrack/WorkTrack.Metrics/src/WorkTrack.Metrics/` для актуальной реализации.
