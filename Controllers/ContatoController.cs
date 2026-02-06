using ApiContatos10.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ApiContatos10.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ContatoController : ControllerBase
    {
        private readonly AppDbContext _context; 

        public ContatoController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        
        public async Task<IActionResult> GetContatos()
        {
            var contatos = await _context.Contatos.ToListAsync();
            return Ok(contatos);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetPorId(int id)
        {
                        
            var contato = await _context.Contatos.FindAsync(id);
            if (contato == null)
            {
                return NotFound( new { message = "Não foi encontrado o contato"});
            }
            return Ok(contato);

        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Criar(Models.Contato contato)
        {
            if (ModelState.IsValid)
            {
             
                _context.Add(contato);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(GetPorId));
            }
            return Ok(contato);
        }
       
        [HttpPut("{id}")]
        public async Task<IActionResult> Atualizar(int id, Models.Contato contato)
        {
            if (id != contato.Id)
            {
                return BadRequest("O ID da URL não coincide com o ID do corpo da requisição.");
            }

            _context.Entry(contato).State = EntityState.Modified;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Deletar(int id)
        {
            var contato = await _context.Contatos.FindAsync(id);

           
            if (contato == null)
            {
                return NotFound(new { message = "Contato não encontrado" });
            }

          
            _context.Contatos.Remove(contato);

      
            await _context.SaveChangesAsync();

           
            return Ok(new { message = "Contato deletado com sucesso" });
        }

    }
}
