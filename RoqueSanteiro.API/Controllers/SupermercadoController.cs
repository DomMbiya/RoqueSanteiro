using Microsoft.AspNetCore.Mvc;
using RoqueSanteiro.Application.DTOs.Supermercado;

[ApiController]
[Route("api/[controller]")]
public class SupermercadoController : ControllerBase
{
    private readonly SupermercadoService _service;

    public SupermercadoController(SupermercadoService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> Get()
        => Ok(await _service.ListarAsync());

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
        => Ok(await _service.ObterPorIdAsync(id));

    [HttpPost]
    public async Task<IActionResult> Post([FromBody] CriarSupermercadoDTO dto)
    {
        await _service.CriarAsync(dto);
        return Ok("Supermercado criado");
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Put(int id, [FromBody] AtualizarSupermercadoDTO dto)
    {
        await _service.AtualizarAsync(id, dto);
        return Ok("Atualizado com sucesso");
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _service.RemoverAsync(id);
        return Ok("Removido com sucesso");
    }
}