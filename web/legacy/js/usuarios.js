// User Management Functions

async function loadUsuarios(pageNumber = 1, pageSize = 5) {
    $('#loadingUsuarios').show();
    try {
        const response = await apiCall(`/api/users/paged?pageNumber=${pageNumber}&pageSize=${pageSize}`, 'GET', null, true);
        const usuarios = response.data;
        const tbody = $('#usuariosTableBody');
        tbody.empty();

        if (usuarios.length === 0) {
            tbody.append('<tr><td colspan="6" class="text-center text-muted">Nenhum usuário encontrado</td></tr>');
            $('#usuariosPagination').empty();
            return;
        }

        usuarios.forEach(usuario => {
            const statusBadge = usuario.isActive 
                ? '<span class="badge-status badge-success">Ativo</span>'
                : '<span class="badge-status badge-danger">Inativo</span>';

            const roles = usuario.roles && usuario.roles.length > 0 
                ? usuario.roles.map(r => `<span class="badge bg-secondary me-1">${r}</span>`).join('')
                : '<span class="text-muted">Nenhuma</span>';

            tbody.append(`
                <tr>
                    <td><strong>${usuario.fullName}</strong></td>
                    <td>${usuario.email}</td>
                    <td>${usuario.tenantName || '<span class="text-muted">N/A</span>'}</td>
                    <td>${roles}</td>
                    <td>${statusBadge}</td>
                    <td class="text-center">
                        <button class="action-btn ${usuario.isActive ? 'delete' : 'view'}" 
                                onclick="toggleUsuarioStatus('${usuario.id}', ${usuario.isActive})">
                            <i class="bi bi-${usuario.isActive ? 'x-circle' : 'check-circle'}"></i>
                        </button>
                        <button class="action-btn delete" onclick="deleteUsuario('${usuario.id}')">
                            <i class="bi bi-trash"></i>
                        </button>
                    </td>
                </tr>
            `);
        });

        $('#usuariosPageSize').val(response.pageSize);
        
        const paginationHtml = generatePagination(response.pageNumber, response.pageSize, response.totalPages, response.hasNextPage, response.hasPreviousPage, 'loadUsuarios');
        $('#usuariosPagination').html(paginationHtml);
    } catch (error) {
        showAlert('Erro ao carregar usuários: ' + error.message, 'danger');
    } finally {
        $('#loadingUsuarios').hide();
    }
}

async function saveUsuario() {
    const data = {
        firstName: $('#usuarioFirstName').val(),
        lastName: $('#usuarioLastName').val(),
        email: $('#usuarioEmail').val(),
        password: $('#usuarioPassword').val(),
        tenantIdentifier: $('#usuarioTenant').val() || null,
        isActive: $('#usuarioAtivo').is(':checked')
    };

    try {
        await apiCall('/api/users', 'POST', data);
        showAlert('Usuário criado com sucesso!');
        $('#usuarioModal').modal('hide');
        $('#usuarioForm')[0].reset();
        loadUsuarios();
    } catch (error) {
        showAlert('Erro ao criar usuário: ' + error.message, 'danger');
    }
}

async function toggleUsuarioStatus(userId, isActive) {
    const action = isActive ? 'deactivate' : 'activate';
    try {
        await apiCall(`/api/users/${userId}/${action}`, 'PUT');
        showAlert(`Usuário ${action === 'deactivate' ? 'desativado' : 'ativado'} com sucesso!`);
        loadUsuarios();
    } catch (error) {
        showAlert(`Erro ao ${action === 'deactivate' ? 'desativar' : 'ativar'} usuário: ${error.message}`, 'danger');
    }
}

async function deleteUsuario(userId) {
    if (!confirm('Deseja realmente excluir este usuário?')) return;

    try {
        await apiCall(`/api/users/${userId}`, 'DELETE');
        showAlert('Usuário excluído com sucesso!');
        loadUsuarios();
    } catch (error) {
        showAlert('Erro ao excluir usuário: ' + error.message, 'danger');
    }
}

// Make functions globally accessible
window.toggleUsuarioStatus = toggleUsuarioStatus;
window.deleteUsuario = deleteUsuario;