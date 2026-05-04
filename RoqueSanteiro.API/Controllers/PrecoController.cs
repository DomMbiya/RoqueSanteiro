using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace RoqueSanteiro.API.Controllers
{
    using Microsoft.AspNetCore.Mvc;
    using RoqueSanteiro.Application.DTOs.Preco;

    [ApiController]
    [Route("api/[controller]")]
    public class PrecoController : ControllerBase
    {
        private readonly PrecoService _service;

        public PrecoController(PrecoService service)
        {
            _service = service;
        }

        // 🔹 GET ALL
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var dados = await _service.ListarAsync();
            return Ok(dados);
        }

        // 🔹 GET BY ID
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var dado = await _service.ObterPorIdAsync(id);
            return Ok(dado);
        }

        // 🔹 POST
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] CriarPrecoDTO dto)
        {
            await _service.CriarAsync(dto);
            return Ok("Preço criado com sucesso");
        }

        // 🔹 PUT
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, [FromBody] AtualizarPrecoDTO dto)
        {
            await _service.AtualizarAsync(id, dto);
            return Ok("Preço atualizado com sucesso");
        }

        // 🔹 DELETE
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.RemoverAsync(id);
            return Ok("Preço removido com sucesso");
        }
    }
}
