using MarketMultiTenant.Application.DTOs;
using MarketMultiTenant.Application.DTOs.Common;
using MarketMultiTenant.Domain.Entities;
using MarketMultiTenant.Domain.Enums;
using MarketMultiTenant.Domain.Repositories;

namespace MarketMultiTenant.Application.Services
{
    public class PedidoService : IPedidoService
    {
        private readonly IUnitOfWork _unitOfWork;

        public PedidoService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<IEnumerable<PedidoDto>>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                var pedidos = await _unitOfWork.Pedidos.GetAllAsync(cancellationToken);
                var pedidosDto = new List<PedidoDto>();

                foreach (var pedido in pedidos)
                {
                    var pedidoCompleto = await _unitOfWork.Pedidos.GetWithItensAsync(pedido.Identifier, cancellationToken);
                    if (pedidoCompleto != null)
                    {
                        pedidosDto.Add(await MapToDtoAsync(pedidoCompleto));
                    }
                }

                return Result<IEnumerable<PedidoDto>>.Ok(pedidosDto);
            }
            catch (Exception ex)
            {
                return Result<IEnumerable<PedidoDto>>.Fail($"Erro ao buscar pedidos: {ex.Message}");
            }
        }

        public async Task<Result<PagedResult<PedidoDto>>> GetPagedAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
        {
            try
            {
                if (pageNumber < 1) pageNumber = 1;
                if (pageSize < 1) pageSize = 10;
                if (pageSize > 100) pageSize = 100;

                var (items, totalCount) = await _unitOfWork.Pedidos.GetPagedAsync(pageNumber, pageSize, cancellationToken);
                var pedidosDto = new List<PedidoDto>();

                foreach (var pedido in items)
                {
                    var pedidoCompleto = await _unitOfWork.Pedidos.GetWithItensAsync(pedido.Identifier, cancellationToken);
                    if (pedidoCompleto != null)
                    {
                        pedidosDto.Add(await MapToDtoAsync(pedidoCompleto));
                    }
                }

                var pagedResult = new PagedResult<PedidoDto>(pedidosDto, pageNumber, pageSize, totalCount);
                return Result<PagedResult<PedidoDto>>.Ok(pagedResult);
            }
            catch (Exception ex)
            {
                return Result<PagedResult<PedidoDto>>.Fail($"Erro ao buscar pedidos paginados: {ex.Message}");
            }
        }

        public async Task<Result<PedidoDto>> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            try
            {
                var pedido = await _unitOfWork.Pedidos.GetWithItensAsync(id, cancellationToken);

                if (pedido == null)
                    return Result<PedidoDto>.Fail("Pedido não encontrado");

                var pedidoDto = await MapToDtoAsync(pedido);
                return Result<PedidoDto>.Ok(pedidoDto);
            }
            catch (Exception ex)
            {
                return Result<PedidoDto>.Fail($"Erro ao buscar pedido: {ex.Message}");
            }
        }

        public async Task<Result<IEnumerable<PedidoDto>>> GetByClienteIdAsync(Guid clienteId, CancellationToken cancellationToken = default)
        {
            try
            {
                var pedidos = await _unitOfWork.Pedidos.GetByClienteIdAsync(clienteId, cancellationToken);
                var pedidosDto = new List<PedidoDto>();

                foreach (var pedido in pedidos)
                {
                    var pedidoCompleto = await _unitOfWork.Pedidos.GetWithItensAsync(pedido.Identifier, cancellationToken);
                    if (pedidoCompleto != null)
                    {
                        pedidosDto.Add(await MapToDtoAsync(pedidoCompleto));
                    }
                }

                return Result<IEnumerable<PedidoDto>>.Ok(pedidosDto);
            }
            catch (Exception ex)
            {
                return Result<IEnumerable<PedidoDto>>.Fail($"Erro ao buscar pedidos: {ex.Message}");
            }
        }

        public async Task<Result<PedidoDto>> CreateAsync(CriarPedidoRequest request, CancellationToken cancellationToken = default)
        {
            try
            {
                // Validar cliente
                var cliente = await _unitOfWork.Clientes.GetByIdentifierAsync(request.ClienteId, cancellationToken);
                if (cliente == null)
                    return Result<PedidoDto>.Fail("Cliente não encontrado");

                // Validar itens
                if (!request.Itens.Any())
                    return Result<PedidoDto>.Fail("Pedido deve conter pelo menos um item");

                // Criar pedido
                var pedido = new Pedido(cliente.Id);

                // Adicionar itens
                foreach (var itemRequest in request.Itens)
                {
                    var produto = await _unitOfWork.Produtos.GetByIdentifierAsync(itemRequest.ProdutoId, cancellationToken);

                    if (produto == null)
                        return Result<PedidoDto>.Fail($"Produto {itemRequest.ProdutoId} não encontrado");

                    if (produto.EstoqueAtual < itemRequest.Quantidade)
                        return Result<PedidoDto>.Fail($"Estoque insuficiente para o produto {produto.Nome}");

                    pedido.AdicionarItem(produto, itemRequest.Quantidade);

                    // Atualizar estoque
                    produto.AtualizarEstoque(-itemRequest.Quantidade);
                    await _unitOfWork.Produtos.UpdateAsync(produto, cancellationToken);
                }

                await _unitOfWork.Pedidos.AddAsync(pedido, cancellationToken);
                await _unitOfWork.CommitAsync(cancellationToken);

                // Buscar pedido completo
                var pedidoCompleto = await _unitOfWork.Pedidos.GetWithItensAsync(pedido.Identifier, cancellationToken);
                var pedidoDto = await MapToDtoAsync(pedidoCompleto!);

                return Result<PedidoDto>.Ok(pedidoDto);
            }
            catch (ArgumentException ex)
            {
                await _unitOfWork.RollbackAsync(cancellationToken);
                return Result<PedidoDto>.Fail(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                await _unitOfWork.RollbackAsync(cancellationToken);
                return Result<PedidoDto>.Fail(ex.Message);
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackAsync(cancellationToken);
                return Result<PedidoDto>.Fail($"Erro ao criar pedido: {ex.Message}");
            }
        }

        public async Task<Result> ProcessarPedidoAsync(Guid id, CancellationToken cancellationToken = default)
        {
            try
            {
                var pedido = await _unitOfWork.Pedidos.GetByIdentifierAsync(id, cancellationToken);

                if (pedido == null)
                    return Result.Fail("Pedido não encontrado");

                pedido.ProcessarPedido();
                pedido.AtualizarDataModificacao();

                await _unitOfWork.Pedidos.UpdateAsync(pedido, cancellationToken);
                await _unitOfWork.CommitAsync(cancellationToken);

                return Result.Ok();
            }
            catch (InvalidOperationException ex)
            {
                return Result.Fail(ex.Message);
            }
            catch (Exception ex)
            {
                return Result.Fail($"Erro ao processar pedido: {ex.Message}");
            }
        }

        public async Task<Result> ConcluirPedidoAsync(Guid id, CancellationToken cancellationToken = default)
        {
            try
            {
                var pedido = await _unitOfWork.Pedidos.GetByIdentifierAsync(id, cancellationToken);

                if (pedido == null)
                    return Result.Fail("Pedido não encontrado");

                pedido.ConcluirPedido();
                pedido.AtualizarDataModificacao();

                await _unitOfWork.Pedidos.UpdateAsync(pedido, cancellationToken);
                await _unitOfWork.CommitAsync(cancellationToken);

                return Result.Ok();
            }
            catch (InvalidOperationException ex)
            {
                return Result.Fail(ex.Message);
            }
            catch (Exception ex)
            {
                return Result.Fail($"Erro ao concluir pedido: {ex.Message}");
            }
        }

        public async Task<Result> CancelarPedidoAsync(Guid id, CancellationToken cancellationToken = default)
        {
            try
            {
                var pedido = await _unitOfWork.Pedidos.GetWithItensAsync(id, cancellationToken);

                if (pedido == null)
                    return Result.Fail("Pedido não encontrado");

                // Devolver produtos ao estoque se ainda estiver pendente
                if (pedido.Status == StatusPedido.Pendente || pedido.Status == StatusPedido.Processando)
                {
                    foreach (var item in pedido.Itens)
                    {
                        var produto = await _unitOfWork.Produtos.GetByIdAsync(item.ProdutoId);
                        if (produto != null)
                        {
                            produto.AtualizarEstoque(item.Quantidade);
                            await _unitOfWork.Produtos.UpdateAsync(produto, cancellationToken);
                        }
                    }
                }

                pedido.CancelarPedido();
                pedido.AtualizarDataModificacao();

                await _unitOfWork.Pedidos.UpdateAsync(pedido, cancellationToken);
                await _unitOfWork.CommitAsync(cancellationToken);

                return Result.Ok();
            }
            catch (InvalidOperationException ex)
            {
                await _unitOfWork.RollbackAsync(cancellationToken);
                return Result.Fail(ex.Message);
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackAsync(cancellationToken);
                return Result.Fail($"Erro ao cancelar pedido: {ex.Message}");
            }
        }

        private async Task<PedidoDto> MapToDtoAsync(Pedido pedido)
        {
            var itensDto = new List<ItemPedidoDto>();

            foreach (var item in pedido.Itens)
            {
                // item.ProdutoId é long interno; buscar produto e expor Identifier
                var produto = await _unitOfWork.Produtos.GetByIdAsync(item.ProdutoId);

                itensDto.Add(new ItemPedidoDto(
                    produto?.Identifier ?? Guid.Empty,
                    produto?.Identifier ?? Guid.Empty,
                    produto?.Nome ?? "Produto não encontrado",
                    item.Quantidade,
                    item.PrecoUnitario,
                    item.Subtotal
                ));
            }

            return new PedidoDto(
                pedido.Identifier,
                pedido.Cliente?.Identifier ?? Guid.Empty,
                pedido.Cliente?.Nome ?? "Cliente não encontrado",
                pedido.ValorTotal,
                pedido.Status.ToString(),
                pedido.DataCriacao,
                itensDto
            );
        }
    }
}
