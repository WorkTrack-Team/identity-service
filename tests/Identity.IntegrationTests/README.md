# Identity.IntegrationTests

Интеграционные тесты для проверки взаимодействия между слоями и внешними зависимостями.

## Назначение

Интеграционные тесты проверяют:
- Взаимодействие с базой данных (PostgreSQL через Testcontainers)
- Взаимодействие с Redis (через Testcontainers)
- Работу репозиториев с реальной БД
- Работу UnitOfWork
- Интеграцию с внешними сервисами

## Примеры тестов

### Тест репозитория с реальной БД

```csharp
public class ProductRepositoryIntegrationTests : IClassFixture<DatabaseFixture>
{
    [Fact]
    public async Task AddAsync_ShouldSaveProductToDatabase()
    {
        // Arrange
        using var context = _fixture.CreateDbContext();
        var repository = new ProductRepository(context);
        var product = new Product(...);

        // Act
        await repository.AddAsync(product);
        await context.SaveChangesAsync();

        // Assert
        var savedProduct = await repository.GetByIdAsync(product.Id);
        savedProduct.Should().NotBeNull();
    }
}
```

### Тест с Testcontainers

```csharp
public class DatabaseIntegrationTests : IAsyncLifetime
{
    private readonly PostgreSqlContainer _postgresContainer;

    public DatabaseIntegrationTests()
    {
        _postgresContainer = new PostgreSqlBuilder()
            .WithImage("postgres:16-alpine")
            .Build();
    }

    public async Task InitializeAsync()
    {
        await _postgresContainer.StartAsync();
    }

    public async Task DisposeAsync()
    {
        await _postgresContainer.DisposeAsync();
    }
}
```

## Запуск тестов

Интеграционные тесты требуют Docker для работы Testcontainers:

```bash
dotnet test tests/Identity.IntegrationTests
```
