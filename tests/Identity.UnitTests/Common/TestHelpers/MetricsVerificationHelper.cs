namespace Identity.UnitTests.Common.TestHelpers;

using Moq;
using WorkTrack.Monitoring.Metrics;

/// <summary>
/// Helper методы для проверки метрик в тестах.
/// </summary>
internal static class MetricsVerificationHelper
{
    /// <summary>
    /// Проверяет, что метрика успеха была вызвана.
    /// </summary>
    /// <param name="metricsMock">Mock метрик.</param>
    /// <param name="metricName">Имя метрики.</param>
    public static void VerifySuccessMetric(Mock<IWorkTrackMetrics> metricsMock, string metricName)
    {
        metricsMock.Verify(
            x => x.IncrementCounter(
                metricName,
                It.Is<object>(o => o.ToString()!.Contains("success"))),
            Times.Once);
    }

    /// <summary>
    /// Проверяет, что метрика ошибки была вызвана с указанной причиной.
    /// </summary>
    /// <param name="metricsMock">Mock метрик.</param>
    /// <param name="metricName">Имя метрики.</param>
    /// <param name="reason">Причина ошибки (например, "not_found", "tenant_not_found").</param>
    public static void VerifyErrorMetric(Mock<IWorkTrackMetrics> metricsMock, string metricName, string reason)
    {
        metricsMock.Verify(
            x => x.IncrementCounter(
                metricName,
                It.Is<object>(o => o.ToString()!.Contains("error") && o.ToString()!.Contains(reason))),
            Times.Once);
    }

    /// <summary>
    /// Проверяет, что метрика была вызвана с указанным статусом.
    /// </summary>
    /// <param name="metricsMock">Mock метрик.</param>
    /// <param name="metricName">Имя метрики.</param>
    /// <param name="status">Статус (например, "success", "error", "not_found").</param>
    public static void VerifyMetricWithStatus(Mock<IWorkTrackMetrics> metricsMock, string metricName, string status)
    {
        metricsMock.Verify(
            x => x.IncrementCounter(
                metricName,
                It.Is<object>(o => o.ToString()!.Contains(status))),
            Times.Once);
    }

    /// <summary>
    /// Проверяет, что метрика не была вызвана.
    /// </summary>
    /// <param name="metricsMock">Mock метрик.</param>
    /// <param name="metricName">Имя метрики.</param>
    public static void VerifyMetricNotCalled(Mock<IWorkTrackMetrics> metricsMock, string metricName)
    {
        metricsMock.Verify(
            x => x.IncrementCounter(
                metricName,
                It.IsAny<object>()),
            Times.Never);
    }
}
