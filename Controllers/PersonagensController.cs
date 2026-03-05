using CsharpAPI.Data;
using CsharpAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CsharpAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PersonagensController : ControllerBase
    {
        private readonly AppDbContext _appDbContext;

        public PersonagensController(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }

        [HttpPost]
        public async Task<IActionResult> AddPersonagem([FromBody]Personagem personagem)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            _appDbContext.BreakingBad.Add(personagem);
            await _appDbContext.SaveChangesAsync();
            
            return Created("Personagem criado com sucesso",personagem);
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Personagem>>> GetPersonagem()
        {
            var personagens = await _appDbContext.BreakingBad.ToListAsync();

            return Ok(personagens);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Personagem>> GetPersonagemId(int id)
        {
            var personagem = await _appDbContext.BreakingBad.FindAsync(id);
            if(personagem == null)
            {
                return NotFound("Personagem não encontrado!");
            }
            return Ok(personagem);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdatePersonagem(int id, [FromBody] Personagem personagemAtualizado)
        {
            var personagemExistente = await _appDbContext.BreakingBad.FindAsync(id);

            if(personagemExistente == null)
            {
                return NotFound("Personagem não encontrado!");
            }

            _appDbContext.Entry(personagemExistente).CurrentValues.SetValues(personagemAtualizado);
            await _appDbContext.SaveChangesAsync();

            return StatusCode(201, personagemExistente);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePersonagem(int id)
        {
            var personagem = await _appDbContext.BreakingBad.FindAsync(id);

            if(personagem == null)
            {
                return NotFound("Personagem não encontrado!");
            }

            _appDbContext.BreakingBad.Remove(personagem);
            await _appDbContext.SaveChangesAsync();

            return Ok("Personagem Deletado");
        }

    }
}