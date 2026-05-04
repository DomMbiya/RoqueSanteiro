using Microsoft.AspNetCore.Mvc;
using RoqueSanteiro.Application.DTOs.Produto;
using RoqueSanteiro.Application.Services;

[ApiController]
[Route("api/[controller]")]
public class ProdutoController : ControllerBase
{
    private readonly ProdutoService _service;

    public ProdutoController(ProdutoService service)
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
    public async Task<IActionResult> Post([FromBody] CriarProdutoDTO dto)
    {
        await _service.CriarAsync(dto);
        return Ok();
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Put(int id, [FromBody] AtualizarProdutoDTO dto)
    {
        await _service.AtualizarAsync(id, dto);
        return Ok();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _service.RemoverAsync(id);
        return Ok();
    }
}