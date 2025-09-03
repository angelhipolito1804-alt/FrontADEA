using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FrontADEA.Modelos
{
    public class UsuarioDTO
    {
        public string? Login { get; set; }
        public string? Password { get; set; }
        public string? Nombre { get; set; }
        public string? ApellidoPaterno { get; set; }
        public string? ApellidoMaterno { get; set; }
        public float Cliente { get; set; }
        public string? Email { get; set; }
        public DateTime FechaAlta { get; set; } = DateTime.Now;
        public DateTime FechaBaja { get; set; }
        public string? Status { get; set; } = "A";
        public float Intentos { get; set; } = 0;
        public DateTime FechaRevocado { get; set; }
        public DateTime FechaVigencia { get; set; }
        public int NoAcceso { get; set; }
        public int? Area { get; set; }
        public DateTime FechaModificacion { get; set; } = DateTime.Now;
    }
}
