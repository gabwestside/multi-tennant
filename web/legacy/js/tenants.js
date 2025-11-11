// Tenant Management Functions

async function loadTenants() {
    try {
        const allTenants = await apiCall('/api/tenants');
        const selector = $('#tenantSelector');
        const currentValue = selector.val();
        selector.empty().append('<option value="">Selecione o Tenant</option>');

        const tenants = allTenants.filter(tenant => tenant.ativo === true);
        
        tenants.forEach(tenant => {
            selector.append(`<option value="${tenant.tenantIdentificador}">${tenant.nome}</option>`);
        });

        selector.val(currentValue);
        if (typeof currentValue === 'string' && currentValue.trim() !== '' && currentValue !== 'undefined') {
            localStorage.setItem('currentTenantId', currentValue);
            sessionStorage.setItem('currentTenantId', currentValue);
        } else {
            localStorage.removeItem('currentTenantId');
            sessionStorage.removeItem('currentTenantId');
        }

        const usuarioTenantSelect = $('#usuarioTenant');
        usuarioTenantSelect.empty().append('<option value="">Selecione um tenant (opcional)</option>');
        tenants.forEach(tenant => {
            usuarioTenantSelect.append(`<option value="${tenant.tenantIdentificador}">${tenant.nome} (${tenant.tenantIdentificador})</option>`);
        });

        $('#totalTenants').text(tenants.length);
    } catch (error) {
        console.error('Erro ao carregar tenants:', error);
    }
}

async function loadTenantsTable(pageNumber = 1, pageSize = 5) {
    $('#loadingTenants').show();
    try {
        const tenants = await apiCall('/api/tenants');
        const tbody = $('#tenantsTableBody');
        tbody.empty();

        if (tenants.length === 0) {
            tbody.append('<tr><td colspan="6" class="text-center text-muted">Nenhum tenant encontrado</td></tr>');
            $('#tenantsPagination').empty();
            return;
        }

        const startIndex = (pageNumber - 1) * pageSize;
        const endIndex = startIndex + pageSize;
        const paginatedTenants = tenants.slice(startIndex, endIndex);
        const totalPages = Math.ceil(tenants.length / pageSize);

        paginatedTenants.forEach(tenant => {
            const statusBadge = tenant.ativo 
                ? '<span class="badge-status badge-success">Ativo</span>'
                : '<span class="badge-status badge-danger">Inativo</span>';

            tbody.append(`
                <tr>
                    <td>${tenant.tenantIdentificador}</td>
                    <td>${tenant.nome}</td>
                    <td><code>${tenant.schemaName}</code></td>
                    <td>${statusBadge}</td>
                    <td>${formatDate(tenant.dataCriacao)}</td>
                    <td class="text-center">
                        <button class="action-btn ${tenant.ativo ? 'delete' : 'view'}" 
                                onclick="toggleTenantStatus('${tenant.id}', ${tenant.ativo})">
                            <i class="bi bi-${tenant.ativo ? 'x-circle' : 'check-circle'}"></i>
                        </button>
                    </td>
                </tr>
            `);
        });

        $('#tenantsPageSize').val(pageSize);
        
        const paginationHtml = generatePagination(pageNumber, pageSize, totalPages, pageNumber < totalPages, pageNumber > 1, 'loadTenantsTable');
        $('#tenantsPagination').html(paginationHtml);
        
    } catch (error) {
        showAlert('Erro ao carregar tenants: ' + error.message, 'danger');
    } finally {
        $('#loadingTenants').hide();
    }
}

async function createTenant(data) {
    try {
        await apiCall('/api/tenants', 'POST', data);
        showAlert('Tenant criado com sucesso!');
        $('#tenantModal').modal('hide');
        $('#tenantForm')[0].reset();
        loadTenants();
        loadTenantsTable();
    } catch (error) {
        showAlert('Erro ao criar tenant: ' + error.message, 'danger');
    }
}

async function toggleTenantStatus(tenantId, isActive) {
    const action = isActive ? 'desativar' : 'ativar';
    try {
        await apiCall(`/api/tenants/${tenantId}/${action}`, 'PATCH');
        showAlert(`Tenant ${action === 'desativar' ? 'desativado' : 'ativado'} com sucesso!`);
        loadTenantsTable();
    } catch (error) {
        showAlert(`Erro ao ${action} tenant: ${error.message}`, 'danger');
    }
}