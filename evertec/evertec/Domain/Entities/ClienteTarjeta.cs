using evertec.Domain.Entities;

namespace evertec.Domain.Entities;


public class ClienteTarjeta
{
    public int IdCliente { get; set; }
    public int IdTarjeta { get; set; }
    public int IdEstadoActual { get; set; }


    public Cliente Cliente { get; set; } = null!;
    public InfoTarjeta Tarjeta { get; set; } = null!;
    public EstadoTarjeta EstadoActual { get; set; } = null!;
}