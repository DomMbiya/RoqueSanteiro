using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RoqueSanteiro.Domain.Entities;

public class Supermercado
{
    public int Id { get; private set; }
    public string Nome { get; private set; }
    public string Cidade { get; private set; }

    public Supermercado(string nome, string cidade)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new ArgumentException("Nome inválido");

        if (string.IsNullOrWhiteSpace(cidade))
            throw new ArgumentException("Cidade inválida");

        Nome = nome;
        Cidade = cidade;
    }
    public void Atualizar(string nome, string cidade)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new ArgumentException("Nome inválido");

        if (string.IsNullOrWhiteSpace(cidade))
            throw new ArgumentException("Cidade inválida");

        Nome = nome;
        Cidade = cidade;
    }
}
