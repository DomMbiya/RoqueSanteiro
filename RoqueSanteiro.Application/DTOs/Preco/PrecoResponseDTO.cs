using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RoqueSanteiro.Application.DTOs.Preco
{
    public class PrecoResponseDTO
    {
        public int Id { get; set; }
        public int ProdutoId { get; set; }
        public int SupermercadoId { get; set; }
        public decimal Valor { get; set; }
        public DateTime DataAtualizacao { get; set; }
    }
}
