using System.Security.Cryptography.Pkcs;

namespace MvcCorePlantilla.Models
{
    public class ResumenPlantilla
    {
        public int SumaSalarial { get; set; }
        public double MediaSalarial { get; set; }
        public int MaximoSalarial { get; set; }

        public List<Trabajador> ListaTrabajadores { get; set; }

        public ResumenPlantilla()
        {
            this.ListaTrabajadores = new List<Trabajador>();
        }
    }
}
