// Product Management Functions

async function loadProdutos(pageNumber = 1, pageSize = 5) {
    if (!window.currentTenantId) {
        $('#produtosTableBody').html('<tr><td colspan="6" class="text-center text-muted">Selecione um tenant</td></tr>');
        return;
    }

    $('#loadingProdutos').show();
    try {
        const response = await apiCall(`/api/produtos/paged?pageNumber=${pageNumber}&pageSize=${pageSize}`, 'GET', null, true);
        const produtos = response.data;
        const tbody = $('#produtosTableBody');
        tbody.empty();

        if (produtos.length === 0) {
            tbody.append('<tr><td colspan="6" class="text-center text-muted">Nenhum produto encontrado</td></tr>');
            $('#totalProdutos').text(0);
            $('#produtosPagination').empty();
            return;
        }

        produtos.forEach(produto => {
            tbody.append(`
                <tr>
                    <td><strong>${produto.nome}</strong><br><small class="text-muted">${produto.descricao}</small></td>
                    <td><span class="badge bg-primary">${produto.categoria}</span></td>
                    <td><strong>${formatCurrency(produto.preco)}</strong></td>
                    <td>
                        <span class="badge-status ${produto.estoqueAtual > 10 ? 'badge-success' : produto.estoqueAtual > 0 ? 'badge-warning' : 'badge-danger'}">
                            ${produto.estoqueAtual} unidades
                        </span>
                    </td>
                    <td>${formatDate(produto.dataCriacao)}</td>
                    <td class="text-center">
                        <button class="action-btn edit" onclick="editProduto('${produto.id}')">
                            <i class="bi bi-pencil"></i>
                        </button>
                        <button class="action-btn delete" onclick="deleteProduto('${produto.id}')">
                            <i class="bi bi-trash"></i>
                        </button>
                    </td>
                </tr>
            `);
        });

        $('#totalProdutos').text(response.totalCount);
        $('#produtosPageSize').val(response.pageSize);
        
        const paginationHtml = generatePagination(response.pageNumber, response.pageSize, response.totalPages, response.hasNextPage, response.hasPreviousPage, 'loadProdutos');
        $('#produtosPagination').html(paginationHtml);
        
    } catch (error) {
        showAlert('Erro ao carregar produtos: ' + error.message, 'danger');
    } finally {
        $('#loadingProdutos').hide();
    }
}

async function saveProduto() {
    const id = $('#produtoId').val();
    const data = {
        nome: $('#produtoNome').val(),
        descricao: $('#produtoDescricao').val(),
        preco: parseFloat($('#produtoPreco').val()),
        estoqueAtual: parseInt($('#produtoEstoque').val()),
        categoria: $('#produtoCategoria').val()
    };

    try {
        if (id) {
            await apiCall(`/api/produtos/${id}`, 'PUT', data, true);
            showAlert('Produto atualizado com sucesso!');
        } else {
            await apiCall('/api/produtos', 'POST', data, true);
            showAlert('Produto criado com sucesso!');
        }
        
        $('#produtoModal').modal('hide');
        $('#produtoForm')[0].reset();
        $('#produtoId').val('');
        loadProdutos();
    } catch (error) {
        showAlert('Erro ao salvar produto: ' + error.message, 'danger');
    }
}

async function editProduto(id) {
    try {
        const produto = await apiCall(`/api/produtos/${id}`, 'GET', null, true);
        $('#produtoId').val(produto.id);
        $('#produtoNome').val(produto.nome);
        $('#produtoDescricao').val(produto.descricao);
        $('#produtoPreco').val(produto.preco);
        $('#produtoEstoque').val(produto.estoqueAtual);
        $('#produtoCategoria').val(produto.categoria);
        $('#produtoModal').modal('show');
    } catch (error) {
        showAlert('Erro ao carregar produto: ' + error.message, 'danger');
    }
}

async function deleteProduto(id) {
    if (!confirm('Deseja realmente excluir este produto?')) return;

    try {
        await apiCall(`/api/produtos/${id}`, 'DELETE', null, true);
        showAlert('Produto excluído com sucesso!');
        loadProdutos();
    } catch (error) {
        showAlert('Erro ao excluir produto: ' + error.message, 'danger');
    }
}

// Make functions globally accessible
window.editProduto = editProduto;
window.deleteProduto = deleteProduto;