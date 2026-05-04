using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using RoqueSanteiro.Domain.Entities;

namespace RoqueSanteiro.Domain.Interfaces;

public interface IProdutoRepository
{
    Task<List<Produto>> ObterTodosAsync();
    Task<Produto> ObterPorIdAsync(int id);
    Task AdicionarAsync(Produto produto);
    Task AtualizarAsync(Produto produto);
    Task RemoverAsync(Produto produto);
}
