using ApiCoreCRUDdepartamentos.Models;
using ApiCoreCRUDdepartamentos.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ApiCoreCRUDdepartamentos.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartamentosController : ControllerBase
    {
        private RepositoryDepartamentos repo;
        public DepartamentosController(RepositoryDepartamentos repo)
        {
            this.repo = repo;
        }

        [HttpGet]
        public async Task<ActionResult<List<Departamento>>> GetDepartamentos()
        {
            return await this.repo.GetDeptsAsync();
        }

        [HttpGet]
        [Route("{id}")]
        public async Task<ActionResult<Departamento>> GetDepartamento(int id)
        {
            return await this.repo.GetDepartamento(id);
        }

        [HttpPost]
        public async Task<ActionResult> CreateDepartamento(Departamento dept)
        {
            await this.repo.CreateHospitalAsync(dept.DeptNo, dept.Nombre, dept.Loc);
            return Ok();
        }

        [HttpPost]
        [Route("[action]/{id}/{nombre}/{localidad}")]
        public async Task<ActionResult>  Create(int id , string nombre, string localidad)
        {
            await this.repo.CreateHospitalAsync(id,nombre, localidad);
            return Ok();
        }

        [HttpPut]
        public async Task<ActionResult> Update(Departamento departamento)
        {
            await this.repo.UpdateDept(departamento.DeptNo, departamento.Nombre, departamento.Loc);
            return Ok();
        }

        [HttpPut]
        [Route("[action]/{id}")]
        public async Task<ActionResult> Update(int id, Departamento dept)
        {
            await this.repo.UpdateDept(id, dept.Nombre, dept.Loc);
            return Ok();
        }

        [HttpDelete("{id}")]        
        public async Task<ActionResult> Delete(int id)
        {
            await this.repo.DeleteDept(id);
            return Ok();
        }


    }
}
