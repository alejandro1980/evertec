using evertec.Domain.Entities;

namespace evertec.Domain.Entities;


public class HistTarjeta
{
    public int IdHistorico { get; set; }
    public int IdTarjeta { get; set; }
    public int IdEstadoAnterior { get; set; }
    public int IdEstadoNuevo { get; set; }
    public DateTime FechaCambio { get; set; }
    public string? MotivoCambio { get; set; }


    public InfoTarjeta Tarjeta { get; set; } = null!;
}