# Identity.FunctionalTests

Функциональные (E2E) тесты для проверки работы API end-to-end.

## Назначение

Функциональные тесты проверяют:
- Полный flow запросов через API
- Работу всех слоев вместе
- Корректность ответов API
- Интеграцию с внешними сервисами
- Сценарии использования

## Примеры тестов

### Тест создания продукта через API

```csharp
public class ProductApiFunctionalTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public ProductApiFunctionalTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task CreateProduct_ShouldReturnCreatedProduct()
    {
        // Arrange
        var request = new CreateProductCommand("Product", 100m, "USD");

        // Act
        HttpResponseMessage response = await _client.PostAsJsonAsync("/api/products", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        ProductResponseDto? product = await response.Content.ReadFromJsonAsync<ProductResponseDto>();
        product.Should().NotBeNull();
        product!.Name.Should().Be("Product");
    }
}
```

## Запуск тестов

Функциональные тесты требуют запущенного приложения или TestHost:

```bash
dotnet test tests/Identity.FunctionalTests
```
