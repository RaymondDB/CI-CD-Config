using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;

namespace TDD_Software.Domain
{
    public class DatosPersonales
    {
        public string Cedula { get; set; } = "";
        public DateTime FechaNacimiento { get; set; }
        public string Telefono { get; set; } = "";
        public string Email { get; set; } = "";
    }
}
