namespace CentroEstetico.Aplicacion.DTOs.Cita
{
    public class CitaReadDto
    {
        public int Id { get; set; }
        public DateTime Fecha { get; set; }
        public string ClienteNombre { get; set; }
        public string EmpleadoNombre { get; set; }
        public string ServicioNombre { get; set; }
    }
}
