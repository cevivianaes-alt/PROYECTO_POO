namespace CentroEstetico.Aplicacion.DTOs.Cita
{
    public class CitaCreateDto
    {
        public DateTime Fecha { get; set; }
        public int ClienteId { get; set; }
        public int EmpleadoId { get; set; }
        public int ServicioId { get; set; }
    }
}
