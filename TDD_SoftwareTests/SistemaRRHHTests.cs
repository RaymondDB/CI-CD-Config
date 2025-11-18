using System;
using System.Collections.Generic;
using TDD_Software.Domain;
using TDD_Software.Repositorio;
using TDD_Software.Servicios;
using Xunit;

namespace TDD_Software.Tests
{
    public class SistemaRRHHTests
    {
        private static Empleado Juan() => new Empleado
        {
            Id = 1,
            Nombre = "Juan",
            Apellido = "Pérez",
            Cargo = "Analista",
            Area = "IT",
            Activo = true,
            Direccion = new Direccion { Calle = "1ra", Numero = "101", Ciudad = "Santo Domingo", Provincia = "DN", Sector = "Centro", Pais = "RD" },
            DatosPersonales = new DatosPersonales { Cedula = "001-0000000-1", Email = "juan@empresa.com", Telefono = "809-555-0000", FechaNacimiento = new DateTime(1990, 5, 1) },
            Nomina = new Nomina { SueldoBase = 50000m, TipoContrato = "Fijo", PeriodicidadPago = "Mensual", Banco = "BHD", Cuenta = "123456789" }
        };

        private static Empleado Ana() => new Empleado
        {
            Id = 2,
            Nombre = "Ana",
            Apellido = "Gómez",
            Cargo = "Contadora",
            Area = "Finanzas",
            Activo = true
        };

        private SistemaRRHH CrearSistema()
        {
            var repo = new EmpleadoRepositorioEnMemoria(new List<Empleado> { Juan(), Ana() });
            return new SistemaRRHH(repo);
        }

        [Fact]
        public void ListarEmpleados_devuelve_todos()
        {
            var sistema = CrearSistema();
            var lista = sistema.ListarEmpleados();
            Assert.Equal(2, lista.Count);
        }

        [Fact]
        public void SeleccionarEmpleado_devuelve_por_id()
        {
            var sistema = CrearSistema();
            var emp = sistema.SeleccionarEmpleado(1);
            Assert.Equal("Juan", emp.Nombre);
        }

        [Fact]
        public void SeleccionarEmpleado_lanza_si_no_existe()
        {
            var sistema = CrearSistema();
            Assert.Throws<KeyNotFoundException>(() => sistema.SeleccionarEmpleado(999));
        }

        [Fact]
        public void VerDireccionCompleta_retorna_direccion_del_empleado()
        {
            var sistema = CrearSistema();
            var dir = sistema.VerDireccionCompleta(1);
            Assert.Equal("Santo Domingo", dir.Ciudad);
        }

        [Fact]
        public void VerDatosPersonales_retorna_datos_del_empleado()
        {
            var sistema = CrearSistema();
            var dp = sistema.VerDatosPersonales(1);
            Assert.Equal("juan@empresa.com", dp.Email);
        }


        /*El gran cambio*/
        [Fact]
        public void VerNomina_retorna_nomina_del_empleado()
        {
            var sistema = CrearSistema();
            var nom = sistema.VerNomina(1);
            Assert.Equal(50000m, nom.SueldoBase);
        }
    }
}
