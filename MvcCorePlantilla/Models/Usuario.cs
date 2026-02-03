namespace MvcCorePlantilla.Models
{
    public class Usuario
    {
        public int IdUsuario { get; set; }
        public string NombreCompleto { get; set; }
        public string Email { get; set; }
        public string ImagenURL { get; set; }
        public string Curso { get; set; }
        public string ActividadInscrita { get; set; }
        public DateTime FechaActividad { get; set; }
        public bool Capitan { get; set; } 
    }
}
