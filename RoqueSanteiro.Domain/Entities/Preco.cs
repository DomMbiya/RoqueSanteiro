using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RoqueSanteiro.Domain.Entities;

public class Preco
{
    public int Id { get; private set; }
    public int ProdutoId { get; private set; }
    public int SupermercadoId { get; private set; }
    public decimal Valor { get; private set; }
    public DateTime DataAtualizacao { get; private set; }

    public Preco(int produtoId, int supermercadoId, decimal valor)
    {
        if (valor <= 0)
            throw new ArgumentException("Preço deve ser maior que zero");

        ProdutoId = produtoId;
        SupermercadoId = supermercadoId;
        Valor = valor;
        DataAtualizacao = DateTime.UtcNow;
    }

    public void AtualizarPreco(decimal novoValor)
    {
        if (novoValor <= 0)
            throw new ArgumentException("Preço inválido");

        Valor = novoValor;
        DataAtualizacao = DateTime.UtcNow;
    }
}
