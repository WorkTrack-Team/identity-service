# Identity.Contracts

Слой контрактов для публичного API и интеграционных событий.

## Назначение

Слой `Contracts` содержит:
- **Integration Events** - события, которые публикуются для других микросервисов через message broker
- **Public DTOs** - DTOs для публичного API, которые могут использоваться другими сервисами
- **API Contracts** - контракты для внешних интеграций

## Структура

```
Identity.Contracts/
├── Events/              # Интеграционные события
│   └── ProductCreatedIntegrationEvent.cs
├── DTOs/                # Публичные DTOs
│   └── ProductResponseDto.cs
└── README.md
```

## Использование

### Integration Events

Интеграционные события публикуются через message broker (Kafka, RabbitMQ) и потребляются другими микросервисами:

```csharp
// Публикация события
var integrationEvent = new ProductCreatedIntegrationEvent(
    productId: product.Id,
    productName: product.Name,
    amount: product.Price.Amount,
    currency: product.Price.Currency,
    createdAt: product.CreatedAt);

await eventPublisher.PublishAsync(integrationEvent);
```

### Public DTOs

Публичные DTOs используются в API endpoints, которые могут быть вызваны другими сервисами:

```csharp
// В Endpoint
var response = new ProductResponseDto(
    id: product.Id,
    name: product.Name,
    amount: product.Price.Amount,
    currency: product.Price.Currency,
    createdAt: product.CreatedAt,
    updatedAt: product.UpdatedAt);

return Ok(response);
```

## Принципы

1. **Независимость от Domain** - Contracts не должны зависеть от Domain слоя
2. **Версионирование** - при изменении контрактов необходимо учитывать обратную совместимость
3. **Минимализм** - только публичные данные, без внутренней логики
4. **Иммутабельность** - все контракты должны быть immutable (record types)
