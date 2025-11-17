using System;
using System.Collections.Generic;
using TDD_Software.Domain;
using TDD_Software.Repositorio;

namespace TDD_Software.Servicios
{
    public class SistemaRRHH
    {
        private readonly IEmpleadoRepositorio _repo;

        public SistemaRRHH(IEmpleadoRepositorio repo)
        {
            _repo = repo ?? throw new ArgumentNullException(nameof(repo));
        }

        public List<Empleado> ListarEmpleados() => _repo.ObtenerTodos();

        public Empleado SeleccionarEmpleado(int id)
        {
            var emp = _repo.ObtenerPorId(id);
            if (emp is null) throw new KeyNotFoundException($"No existe el empleado con Id={id}");
            return emp;
        }

        public Direccion VerDireccionCompleta(int id) => SeleccionarEmpleado(id).Direccion;

        public DatosPersonales VerDatosPersonales(int id) => SeleccionarEmpleado(id).DatosPersonales;

        public Nomina VerNomina(int id) => SeleccionarEmpleado(id).Nomina;
    }
}
