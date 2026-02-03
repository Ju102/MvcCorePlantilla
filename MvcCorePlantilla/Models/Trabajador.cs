namespace MvcCorePlantilla.Models
{
    public class Trabajador
    {
        public int IdEmpleado { get; set; }
        public string Apellido { get; set; }
        public string Funcion { get; set; }
        public string Turno { get; set; }
        public int Salario { get; set; }
        public int IdSala { get; set; }
        public int IdHospital { get; set; }
    }
}
