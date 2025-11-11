using System.ComponentModel.DataAnnotations;

namespace MarketMultiTenant.API.Models.Produtos
{
    public class ProdutoResponse
    {
        public Guid Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Descricao { get; set; } = string.Empty;
        public decimal Preco { get; set; }
        public int EstoqueAtual { get; set; }
        public string Categoria { get; set; } = string.Empty;
        public DateTime DataCriacao { get; set; }
    }

    public class CriarProdutoRequest
    {
        [Required(ErrorMessage = "Nome é obrigatório")]
        [MinLength(2, ErrorMessage = "Nome deve ter pelo menos 2 caracteres")]
        public string Nome { get; set; } = string.Empty;

        [Required(ErrorMessage = "Descrição é obrigatória")]
        public string Descricao { get; set; } = string.Empty;

        [Required(ErrorMessage = "Preço é obrigatório")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Preço deve ser maior que zero")]
        public decimal Preco { get; set; }

        [Required(ErrorMessage = "Estoque atual é obrigatório")]
        [Range(0, int.MaxValue, ErrorMessage = "Estoque deve ser maior ou igual a zero")]
        public int EstoqueAtual { get; set; }

        [Required(ErrorMessage = "Categoria é obrigatória")]
        public string Categoria { get; set; } = string.Empty;
    }

    public class AtualizarProdutoRequest
    {
        [Required(ErrorMessage = "Nome é obrigatório")]
        [MinLength(2, ErrorMessage = "Nome deve ter pelo menos 2 caracteres")]
        public string Nome { get; set; } = string.Empty;

        [Required(ErrorMessage = "Descrição é obrigatória")]
        public string Descricao { get; set; } = string.Empty;

        [Required(ErrorMessage = "Preço é obrigatório")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Preço deve ser maior que zero")]
        public decimal Preco { get; set; }

        [Required(ErrorMessage = "Estoque atual é obrigatório")]
        [Range(0, int.MaxValue, ErrorMessage = "Estoque deve ser maior ou igual a zero")]
        public int EstoqueAtual { get; set; }

        [Required(ErrorMessage = "Categoria é obrigatória")]
        public string Categoria { get; set; } = string.Empty;
    }

    public class AtualizarEstoqueRequest
    {
        [Required(ErrorMessage = "Quantidade é obrigatória")]
        public int Quantidade { get; set; }
    }

    public class PagedProdutosResponse
    {
        public IEnumerable<ProdutoResponse> Data { get; set; } = new List<ProdutoResponse>();
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public int TotalCount { get; set; }
        public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
        public bool HasNextPage => PageNumber < TotalPages;
        public bool HasPreviousPage => PageNumber > 1;
    }
}