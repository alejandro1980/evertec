using evertec.Domain.Entities;
using evertec.Domain.Entities;
using Microsoft.EntityFrameworkCore;



public class EvertecContext : DbContext
{
    public EvertecContext(DbContextOptions<EvertecContext> options) : base(options) { }


    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<ClienteTarjeta> ClienteTarjetas => Set<ClienteTarjeta>();
    public DbSet<EstadoTarjeta> EstadoTarjetas => Set<EstadoTarjeta>();
    public DbSet<InfoTarjeta> InfoTarjetas => Set<InfoTarjeta>();
    public DbSet<HistTarjeta> HistTarjetas => Set<HistTarjeta>();


    protected override void OnModelCreating(ModelBuilder m)
    {
        m.Entity<Cliente>(e =>
        {
            e.ToTable("CLIENTE");
            e.HasKey(x => x.IdCliente);
            e.Property(x => x.IdCliente).HasColumnName("ID_CLIENTE");
            e.Property(x => x.NombreCliente).HasColumnName("NOMBRE_CLIENTE").HasMaxLength(60).IsRequired();
            e.Property(x => x.Documento).HasColumnName("DOCUMENTO").HasMaxLength(15).IsRequired();
            e.HasIndex(x => x.Documento).IsUnique();
        });


        m.Entity<InfoTarjeta>(e =>
        {
            e.ToTable("INFO_TARJETA");
            e.HasKey(x => x.IdTarjeta);
            e.Property(x => x.IdTarjeta).HasColumnName("ID_TARJETA");
            e.Property(x => x.NumeroTarjeta).HasColumnName("NUMERO_TARJETA").HasMaxLength(19).IsRequired();
            e.Property(x => x.Vencimiento).HasColumnName("VENCIMIENTO").HasConversion(
            v => v.ToDateTime(TimeOnly.MinValue), d => DateOnly.FromDateTime(d));
            e.Property(x => x.CodigoSeguridad).HasColumnName("CODIGO_SEGURIDAD").HasMaxLength(3).IsRequired();
            e.Property(x => x.NombreEmbozado).HasColumnName("NOMBRE_EMBOZADO").HasMaxLength(24);
        });


        m.Entity<EstadoTarjeta>(e =>
        {
            e.ToTable("ESTADO_TARJETA");
            e.HasKey(x => x.IdEstado);
            e.Property(x => x.IdEstado).HasColumnName("ID_ESTADO");
            e.Property(x => x.NombreEstado).HasColumnName("NOMBRE_ESTADO").HasMaxLength(20).IsRequired();
            e.Property(x => x.Activo).HasColumnName("ACTIVO").IsRequired();
        });


        m.Entity<ClienteTarjeta>(e =>
        {
            e.ToTable("CLIENTE_TARJETA");
            e.HasKey(x => x.IdTarjeta); // según script
            e.Property(x => x.IdCliente).HasColumnName("ID_CLIENTE");
            e.Property(x => x.IdTarjeta).HasColumnName("ID_TARJETA");
            e.Property(x => x.IdEstadoActual).HasColumnName("ID_ESTADO_ACTUAL");


            e.HasOne(x => x.Cliente).WithMany(c => c.ClienteTarjetas).HasForeignKey(x => x.IdCliente);
            e.HasOne(x => x.Tarjeta).WithMany(t => t.ClienteTarjetas).HasForeignKey(x => x.IdTarjeta);
            e.HasOne(x => x.EstadoActual).WithMany().HasForeignKey(x => x.IdEstadoActual);
        });


        m.Entity<HistTarjeta>(e =>
        {
            e.ToTable("HIST_TARJETA");
            e.HasKey(x => x.IdHistorico);
            e.Property(x => x.IdHistorico).HasColumnName("ID_HISTORICO");
            e.Property(x => x.IdTarjeta).HasColumnName("ID_TARJETA");
            e.Property(x => x.IdEstadoAnterior).HasColumnName("ID_ESTADO_ANTERIOR");
            e.Property(x => x.IdEstadoNuevo).HasColumnName("ID_ESTADO_NUEVO");
            e.Property(x => x.FechaCambio).HasColumnName("FECHA_CAMBIO");
            e.Property(x => x.MotivoCambio).HasColumnName("MOTIVO_CAMBIO").HasMaxLength(100);


            e.HasOne(x => x.Tarjeta).WithMany(t => t.Historicos).HasForeignKey(x => x.IdTarjeta);
        });
    }
}