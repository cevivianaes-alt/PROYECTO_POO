using Microsoft.EntityFrameworkCore;
using CentroEstetico.Dominio.Entidades;

namespace CentroEstetico.Infrastructure.Persistence
{
    public class CentroEsteticoDbContext : DbContext
    {
        public CentroEsteticoDbContext(DbContextOptions<CentroEsteticoDbContext> options)
            : base(options)
        {
        }

        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Empleado> Empleados { get; set; }
        public DbSet<Servicio> Servicios { get; set; }
        public DbSet<Cita> Citas { get; set; }
        public DbSet<Factura> Facturas { get; set; }
    }
}
