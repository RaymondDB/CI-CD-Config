using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TDD_Software.Domain
{
    public class Nomina
    {
        public decimal SueldoBase { get; set; }
        public string TipoContrato { get; set; } = "";
        public string PeriodicidadPago { get; set; } = "";
        public string Banco { get; set; } = "";
        public string Cuenta { get; set; } = "";
    }
}
