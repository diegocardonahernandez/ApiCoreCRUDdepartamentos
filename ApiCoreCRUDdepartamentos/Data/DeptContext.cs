using ApiCoreCRUDdepartamentos.Models;
using Microsoft.EntityFrameworkCore;

namespace ApiCoreCRUDdepartamentos.Data
{
    public class DeptContext : DbContext
    {
        public DeptContext(DbContextOptions<DeptContext> options) : base(options) { }

        public DbSet<Departamento> Departamentos { get; set; }
    }

}
