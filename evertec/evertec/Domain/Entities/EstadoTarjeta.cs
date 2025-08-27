namespace evertec.Domain.Entities;


public class EstadoTarjeta
{
    public int IdEstado { get; set; }
    public string NombreEstado { get; set; } = null!;
    public bool Activo { get; set; }
}