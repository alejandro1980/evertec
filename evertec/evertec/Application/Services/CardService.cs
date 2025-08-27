using evertec.Application.Dtos;
using evertec.Application.Interfaces;
//using evertec.Data;
using evertec.Application.Dtos;
using evertec.Application.Interfaces;
using evertec.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using evertec.Domain.Entities;

namespace evertec.Application.Services;

public class CardService : ICardService
{
    private readonly EvertecContext _db;

    public CardService(EvertecContext db)
    {
        _db = db;
    }

    // Enmascara el PAN para mostrar solo primeros 6 y últimos 4 dígitos
    private static string Mask(string pan)
    {
        if (string.IsNullOrWhiteSpace(pan) || pan.Length < 10) return "****";
        var first6 = pan[..6];
        var last4 = pan[^4..];
        return $"{first6}******{last4}";
    }
    public async Task<CardGridItemDto?> GetCardByClientIdAsync(int clientId, CancellationToken ct)
    {
        var card = await _db.ClienteTarjetas
            .Include(ctj => ctj.Cliente)
            .Include(ctj => ctj.EstadoActual)
            .Include(ctj => ctj.Tarjeta)
            .Where(x => x.Cliente.IdCliente == clientId)
            .Select(x => new CardGridItemDto(
                x.IdTarjeta,
                x.Tarjeta.NumeroTarjeta,
                x.Tarjeta.Vencimiento,
                x.Tarjeta.Vencimiento < DateOnly.FromDateTime(DateTime.UtcNow), // bool Vencida
                x.IdEstadoActual,
                ((CardState)x.IdEstadoActual).ToString(),
                x.Cliente.IdCliente,
                x.Cliente.NombreCliente,
                x.Cliente.Documento
            ))
            .FirstOrDefaultAsync(ct);

        return card;
    }
    // Obtiene tarjetas filtradas y paginadas
    public async Task<(IEnumerable<CardGridItemDto> Items, int Total)> GetCardsAsync(
        string? documento, int? estadoId, int page, int pageSize, CancellationToken ct)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        var query = _db.ClienteTarjetas
            .Include(ctj => ctj.Cliente)
            .Include(ctj => ctj.EstadoActual)
            .Include(ctj => ctj.Tarjeta)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(documento))
            query = query.Where(x => x.Cliente.Documento.Contains(documento));

        if (estadoId.HasValue)
            query = query.Where(x => x.IdEstadoActual == estadoId.Value);

        var total = await query.CountAsync(ct);

        var items = await query
            .OrderBy(x => x.IdCliente)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(x => new CardGridItemDto(
                x.IdTarjeta,
                x.Tarjeta.NumeroTarjeta,
                x.Tarjeta.Vencimiento,
                x.Tarjeta.Vencimiento < DateOnly.FromDateTime(DateTime.UtcNow), // bool Vencida
                x.IdEstadoActual,
                ((CardState)x.IdEstadoActual).ToString(),
                x.Cliente.IdCliente,
                x.Cliente.NombreCliente,
                x.Cliente.Documento
            ))
            .ToListAsync(ct);

        return (items, total);
    }

    public async Task ChangeStateAsync(int cardId, int newStateId, CancellationToken ct)
    {
        var card = await _db.ClienteTarjetas
            .FirstOrDefaultAsync(x => x.IdTarjeta == cardId, ct);

        if (card == null)
            throw new KeyNotFoundException($"Card with Id {cardId} not found.");

        var previousState = card.IdEstadoActual;
        card.IdEstadoActual = newStateId;

        _db.HistTarjetas.Add(new HistTarjeta
        {
            IdTarjeta = card.IdTarjeta,
            IdEstadoAnterior = previousState,
            IdEstadoNuevo = newStateId,
            FechaCambio = DateTime.UtcNow,
            MotivoCambio = null // si querés agregar un motivo, podés extender el DTO
        });

        await _db.SaveChangesAsync(ct);
    }

    // Obtiene el histórico de una tarjeta
    public async Task<IEnumerable<CardHistoryItemDto>> GetHistoryAsync(int cardId, CancellationToken ct)
    {
        var history = await _db.HistTarjetas
            .Include(h => h.Tarjeta) // si querés incluir datos de la tarjeta
            .Where(h => h.IdTarjeta == cardId)
            .OrderByDescending(h => h.FechaCambio)
            .Select(h => new CardHistoryItemDto(
                h.IdHistorico,            // IdHistorico
                h.IdTarjeta,              // IdTarjeta
                h.IdEstadoAnterior,       // EstadoAnteriorId
                "TODO:NombreAnterior",    // EstadoAnterior -> necesitarías una navigation
                h.IdEstadoNuevo,          // EstadoNuevoId
                "TODO:NombreNuevo",       // EstadoNuevo -> necesitarías una navigation
                h.FechaCambio,            // FechaCambio
                h.MotivoCambio            // MotivoCambio
            ))
            .ToListAsync(ct);

        return history;
    }

    public Task<CardGridItemDto?> ChangeStateAsync(int idTarjeta, int newStateId, string? motive, CancellationToken ct)
    {
        throw new NotImplementedException();
    }

    public Task<IEnumerable<CardGridItemDto>> GetNotExpiredByClientAsync(int idCliente, CancellationToken ct)
    {
        throw new NotImplementedException();
    }
}