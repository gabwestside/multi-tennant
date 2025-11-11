using MarketMultiTenant.Application.DTOs;
using MarketMultiTenant.Application.DTOs.Common;
using MarketMultiTenant.Domain.Entities;
using MarketMultiTenant.Domain.Repositories;

namespace MarketMultiTenant.Application.Services
{
    public class ClienteService : IClienteService
    {
        private readonly IUnitOfWork _unitOfWork;

        public ClienteService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<IEnumerable<ClienteDto>>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                var clientes = await _unitOfWork.Clientes.GetAllAsync(cancellationToken);
                var clientesDto = clientes.Select(MapToDto);
                return Result<IEnumerable<ClienteDto>>.Ok(clientesDto);
            }
            catch (Exception ex)
            {
                return Result<IEnumerable<ClienteDto>>.Fail($"Erro ao buscar clientes: {ex.Message}");
            }
        }

        public async Task<Result<PagedResult<ClienteDto>>> GetPagedAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
        {
            try
            {
                if (pageNumber < 1) pageNumber = 1;
                if (pageSize < 1) pageSize = 10;
                if (pageSize > 100) pageSize = 100;

                var (items, totalCount) = await _unitOfWork.Clientes.GetPagedAsync(pageNumber, pageSize, cancellationToken);
                var clientesDto = items.Select(MapToDto);

                var pagedResult = new PagedResult<ClienteDto>(clientesDto, pageNumber, pageSize, totalCount);
                return Result<PagedResult<ClienteDto>>.Ok(pagedResult);
            }
            catch (Exception ex)
            {
                return Result<PagedResult<ClienteDto>>.Fail($"Erro ao buscar clientes paginados: {ex.Message}");
            }
        }

        public async Task<Result<ClienteDto>> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            try
            {
                var cliente = await _unitOfWork.Clientes.GetByIdentifierAsync(id, cancellationToken);

                if (cliente == null)
                    return Result<ClienteDto>.Fail("Cliente não encontrado");

                return Result<ClienteDto>.Ok(MapToDto(cliente));
            }
            catch (Exception ex)
            {
                return Result<ClienteDto>.Fail($"Erro ao buscar cliente: {ex.Message}");
            }
        }

        public async Task<Result<ClienteComPedidosDto>> GetWithPedidosAsync(Guid id, CancellationToken cancellationToken = default)
        {
            try
            {
                var cliente = await _unitOfWork.Clientes.GetWithPedidosAsync(id, cancellationToken);

                if (cliente == null)
                    return Result<ClienteComPedidosDto>.Fail("Cliente não encontrado");

                return Result<ClienteComPedidosDto>.Ok(MapToComPedidosDto(cliente));
            }
            catch (Exception ex)
            {
                return Result<ClienteComPedidosDto>.Fail($"Erro ao buscar cliente: {ex.Message}");
            }
        }

        public async Task<Result<ClienteDto>> CreateAsync(CriarClienteRequest request, CancellationToken cancellationToken = default)
        {
            try
            {
                if (await _unitOfWork.Clientes.ExistsByEmailAsync(request.Email, cancellationToken))
                    return Result<ClienteDto>.Fail("Já existe um cliente com este email");

                var cliente = new Cliente(
                    request.Nome,
                    request.Email,
                    request.Telefone,
                    request.Cpf,
                    request.Endereco
                );

                await _unitOfWork.Clientes.AddAsync(cliente, cancellationToken);
                await _unitOfWork.CommitAsync(cancellationToken);

                return Result<ClienteDto>.Ok(MapToDto(cliente));
            }
            catch (ArgumentException ex)
            {
                return Result<ClienteDto>.Fail(ex.Message);
            }
            catch (Exception ex)
            {
                return Result<ClienteDto>.Fail($"Erro ao criar cliente: {ex.Message}");
            }
        }

        public async Task<Result<ClienteDto>> UpdateAsync(Guid id, AtualizarClienteRequest request, CancellationToken cancellationToken = default)
        {
            try
            {
                var cliente = await _unitOfWork.Clientes.GetByIdentifierAsync(id, cancellationToken);

                if (cliente == null)
                    return Result<ClienteDto>.Fail("Cliente não encontrado");

                cliente.AtualizarInformacoes(request.Nome, request.Email, request.Telefone, request.Endereco);
                cliente.AtualizarDataModificacao();

                await _unitOfWork.Clientes.UpdateAsync(cliente, cancellationToken);
                await _unitOfWork.CommitAsync(cancellationToken);

                return Result<ClienteDto>.Ok(MapToDto(cliente));
            }
            catch (ArgumentException ex)
            {
                return Result<ClienteDto>.Fail(ex.Message);
            }
            catch (Exception ex)
            {
                return Result<ClienteDto>.Fail($"Erro ao atualizar cliente: {ex.Message}");
            }
        }

        public async Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
        {
            try
            {
                var cliente = await _unitOfWork.Clientes.GetByIdentifierAsync(id, cancellationToken);

                if (cliente == null)
                    return Result.Fail("Cliente não encontrado");

                await _unitOfWork.Clientes.DeleteAsync(cliente, cancellationToken);
                await _unitOfWork.CommitAsync(cancellationToken);

                return Result.Ok();
            }
            catch (Exception ex)
            {
                return Result.Fail($"Erro ao deletar cliente: {ex.Message}");
            }
        }

        private static ClienteDto MapToDto(Cliente cliente)
        {
            return new ClienteDto(
                cliente.Identifier,
                cliente.Nome,
                cliente.Email,
                cliente.Telefone,
                cliente.Cpf,
                cliente.Endereco,
                cliente.DataCriacao
            );
        }

        private static ClienteComPedidosDto MapToComPedidosDto(Cliente cliente)
        {
            var pedidos = cliente.Pedidos.Select(p => new PedidoResumoDto(
                p.Identifier,
                p.ValorTotal,
                p.Status.ToString(),
                p.DataCriacao
            ));

            return new ClienteComPedidosDto(
                cliente.Identifier,
                cliente.Nome,
                cliente.Email,
                cliente.Telefone,
                cliente.Cpf,
                cliente.Endereco,
                cliente.DataCriacao,
                pedidos
            );
        }
    }
}
