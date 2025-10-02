using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WebsiteTest2.Models
{
    public class AnimesSeries
    {
        public int AnimeId { get; set; }
        public string? Titulo { get; set; }
        public string? Descripcion { get; set; }
        public string? CaratulaUrl { get; set; }
        public string? TrailerUrl { get; set; }
        public string? UsuarioId { get; set; }

    }
}
