using RoqueSanteiro.Application.DTOs.Supermercado;
using RoqueSanteiro.Domain.Entities;
using RoqueSanteiro.Domain.Entities;
using RoqueSanteiro.Domain.Interfaces;
using RoqueSanteiro.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public class SupermercadoService
{
    private readonly ISupermercadoRepository _repo;

    public SupermercadoService(ISupermercadoRepository repo)
    {
        _repo = repo;
    }

    public async Task<List<SupermercadoResponseDTO>> ListarAsync()
    {
        var dados = await _repo.ObterTodosAsync();

        return dados.Select(s => new SupermercadoResponseDTO
        {
            Id = s.Id,
            Nome = s.Nome,
            Cidade = s.Cidade
        }).ToList();
    }

    public async Task<SupermercadoResponseDTO> ObterPorIdAsync(int id)
    {
        var s = await _repo.ObterPorIdAsync(id);
        if (s == null) throw new Exception("Supermercado não encontrado");

        return new SupermercadoResponseDTO
        {
            Id = s.Id,
            Nome = s.Nome,
            Cidade = s.Cidade
        };
    }

    public async Task CriarAsync(CriarSupermercadoDTO dto)
    {
        var supermercado = new Supermercado(dto.Nome, dto.Cidade);
        await _repo.AdicionarAsync(supermercado);
    }

    public async Task AtualizarAsync(int id, AtualizarSupermercadoDTO dto)
    {
        var supermercado = await _repo.ObterPorIdAsync(id);
        if (supermercado == null)
            throw new Exception("Supermercado não encontrado");

        supermercado.Atualizar(dto.Nome, dto.Cidade);

        await _repo.AtualizarAsync(supermercado);
    }

    public async Task RemoverAsync(int id)
    {
        var supermercado = await _repo.ObterPorIdAsync(id);
        if (supermercado == null)
            throw new Exception("Supermercado não encontrado");

        await _repo.RemoverAsync(supermercado);
    }
}