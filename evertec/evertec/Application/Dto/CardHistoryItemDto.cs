namespace evertec.Application.Dtos;


public record CardHistoryItemDto(
int IdHistorico,
int IdTarjeta,
int EstadoAnteriorId,
string EstadoAnterior,
int EstadoNuevoId,
string EstadoNuevo,
DateTime FechaCambio,
string? MotivoCambio
);