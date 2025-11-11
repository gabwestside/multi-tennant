using System.ComponentModel.DataAnnotations;

namespace MarketMultiTenant.API.Models.Pedidos
{
    public class PedidoResponse
    {
        public Guid Id { get; set; }
        public Guid ClienteId { get; set; }
        public string NomeCliente { get; set; } = string.Empty;
        public decimal ValorTotal { get; set; }
        public string Status { get; set; } = string.Empty;
        public DateTime DataCriacao { get; set; }
        public IEnumerable<ItemPedidoResponse> Itens { get; set; } = new List<ItemPedidoResponse>();
    }

    public class ItemPedidoResponse
    {
        public Guid Id { get; set; }
        public Guid ProdutoId { get; set; }
        public string NomeProduto { get; set; } = string.Empty;
        public int Quantidade { get; set; }
        public decimal PrecoUnitario { get; set; }
        public decimal Subtotal { get; set; }
    }

    public class CriarPedidoRequest
    {
        [Required(ErrorMessage = "ClienteId é obrigatório")]
        public Guid ClienteId { get; set; }

        [Required(ErrorMessage = "Itens são obrigatórios")]
        [MinLength(1, ErrorMessage = "Pedido deve conter pelo menos um item")]
        public IEnumerable<ItemPedidoRequest> Itens { get; set; } = new List<ItemPedidoRequest>();
    }

    public class ItemPedidoRequest
    {
        [Required(ErrorMessage = "ProdutoId é obrigatório")]
        public Guid ProdutoId { get; set; }

        [Required(ErrorMessage = "Quantidade é obrigatória")]
        [Range(1, int.MaxValue, ErrorMessage = "Quantidade deve ser maior que zero")]
        public int Quantidade { get; set; }
    }

    public class PagedPedidosResponse
    {
        public IEnumerable<PedidoResponse> Data { get; set; } = new List<PedidoResponse>();
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public int TotalCount { get; set; }
        public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
        public bool HasNextPage => PageNumber < TotalPages;
        public bool HasPreviousPage => PageNumber > 1;
    }
}