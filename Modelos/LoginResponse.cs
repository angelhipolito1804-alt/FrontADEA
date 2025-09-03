using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FrontADEA.Modelos
{
    public class LoginResponse
    {
        public bool Ok { get; set; }
        public Users? User { get; set; }
        public string? Error { get; set; }
    }
}
