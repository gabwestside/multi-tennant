using MarketMultiTenant.Domain.Enums;

namespace MarketMultiTenant.Domain.Entities
{
    public class Pedido : BaseEntity
    {
        public long ClienteId { get; private set; }
        public Cliente Cliente { get; private set; }
        public DateTime DataPedido { get; set; }
        public decimal ValorTotal { get; private set; }
        public StatusPedido Status { get; private set; }

        private readonly List<ItemPedido> _itens = new();
        public IReadOnlyCollection<ItemPedido> Itens => _itens.AsReadOnly();

        private Pedido() { } // Para EF Core

        public Pedido(long clienteId)
        {
            if (clienteId <= 0)
                throw new ArgumentException("ClienteId inválido", nameof(clienteId));

            ClienteId = clienteId;
            DataPedido = DateTime.UtcNow;
            Status = StatusPedido.Pendente;
            ValorTotal = 0;
        }

        public void AdicionarItem(Produto produto, int quantidade)
        {
            if (produto == null)
                throw new ArgumentNullException(nameof(produto));

            if (quantidade <= 0)
                throw new ArgumentException("Quantidade deve ser maior que zero", nameof(quantidade));

            if (Status != StatusPedido.Pendente)
                throw new InvalidOperationException("Não é possível adicionar itens a um pedido já processado");

            var itemExistente = _itens.FirstOrDefault(i => i.ProdutoId == produto.Id);

            if (itemExistente != null)
            {
                itemExistente.AtualizarQuantidade(itemExistente.Quantidade + quantidade);
            }
            else
            {
                var novoItem = new ItemPedido(produto.Id, quantidade, produto.Preco);
                _itens.Add(novoItem);
            }

            RecalcularValorTotal();
        }

        public void RemoverItem(int itemId)
        {
            if (Status != StatusPedido.Pendente)
                throw new InvalidOperationException("Não é possível remover itens de um pedido já processado");

            var item = _itens.FirstOrDefault(i => i.Id == itemId);
            if (item != null)
            {
                _itens.Remove(item);
                RecalcularValorTotal();
            }
        }

        public void ProcessarPedido()
        {
            if (Status != StatusPedido.Pendente)
                throw new InvalidOperationException("Pedido já foi processado");

            if (!_itens.Any())
                throw new InvalidOperationException("Pedido não possui itens");

            Status = StatusPedido.Processando;
        }

        public void ConcluirPedido()
        {
            if (Status != StatusPedido.Processando)
                throw new InvalidOperationException("Pedido deve estar em processamento");

            Status = StatusPedido.Concluido;
        }

        public void CancelarPedido()
        {
            if (Status == StatusPedido.Concluido)
                throw new InvalidOperationException("Não é possível cancelar um pedido concluído");

            Status = StatusPedido.Cancelado;
        }

        private void RecalcularValorTotal()
        {
            ValorTotal = _itens.Sum(i => i.Subtotal);
        }
    }
}
