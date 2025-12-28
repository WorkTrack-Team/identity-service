using System.Data.Common;

namespace Identity.Infrastructure.Metrics;

using Microsoft.EntityFrameworkCore;
using Persistence;
using WorkTrack.Metrics.Database;

/// <summary>
/// Провайдер для получения количества активных подключений к PostgreSQL через EF Core.
/// </summary>
/// <param name="dbContext">Контекст базы данных.</param>
public class EfCoreDatabaseConnectionProvider(ApplicationDbContext dbContext)
    : IDatabaseConnectionProvider
{
    /// <summary>
    /// Получает количество активных подключений к базе данных PostgreSQL синхронно.
    /// </summary>
    /// <returns>Количество активных подключений.</returns>
    public long GetActiveConnectionsCount()
    {
        try
        {
            DbConnection connection = dbContext.Database.GetDbConnection();
            if (connection.State == System.Data.ConnectionState.Open)
            {
                // Получаем количество активных подключений через SQL запрос синхронно
                using DbCommand command = connection.CreateCommand();
                command.CommandText = "SELECT count(*) FROM pg_stat_activity WHERE datname = current_database()";
                object? result = command.ExecuteScalar();
                return Convert.ToInt64(result, System.Globalization.CultureInfo.InvariantCulture);
            }
        }
        catch (Exception)
        {
            // В случае ошибки (например, проблемы с подключением или SQL запросом) возвращаем 0
            // Используем общий Exception, так как ExecuteScalar может выбросить различные типы исключений
        }

        return 0;
    }

    /// <summary>
    /// Получает количество активных подключений к базе данных PostgreSQL асинхронно.
    /// </summary>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Задача, представляющая асинхронную операцию. Результат содержит количество активных подключений.</returns>
    public async Task<long> GetActiveConnectionsCountAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            DbConnection connection = dbContext.Database.GetDbConnection();
            if (connection.State == System.Data.ConnectionState.Open)
            {
                // Получаем количество активных подключений через SQL запрос асинхронно
                await using DbCommand command = connection.CreateCommand();
                command.CommandText = "SELECT count(*) FROM pg_stat_activity WHERE datname = current_database()";
                object? result = await command.ExecuteScalarAsync(cancellationToken);
                return Convert.ToInt64(result, System.Globalization.CultureInfo.InvariantCulture);
            }
        }
        catch (Exception)
        {
            // В случае ошибки (например, проблемы с подключением или SQL запросом) возвращаем 0
            // Используем общий Exception, так как ExecuteScalar может выбросить различные типы исключений
        }

        return 0;
    }
}
