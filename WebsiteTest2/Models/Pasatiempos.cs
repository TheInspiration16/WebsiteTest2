using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WebsiteTest2.Models
{
    public class Pasatiempos
    {
        public int PasatiempoID { get; set; }

        public string? PasatiempoNombre { get; set; }

        public string? PasatiempoDescripcion { get; set; }

        public int? UsuarioId { get; set; }

        public List<PasatiempoImagenes> PasatiempoImagenes { get; set; } = new List<PasatiempoImagenes>();
    }
}
