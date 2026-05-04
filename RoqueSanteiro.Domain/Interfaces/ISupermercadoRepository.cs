using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using RoqueSanteiro.Domain.Entities;

namespace RoqueSanteiro.Domain.Interfaces;

public interface ISupermercadoRepository
{
    Task<List<Supermercado>> ObterTodosAsync();
    Task<Supermercado> ObterPorIdAsync(int id);
    Task AdicionarAsync(Supermercado supermercado);
    Task AtualizarAsync(Supermercado supermercado);
    Task RemoverAsync(Supermercado supermercado);
}
