namespace evertec.Application.Dtos;


public record CardGridItemDto(
int IdTarjeta,
string NumeroTarjeta,
DateOnly Vencimiento,
bool Vencida,
int EstadoId,
string EstadoNombre,
int IdCliente,
string NombreCliente,
string Documento
);