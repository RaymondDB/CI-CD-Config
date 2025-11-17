using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TDD_Software.Domain;

namespace TDD_Software.Repositorio
{
    
    public interface IEmpleadoRepositorio
    {
        List<Empleado> ObtenerTodos();
        Empleado? ObtenerPorId(int id);
    }
}
