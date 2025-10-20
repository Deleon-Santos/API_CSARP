using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BibliotecaApi.Data;
using BibliotecaApi.Models;

// ESTA CLASS CONTROLLER FAZ O GERENCIAMENTO DOS METODOS HTTP (GET, PUT) DO ESTUDANTE
// SOMENTE A ROTA PUT ESTÁ PROTEGIDA POR JWT E METODOS POST E DELETE AINDA PODEM SER IMPLEMENTADOS
namespace BibliotecaApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentController : ControllerBase
    {
        private readonly AppDbContext _db;
        public StudentController(AppDbContext db) => _db = db;

        [HttpGet]//<- VISUALIZAÇÃO DOS ESTUDANTES CADASTRADOS
        public async Task<IActionResult> Get()
        {
            var s = await _db.Students.FirstOrDefaultAsync();
            return s == null ? NotFound() : Ok(s);
        }

        [Authorize]
        [HttpPut]
        public async Task<IActionResult> Update([FromBody] Student student)
        {
            var existing = await _db.Students.FirstOrDefaultAsync(s => s.Id == student.Id);
            if (existing == null) return NotFound();

            existing.FullName = student.FullName;
            existing.RU = student.RU;
            existing.Course = student.Course;
            await _db.SaveChangesAsync();
            return NoContent();
        }
    }
}
