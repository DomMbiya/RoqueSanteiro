using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace RoqueSanteiro.Domain.Entities;

public class Produto
{
    public int Id { get; private set; }
    public string Nome { get; private set; }

    // Construtor obrigatório
    public Produto(string nome)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new ArgumentException("Nome do produto não pode ser vazio");

        Nome = nome;
    }

    // Método para atualizar nome (boa prática)
    public void AtualizarNome(string nome)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new ArgumentException("Nome inválido");

        Nome = nome;
    }

}
