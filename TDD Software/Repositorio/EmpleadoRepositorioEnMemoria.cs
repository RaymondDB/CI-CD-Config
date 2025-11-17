using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TDD_Software.Domain;

namespace TDD_Software.Repositorio
{
    public class EmpleadoRepositorioEnMemoria : IEmpleadoRepositorio
    {
        private readonly List<Empleado> _empleados;

        public EmpleadoRepositorioEnMemoria(IEnumerable<Empleado>? semilla = null)
        {
            _empleados = semilla?.ToList() ?? new List<Empleado>();
        }

        public List<Empleado> ObtenerTodos() => _empleados.ToList();

        public Empleado? ObtenerPorId(int id) => _empleados.FirstOrDefault(e => e.Id == id);

        public void Agregar(Empleado e) => _empleados.Add(e);
    }
}
