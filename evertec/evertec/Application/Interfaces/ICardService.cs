using evertec.Application.Dtos;


namespace evertec.Application.Interfaces;


public interface ICardService
{
    Task<(IEnumerable<CardGridItemDto> Items, int Total)> GetCardsAsync(string? documento, int? estadoId, int page, int pageSize, CancellationToken ct);
    Task<IEnumerable<CardHistoryItemDto>> GetHistoryAsync(int idTarjeta, CancellationToken ct);
    Task ChangeStateAsync(int cardId, int newStateId, CancellationToken ct);
    Task<IEnumerable<CardGridItemDto>> GetNotExpiredByClientAsync(int idCliente, CancellationToken ct);
    Task<CardGridItemDto?> GetCardByClientIdAsync(int clientId, CancellationToken ct);
}