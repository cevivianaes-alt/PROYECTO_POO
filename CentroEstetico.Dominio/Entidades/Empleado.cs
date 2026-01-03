namespace CentroEstetico.Dominio.Entidades
{
    public class Empleado : Persona
    {
        public string Cargo { get; set; } = string.Empty;
        //se hereda de persona
    }
}
