// Client Management Functions

async function loadClientes(pageNumber = 1, pageSize = 5) {
    if (!window.currentTenantId) {
        $('#clientesTableBody').html('<tr><td colspan="5" class="text-center text-muted">Selecione um tenant</td></tr>');
        return;
    }

    $('#loadingClientes').show();
    try {
        const response = await apiCall(`/api/clientes/paged?pageNumber=${pageNumber}&pageSize=${pageSize}`, 'GET', null, true);
        const clientes = response.data;
        const tbody = $('#clientesTableBody');
        tbody.empty();

        if (clientes.length === 0) {
            tbody.append('<tr><td colspan="5" class="text-center text-muted">Nenhum cliente encontrado</td></tr>');
            $('#totalClientes').text(0);
            $('#clientesPagination').empty();
            return;
        }

        clientes.forEach(cliente => {
            tbody.append(`
                <tr>
                    <td><strong>${cliente.nome}</strong></td>
                    <td>${cliente.email}</td>
                    <td>${formatCPF(cliente.cpf)}</td>
                    <td>${cliente.telefone}</td>
                    <td class="text-center">
                        <button class="action-btn view" onclick="viewCliente('${cliente.id}')">
                            <i class="bi bi-eye"></i>
                        </button>
                        <button class="action-btn edit" onclick="editCliente('${cliente.id}')">
                            <i class="bi bi-pencil"></i>
                        </button>
                        <button class="action-btn delete" onclick="deleteCliente('${cliente.id}')">
                            <i class="bi bi-trash"></i>
                        </button>
                    </td>
                </tr>
            `);
        });

        $('#totalClientes').text(response.totalCount);
        $('#clientesPageSize').val(response.pageSize);
        
        const paginationHtml = generatePagination(response.pageNumber, response.pageSize, response.totalPages, response.hasNextPage, response.hasPreviousPage, 'loadClientes');
        $('#clientesPagination').html(paginationHtml);
        
        const selectCliente = $('#pedidoCliente');
        selectCliente.empty().append('<option value="">Selecione um cliente</option>');
        clientes.forEach(cliente => {
            selectCliente.append(`<option value="${cliente.id}">${cliente.nome}</option>`);
        });

    } catch (error) {
        showAlert('Erro ao carregar clientes: ' + error.message, 'danger');
    } finally {
        $('#loadingClientes').hide();
    }
}

async function saveCliente() {
    const id = $('#clienteId').val();
    const data = {
        nome: $('#clienteNome').val(),
        email: $('#clienteEmail').val(),
        cpf: $('#clienteCpf').val().replace(/\D/g, ''),
        telefone: $('#clienteTelefone').val().replace(/\D/g, ''),
        endereco: $('#clienteEndereco').val()
    };

    try {
        if (id) {
            await apiCall(`/api/clientes/${id}`, 'PUT', data, true);
            showAlert('Cliente atualizado com sucesso!');
        } else {
            await apiCall('/api/clientes', 'POST', data, true);
            showAlert('Cliente criado com sucesso!');
        }
        
        $('#clienteModal').modal('hide');
        $('#clienteForm')[0].reset();
        $('#clienteId').val('');
        loadClientes();
    } catch (error) {
        showAlert('Erro ao salvar cliente: ' + error.message, 'danger');
    }
}

async function editCliente(id) {
    try {
        const cliente = await apiCall(`/api/clientes/${id}`, 'GET', null, true);
        $('#clienteId').val(cliente.id);
        $('#clienteNome').val(cliente.nome);
        $('#clienteEmail').val(cliente.email);
        $('#clienteCpf').val(cliente.cpf);
        $('#clienteTelefone').val(cliente.telefone);
        $('#clienteEndereco').val(cliente.endereco);
        $('#clienteModal').modal('show');
    } catch (error) {
        showAlert('Erro ao carregar cliente: ' + error.message, 'danger');
    }
}

async function viewCliente(id) {
    try {
        const cliente = await apiCall(`/api/clientes/${id}`, 'GET', null, true);
        const pedidos = await apiCall(`/api/Pedidos/cliente/${id}`, 'GET', null, true);

        const info = `
            <div class="cliente-info">
                <div class="row">
                    <div class="col-md-6">
                        <h6><i class="bi bi-person-circle me-2"></i>Informações Pessoais</h6>
                        <p><strong>Nome:</strong> ${cliente.nome}</p>
                        <p><strong>Email:</strong> ${cliente.email}</p>
                        <p><strong>CPF:</strong> ${formatCPF(cliente.cpf)}</p>
                        <p><strong>Telefone:</strong> ${cliente.telefone}</p>
                    </div>
                    <div class="col-md-6">
                        <h6><i class="bi bi-graph-up me-2"></i>Estatísticas</h6>
                        <p><strong>Total de Pedidos:</strong> ${pedidos.length}</p>
                        <p><strong>Data de Cadastro:</strong> ${formatDate(cliente.dataCriacao)}</p>
                    </div>
                </div>
                ${pedidos.length > 0 ? `
                <div class="mt-3">
                    <h6><i class="bi bi-cart me-2"></i>Últimos Pedidos</h6>
                    <div class="table-responsive">
                        <table class="table table-sm">
                            <thead>
                                <tr>
                                    <th>ID</th>
                                    <th>Data</th>
                                    <th>Status</th>
                                    <th>Total</th>
                                </tr>
                            </thead>
                            <tbody>
                                ${pedidos.slice(0, 5).map(pedido => `
                                    <tr>
                                        <td>${pedido.id}</td>
                                        <td>${formatDate(pedido.dataCriacao)}</td>
                                        <td><span class="badge bg-${pedido.status === 'Concluido' ? 'success' : pedido.status === 'Pendente' ? 'warning' : 'secondary'}">${pedido.status}</span></td>
                                        <td>${formatCurrency(pedido.valorTotal)}</td>
                                    </tr>
                                `).join('')}
                            </tbody>
                        </table>
                        ${pedidos.length > 5 ? `<small class="text-muted">Mostrando os 5 pedidos mais recentes de ${pedidos.length} total</small>` : ''}
                    </div>
                </div>
                ` : '<div class="mt-3"><p class="text-muted"><i class="bi bi-info-circle me-2"></i>Este cliente ainda não fez nenhum pedido.</p></div>'}
            </div>
        `;

        const modal = $(`
            <div class="modal fade" tabindex="-1">
                <div class="modal-dialog modal-lg">
                    <div class="modal-content">
                        <div class="modal-header">
                            <h5 class="modal-title"><i class="bi bi-person-circle me-2"></i>${cliente.nome}</h5>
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
        showAlert('Erro ao carregar informações do cliente: ' + error.message, 'danger');
    }
}

async function deleteCliente(id) {
    if (!confirm('Deseja realmente excluir este cliente?')) return;

    try {
        await apiCall(`/api/clientes/${id}`, 'DELETE', null, true);
        showAlert('Cliente excluído com sucesso!');
        loadClientes();
    } catch (error) {
        showAlert('Erro ao excluir cliente: ' + error.message, 'danger');
    }
}

// Make functions globally accessible
window.editCliente = editCliente;
window.viewCliente = viewCliente;
window.deleteCliente = deleteCliente;