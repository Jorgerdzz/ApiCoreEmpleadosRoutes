using ApiCoreEmpleadosRoutes.Data;
using NugetApiModels.Models;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace ApiCoreEmpleadosRoutes.Repositories
{
    public class RepositoryEmpleados
    {
        private EmpleadosContext context;

        public RepositoryEmpleados(EmpleadosContext context)
        {
            this.context = context;
        }

        public async Task<List<Empleado>> GetEmpleadosAsync()
        {
            return await this.context.Empleados.ToListAsync();
        }

        public async Task<Empleado> FindEmpleadoAsync(int id)
        {
            return await this.context.Empleados
                .FirstOrDefaultAsync(e => e.IdEmpleado == id);
        }

        public async Task<List<string>> GetOficiosAsync()
        {
            var consulta = (from datos in this.context.Empleados
                            select datos.Oficio).Distinct();
            return await consulta.ToListAsync();
        }

        public async Task<List<Empleado>> GetEmpleadosOficioAsync(string oficio)
        {
            return await this.context.Empleados
                .Where(e => e.Oficio == oficio)
                .ToListAsync();
        }

        public async Task<List<Empleado>> GetEmpleadosSalarioDepartamentoAsync(int salario, int idDepartamento)
        {
            return await this.context.Empleados
                .Where(e => e.Salario == salario && e.IdDepartamento == idDepartamento)
                .ToListAsync();
        }

    }
}
