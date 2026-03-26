using ApiCoreCRUDdepartamentos.Data;
using ApiCoreCRUDdepartamentos.Models;
using Microsoft.EntityFrameworkCore;

namespace ApiCoreCRUDdepartamentos.Repositories
{
    public class RepositoryDepartamentos
    {
        private DeptContext context;

        public RepositoryDepartamentos(DeptContext context)
        {
            this.context = context;
        }

        public async Task<List<Departamento>> GetDeptsAsync()
        {
            var consulta = from datos in this.context.Departamentos select datos;
            return await consulta.ToListAsync();
        }

        public async Task<Departamento> GetDepartamento(int id)
        {
            var consulta = from datos in this.context.Departamentos
                           where datos.DeptNo == id
                           select datos;

            return await consulta.FirstOrDefaultAsync();
        }

        public async Task CreateHospitalAsync(int numero, string nombre, string localidad)
        {
            Departamento newDept = new Departamento
            {
                DeptNo = numero,
                Nombre = nombre,
                Loc = localidad
            };

            await this.context.Departamentos.AddAsync(newDept);
            await this.context.SaveChangesAsync();
        }

        public async Task DeleteDept(int id)
        {
            Departamento dept = await this.GetDepartamento(id);
            this.context.Departamentos.Remove(dept);
            await this.context.SaveChangesAsync();
        }

        public async Task UpdateDept(int id, string nombre, string loc)
        {
            Departamento dept = await this.GetDepartamento(id);
            dept.Nombre = nombre;
            dept.Loc = loc;
            await this.context.SaveChangesAsync();
        }


    }
}
