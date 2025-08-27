namespace evertec.Domain.Entities;


public class InfoTarjeta
{
    public int IdTarjeta { get; set; }
    public string NumeroTarjeta { get; set; } = null!; // no exponer completo
    public DateOnly Vencimiento { get; set; }
    public string CodigoSeguridad { get; set; } = null!; // NO exponer
    public string? NombreEmbozado { get; set; }


    public ICollection<ClienteTarjeta> ClienteTarjetas { get; set; } = new List<ClienteTarjeta>();
    public ICollection<HistTarjeta> Historicos { get; set; } = new List<HistTarjeta>();
}