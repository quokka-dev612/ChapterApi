
using System.Threading.Tasks;
using ChapterApi.Models;
using ChapterApi.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace ChapterApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LivrosController : ControllerBase
    {
        private readonly LivroRepository _repository;

        public LivrosController(LivroRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            return Ok(await _repository.ObterTodos());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var livro = await _repository.ObterPorId(id);

            if (livro == null)
                return NotFound();

            return Ok(livro);
        }

        [HttpPost]
        public async Task<IActionResult> Post(Livro livro)
        {
            var criado = await _repository.Adicionar(livro);

            return CreatedAtAction(
                nameof(Get),
                new { id = criado.Id },
                criado
            );
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, Livro livro)
        {
            if (id != livro.Id)
                return BadRequest();

            var existente = await _repository.ObterPorId(id);

            if (existente == null)
                return NotFound();

            existente.Titulo = livro.Titulo;
            existente.QuantidadePaginas = livro.QuantidadePaginas;
            existente.Disponivel = livro.Disponivel;

            await _repository.Atualizar(existente);

            return NoContent();
        }

        [Authorize]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var livro = await _repository.ObterPorId(id);

            if (livro == null)
                return NotFound();

            await _repository.Excluir(livro);

            return NoContent();
        }
    }
}
