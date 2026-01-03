namespace CentroEstetico.Dominio.Entidades
{
    public class Factura
    {
        public int Id { get; set; }

        public DateTime FechaEmision { get; set; }
        public decimal Total { get; set; }

        public int CitaId { get; set; }
        public Cita Cita { get; set; } = null!;
    }
}
