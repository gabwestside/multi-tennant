// Order Management Functions

async function loadPedidos(pageNumber = 1, pageSize = 5) {
    if (!window.currentTenantId) {
        $('#pedidosTableBody').html('<tr><td colspan="5" class="text-center text-muted">Selecione um tenant</td></tr>');
        return;
    }

    $('#loadingPedidos').show();
    try {
        const response = await apiCall(`/api/pedidos/paged?pageNumber=${pageNumber}&pageSize=${pageSize}`, 'GET', null, true);
        const pedidos = response.data;
        const tbody = $('#pedidosTableBody');
        tbody.empty();

        if (pedidos.length === 0) {
            tbody.append('<tr><td colspan="5" class="text-center text-muted">Nenhum pedido encontrado</td></tr>');
            $('#totalPedidos').text(0);
            $('#pedidosPagination').empty();
            return;
        }

        pedidos.forEach(pedido => {
            const statusMap = {
                'Pendente': 'badge-warning',
                'Processando': 'badge-primary',
                'Concluido': 'badge-success',
                'Cancelado': 'badge-danger'
            };

            tbody.append(`
                <tr>
                    <td>${pedido.nomeCliente || 'Cliente N/A'}</td>
                    <td>${formatDateTime(pedido.dataCriacao)}</td>
                    <td><strong>${formatCurrency(pedido.valorTotal)}</strong></td>
                    <td><span class="badge-status ${statusMap[pedido.status]}">${pedido.status}</span></td>
                    <td class="text-center">
                        <button class="action-btn view" onclick="viewPedido('${pedido.id}')">
                            <i class="bi bi-eye"></i>
                        </button>
                    </td>
                </tr>
            `);
        });

        $('#totalPedidos').text(response.totalCount);
        $('#pedidosPageSize').val(response.pageSize);
        
        const paginationHtml = generatePagination(response.pageNumber, response.pageSize, response.totalPages, response.hasNextPage, response.hasPreviousPage, 'loadPedidos');
        $('#pedidosPagination').html(paginationHtml);
        
    } catch (error) {
        showAlert('Erro ao carregar pedidos: ' + error.message, 'danger');
    } finally {
        $('#loadingPedidos').hide();
    }
}

async function loadProdutosForPedido() {
    if (!currentTenantId) return;

    try {
        const produtos = await apiCall('/api/Produtos', 'GET', null, true);
        const selects = $('.produto-select');
        
        selects.each(function() {
            $(this).empty().append('<option value="">Selecione um produto</option>');
            produtos.forEach(produto => {
                $(this).append(`<option value="${produto.id}" data-preco="${produto.preco}">${produto.nome} - ${formatCurrency(produto.preco)}</option>`);
            });
        });
    } catch (error) {
        console.error('Erro ao carregar produtos:', error);
    }
}

async function savePedido() {
    const clienteId = $('#pedidoCliente').val();
    
    if (!clienteId) {
        showAlert('Selecione um cliente', 'warning');
        return;
    }

    const itens = [];
    $('.pedido-item').each(function() {
        const produtoId = $(this).find('.produto-select').val();
        const quantidade = parseInt($(this).find('.quantidade-input').val());
        
        if (produtoId && quantidade > 0) {
            itens.push({ produtoId, quantidade });
        }
    });

    if (itens.length === 0) {
        showAlert('Adicione pelo menos um produto ao pedido', 'warning');
        return;
    }

    const data = {
        clienteId,
        itens
    };

    try {
        await apiCall('/api/pedidos', 'POST', data, true);
        showAlert('Pedido criado com sucesso!');
        $('#pedidoModal').modal('hide');
        $('#pedidoForm')[0].reset();
        $('#pedidoItens').html(`
            <div class="row mb-2 pedido-item">
                <div class="col-md-8">
                    <select class="form-select produto-select" required>
                        <option value="">Selecione um produto</option>
                    </select>
                </div>
                <div class="col-md-3">
                    <input type="number" class="form-control quantidade-input" placeholder="Qtd" min="1" required>
                </div>
                <div class="col-md-1">
                    <button type="button" class="btn btn-danger remove-item-btn" style="display: none;">
                        <i class="bi bi-trash"></i>
                    </button>
                </div>
            </div>
        `);
        loadPedidos();
    } catch (error) {
        showAlert('Erro ao criar pedido: ' + error.message, 'danger');
    }
}

async function viewPedido(id) {
    try {
        const pedido = await apiCall(`/api/pedidos/${id}`, 'GET', null, true);
        
        let itensHTML = '<ul>';
        if (pedido.itens && pedido.itens.length > 0) {
            pedido.itens.forEach(item => {
                itensHTML += `<li>${item.nomeProduto || 'Produto'} - Qtd: ${item.quantidade} - ${formatCurrency(item.precoUnitario || 0)}</li>`;
            });
        }
        itensHTML += '</ul>';

        const info = `
            <div class="alert alert-info">
                <h5>Detalhes do Pedido</h5>
                <p><strong>Cliente:</strong> ${pedido.nomeCliente || 'N/A'}</p>
                <p><strong>Data:</strong> ${formatDateTime(pedido.dataCriacao)}</p>
                <p><strong>Status:</strong> ${pedido.status}</p>
                <p><strong>Total:</strong> ${formatCurrency(pedido.valorTotal)}</p>
                <p><strong>Itens:</strong></p>
                ${itensHTML}
            </div>
        `;

        const modal = $(`
            <div class="modal fade" tabindex="-1">
                <div class="modal-dialog">
                    <div class="modal-content">
                        <div class="modal-header">
                            <h5 class="modal-title">Pedido #${pedido.id}</h5>
                            <button type="button" class="btn-close" data-bs-dismiss="modal"></button>
                        </div>
                        <div class="modal-body">${info}</div>
                        <div class="modal-footer">
                            <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">Fechar</button>
                        </div>
                    </div>
                </div>
            </div>
        `);

        $('body').append(modal);
        modal.modal('show');
        modal.on('hidden.bs.modal', function() {
            modal.remove();
        });

    } catch (error) {
        showAlert('Erro ao carregar pedido: ' + error.message, 'danger');
    }
}

// Make functions globally accessible
window.viewPedido = viewPedido;