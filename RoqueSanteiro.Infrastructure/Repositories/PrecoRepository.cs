using Microsoft.EntityFrameworkCore;
using RoqueSanteiro.Domain.Entities;
using RoqueSanteiro.Domain.Interfaces;
using RoqueSanteiro.Infrastructure.Data;

namespace RoqueSanteiro.Infrastructure.Repositories;

public class PrecoRepository : IPrecoRepository
{
    private readonly AppDbContext _context;

    public PrecoRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Preco>> ObterTodosAsync()
        => await _context.Precos.ToListAsync();

    public async Task<Preco> ObterPorIdAsync(int id)
        => await _context.Precos.FindAsync(id);

    public async Task AdicionarAsync(Preco preco)
    {
        await _context.Precos.AddAsync(preco);
        await _context.SaveChangesAsync();
    }

    public async Task AtualizarAsync(Preco preco)
    {
        _context.Precos.Update(preco);
        await _context.SaveChangesAsync();
    }

    public async Task RemoverAsync(Preco preco)
    {
        _context.Precos.Remove(preco);
        await _context.SaveChangesAsync();
    }
}