using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using RoqueSanteiro.Domain.Entities;

namespace RoqueSanteiro.Domain.Interfaces;

public interface IPrecoRepository
{
    Task<List<Preco>> ObterTodosAsync();
    Task<Preco> ObterPorIdAsync(int id);
    Task AdicionarAsync(Preco preco);
    Task AtualizarAsync(Preco preco);
    Task RemoverAsync(Preco preco);
}
