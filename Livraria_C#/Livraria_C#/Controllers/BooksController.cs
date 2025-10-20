using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BibliotecaApi.Data;
using BibliotecaApi.Models;

//A CLASS CONTROLLER FAZ O GERENCIAMENTO DOS METODOS HTTP (GET, POST ,DELETE, PUT) E SEUS METODOS ESTÃO PROTEGIDOS POR JWT
namespace BibliotecaApi.Controllers
{
    // DESENVOLVIMENTO DA ROTA GET LIVROS( MOSTRAR TODOS OS LIVROS OU POR 'ID')
    [ApiController]
    [Route("api/[controller]")]
    public class BooksController : ControllerBase
    {
        private readonly AppDbContext _db;
        public BooksController(AppDbContext db) => _db = db;

        [Authorize] //<- ROTA BLOQUEADA ( ESPERA UMA AUTORIZAÇÃO PARA ACESSO )
        [HttpGet] //<- TODOS OS LIVROS
        public async Task<IActionResult> GetAll() => Ok(await _db.Books.ToListAsync());

        [Authorize]
        [HttpGet("{id}")]//<- LIVRO POR ID
        public async Task<IActionResult> Get(int id)
        {
            var b = await _db.Books.FindAsync(id);
            return b == null ? NotFound() : Ok(b);
        }
        
        // POSTAGEM DE LIVROS 
        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Book book)
        {
            _db.Books.Add(book);
            await _db.SaveChangesAsync();
            return CreatedAtAction(nameof(Get), new { id = book.Id }, book);
        }

        // ATUALIZAÇÃO DE LIVRO
        [Authorize]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Book book)
        {
            if (id != book.Id) return BadRequest();
            var exists = await _db.Books.AnyAsync(b => b.Id == id);
            if (!exists) return NotFound();

            _db.Entry(book).State = EntityState.Modified;
            await _db.SaveChangesAsync();
            return NoContent();
        }

        // EXCLUSÃO DE LIVROS
        [Authorize]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var book = await _db.Books.FindAsync(id);
            if (book == null) return NotFound();
            _db.Books.Remove(book);
            await _db.SaveChangesAsync();
            return NoContent();
        }
    }
}

