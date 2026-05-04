using RoqueSanteiro.Application.DTOs.Produto;
using RoqueSanteiro.Domain.Entities;
using RoqueSanteiro.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RoqueSanteiro.Application.Services;

public class ProdutoService
{
    private readonly IProdutoRepository _repo;

    public ProdutoService(IProdutoRepository repo)
    {
        _repo = repo;
    }

    public async Task<List<ProdutoResponseDTO>> ListarAsync()
    {
        var dados = await _repo.ObterTodosAsync();

        return dados.Select(p => new ProdutoResponseDTO
        {
            Id = p.Id,
            Nome = p.Nome
        }).ToList();
    }

    public async Task<ProdutoResponseDTO> ObterPorIdAsync(int id)
    {
        var p = await _repo.ObterPorIdAsync(id);
        if (p == null) throw new Exception("Produto não encontrado");

        return new ProdutoResponseDTO { Id = p.Id, Nome = p.Nome };
    }

    public async Task CriarAsync(CriarProdutoDTO dto)
    {
        var produto = new Produto(dto.Nome);
        await _repo.AdicionarAsync(produto);
    }

    public async Task AtualizarAsync(int id, AtualizarProdutoDTO dto)
    {
        var produto = await _repo.ObterPorIdAsync(id);
        if (produto == null) throw new Exception("Produto não encontrado");

        produto.AtualizarNome(dto.Nome);
        await _repo.AtualizarAsync(produto);
    }

    public async Task RemoverAsync(int id)
    {
        var produto = await _repo.ObterPorIdAsync(id);
        if (produto == null) throw new Exception("Produto não encontrado");

        await _repo.RemoverAsync(produto);
    }
}
