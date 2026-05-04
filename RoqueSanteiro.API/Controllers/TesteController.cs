using Microsoft.AspNetCore.Mvc;
using RoqueSanteiro.Domain.Entities;
using RoqueSanteiro.Domain.Interfaces;

[ApiController]
[Route("api/[controller]")]
public class TesteController : ControllerBase
{
    private readonly IProdutoRepository _repository;

    public TesteController(IProdutoRepository repository)
    {
        _repository = repository;
    }

    [HttpPost]
    public async Task<IActionResult> Criar()
    {
        var produto = new Produto("Arroz");
        await _repository.AdicionarAsync(produto);

        return Ok("Produto criado com sucesso");
    }
}