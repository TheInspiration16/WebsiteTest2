using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WebsiteTest2.Models
{
    public class Youtuber
    {
        public int YoutuberId { get; set; }    
        public string? NombreCanal { get; set; }
        public  string? Descripcion { get; set; }
        public string? LogoUrl { get; set; }

        public string? EnlaceCanal { get; set; }   

        public int? UsuarioId { get; set; }


    }
}
