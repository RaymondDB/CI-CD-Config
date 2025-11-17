using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TDD_Software.Domain
{
    public class Empleado
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = "";
        public string Apellido { get; set; } = "";
        public string Cargo { get; set; } = "";
        public string Area { get; set; } = "";
        public bool Activo { get; set; } = true;

        public Direccion Direccion { get; set; } = new Direccion();
        public DatosPersonales DatosPersonales { get; set; } = new DatosPersonales();
        public Nomina Nomina { get; set; } = new Nomina();
    }
}
