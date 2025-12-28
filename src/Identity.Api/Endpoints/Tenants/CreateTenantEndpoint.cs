namespace Identity.Api.Endpoints.Tenants;

using Ardalis.GuardClauses;
using FastEndpoints;

using MediatR;
using Application.DTOs;
using Identity.Application.Features.Tenants.Commands.CreateTenant;
using Requests;

/// <summary>
/// API endpoint для создания нового арендатора.
/// </summary>
internal sealed class CreateTenantEndpoint(ISender sender, MapsterMapper.IMapper mapper)
    : Endpoint<CreateTenantRequest, TenantResponseDto>
{
    /// <inheritdoc />
    public override void Configure()
    {
        Post("/api/v1/tenants");
        AllowAnonymous();
        Summary(s =>
        {
            s.Summary = "Создает нового арендатора";
            s.Description = "Создает нового арендатора с указанным названием и slug";
            s.Responses[201] = "Арендатор успешно создан";
            s.Responses[400] = "Некорректные данные запроса";
            s.Responses[409] = "Арендатор с таким slug уже существует";
        });
    }

    /// <inheritdoc />
    public override async Task HandleAsync(CreateTenantRequest request, CancellationToken ct)
    {
        Guard.Against.Null(request);

        var command = new CreateTenantCommand(
            request.Name,
            request.Slug);

        TenantDto result = await sender.Send(command, ct);

        TenantResponseDto response = mapper.Map<TenantResponseDto>(result);

        await Send.CreatedAtAsync<GetTenantEndpoint>(
            new { id = result.Id },
            response,
            cancellation: ct);
    }
}

/// <summary>
/// Ответ с данными арендатора.
/// </summary>
internal sealed record TenantResponseDto
{
    /// <summary>
    /// Идентификатор арендатора.
    /// </summary>
    public Guid Id { get; init; }

    /// <summary>
    /// Название арендатора.
    /// </summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>
    /// Slug арендатора.
    /// </summary>
    public string Slug { get; init; } = string.Empty;

    /// <summary>
    /// Флаг активности.
    /// </summary>
    public bool IsActive { get; init; }

    /// <summary>
    /// Дата создания.
    /// </summary>
    public DateTime CreatedAt { get; init; }

    /// <summary>
    /// Дата обновления.
    /// </summary>
    public DateTime? UpdatedAt { get; init; }

    /// <summary>
    /// Идентификатор создателя.
    /// </summary>
    public Guid? CreatedBy { get; init; }

    /// <summary>
    /// Идентификатор обновителя.
    /// </summary>
    public Guid? UpdatedBy { get; init; }
}
