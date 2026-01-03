namespace CentroEstetico.Aplicacion.DTOs.Factura
{
    public class FacturaReadDto
    {
        public int Id { get; set; }
        public DateTime Fecha { get; set; }
        public decimal Total { get; set; }
        public string MetodoPago { get; set; }
        public string ClienteNombre { get; set; }
        public string ServicioNombre { get; set; }
    }
}
