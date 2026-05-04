using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Microsoft.EntityFrameworkCore;
using RoqueSanteiro.Domain.Entities;
using RoqueSanteiro.Domain.Interfaces;
using RoqueSanteiro.Infrastructure.Data;

namespace RoqueSanteiro.Infrastructure.Repositories;

public class SupermercadoRepository : ISupermercadoRepository
{
    private readonly AppDbContext _context;

    public SupermercadoRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Supermercado>> ObterTodosAsync()
        => await _context.Supermercados.ToListAsync();

    public async Task<Supermercado> ObterPorIdAsync(int id)
        => await _context.Supermercados.FindAsync(id);

    public async Task AdicionarAsync(Supermercado supermercado)
    {
        await _context.Supermercados.AddAsync(supermercado);
        await _context.SaveChangesAsync();
    }

    public async Task AtualizarAsync(Supermercado supermercado)
    {
        _context.Supermercados.Update(supermercado);
        await _context.SaveChangesAsync();
    }

    public async Task RemoverAsync(Supermercado supermercado)
    {
        _context.Supermercados.Remove(supermercado);
        await _context.SaveChangesAsync();
    }
}
