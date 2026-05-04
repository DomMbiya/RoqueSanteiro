using RoqueSanteiro.Application.DTOs.Preco;
using RoqueSanteiro.Domain.Entities;
using RoqueSanteiro.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public class PrecoService
{
    private readonly IPrecoRepository _repo;

    public PrecoService(IPrecoRepository repo)
    {
        _repo = repo;
    }

    // 🔹 LISTAR TODOS
    public async Task<List<PrecoResponseDTO>> ListarAsync()
    {
        var dados = await _repo.ObterTodosAsync();

        return dados.Select(p => new PrecoResponseDTO
        {
            Id = p.Id,
            ProdutoId = p.ProdutoId,
            SupermercadoId = p.SupermercadoId,
            Valor = p.Valor,
            DataAtualizacao = p.DataAtualizacao
        }).ToList();
    }

    // 🔹 OBTER POR ID
    public async Task<PrecoResponseDTO> ObterPorIdAsync(int id)
    {
        var preco = await _repo.ObterPorIdAsync(id);

        if (preco == null)
            throw new Exception("Preço não encontrado");

        return new PrecoResponseDTO
        {
            Id = preco.Id,
            ProdutoId = preco.ProdutoId,
            SupermercadoId = preco.SupermercadoId,
            Valor = preco.Valor,
            DataAtualizacao = preco.DataAtualizacao
        };
    }

    // 🔹 CRIAR
    public async Task CriarAsync(CriarPrecoDTO dto)
    {
        if (dto.Valor <= 0)
            throw new ArgumentException("Preço inválido");

        var preco = new Preco(dto.ProdutoId, dto.SupermercadoId, dto.Valor);

        await _repo.AdicionarAsync(preco);
    }

    // 🔹 ATUALIZAR
    public async Task AtualizarAsync(int id, AtualizarPrecoDTO dto)
    {
        var preco = await _repo.ObterPorIdAsync(id);

        if (preco == null)
            throw new Exception("Preço não encontrado");

        preco.AtualizarPreco(dto.Valor);

        await _repo.AtualizarAsync(preco);
    }

    // 🔹 REMOVER
    public async Task RemoverAsync(int id)
    {
        var preco = await _repo.ObterPorIdAsync(id);

        if (preco == null)
            throw new Exception("Preço não encontrado");

        await _repo.RemoverAsync(preco);
    }
}
