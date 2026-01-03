namespace CentroEstetico.Aplicacion.DTOs.Factura
{
    public class FacturaCreateDto
    {
        public int CitaId { get; set; }
        public DateTime Fecha { get; set; }
        public decimal Total { get; set; }
        public string MetodoPago { get; set; }
    }
}
