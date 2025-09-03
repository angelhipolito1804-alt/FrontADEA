using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace FrontADEA.Modelos
{
    public class Users
    {
        public string Login { get; set; }
        public string Password { get; set; }   // obligatorio en altas
        public string Nombre { get; set; }
        public float? Cliente { get; set; }
        public string Email { get; set; }
        public DateTime? FchAlta { get; set; }
        public DateTime? FchBaja { get; set; }
        public string Status { get; set; }
        public float? Intentos { get; set; }
        public DateTime? FechaRevocado { get; set; }
        public DateTime? FechaVigencia { get; set; }
        public int? NoAcceso { get; set; }
        public string ApellidoPaterno { get; set; }
        public string ApellidoMaterno { get; set; }
        public int? Area { get; set; }
        public DateTime? FechaModificacion { get; set; }
    }
}
