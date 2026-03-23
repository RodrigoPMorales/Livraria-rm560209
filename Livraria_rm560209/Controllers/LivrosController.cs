using Livraria_rm560209.Data;
using Livraria_rm560209.Messaging;
using Livraria_rm560209.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Livraria_rm560209.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LivrosController : ControllerBase
    {
        private readonly AppDbContext _ctx;

        public LivrosController(AppDbContext ctx)
        {
            _ctx = ctx;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Livro>>> Get()
        {
            return await _ctx.Livros.ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Livro>> GetById(int id)
        {
            var livro = await _ctx.Livros.FindAsync(id);

            if (livro == null)
                return NotFound();

            return livro;
        }

        [HttpPost]
        public async Task<ActionResult<Livro>> Create(Livro livro)
        {
            _ctx.Livros.Add(livro);
            await _ctx.SaveChangesAsync();

            RabbitMqProducer.Publish(livro);

            return CreatedAtAction(nameof(GetById), new { id = livro.Id }, livro);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Livro livro)
        {
            if (id != livro.Id)
                return BadRequest();

            _ctx.Entry(livro).State = EntityState.Modified;

            await _ctx.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var livro = await _ctx.Livros.FindAsync(id);

            if (livro == null)
                return NotFound();

            _ctx.Livros.Remove(livro);
            await _ctx.SaveChangesAsync();

            return NoContent();
        }
    }
}