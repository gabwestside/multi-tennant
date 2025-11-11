// Main Application Initialization and Event Handlers

$(document).ready(function() {
    // Check if user is already logged in
    const savedToken = localStorage.getItem('authToken') || sessionStorage.getItem('authToken');
    const savedUser = localStorage.getItem('currentUser') || sessionStorage.getItem('currentUser');
    const savedTenantId = localStorage.getItem('currentTenantId') || sessionStorage.getItem('currentTenantId');
    
    if (savedToken && savedUser) {
        window.authToken = savedToken;
        window.currentUser = JSON.parse(savedUser);
        window.currentTenantId = savedTenantId;
        showMainApp();
        loadUserData();
        
        loadTenants().then(() => {
            if (window.currentTenantId) {
                $('#tenantSelector').val(window.currentTenantId);
            }
            loadDashboard();
        });
    }

    // Login Form
    $('#loginForm').on('submit', function(e) {
        e.preventDefault();
        const email = $('#loginEmail').val();
        const password = $('#loginPassword').val();
        const tenantIdentifier = $('#loginTenant').val() || null;
        const rememberMe = $('#rememberMe').is(':checked');
        
        login(email, password, tenantIdentifier, rememberMe);
    });

    // Register Form
    $('#registerForm').on('submit', function(e) {
        e.preventDefault();
        const password = $('#registerPassword').val();
        const confirmPassword = $('#registerConfirmPassword').val();

        if (password !== confirmPassword) {
            showAlert('As senhas não coincidem', 'danger');
            return;
        }

        const data = {
            email: $('#registerEmail').val(),
            password: password,
            confirmPassword: confirmPassword,
            firstName: $('#registerFirstName').val(),
            lastName: $('#registerLastName').val(),
            tenantIdentifier: $('#registerTenant').val() || null
        };

        register(data);
    });

    // Toggle between login and register
    $('#showRegister').on('click', function(e) {
        e.preventDefault();
        $('#loginForm').hide();
        $('#registerForm').show();
    });

    $('#showLogin').on('click', function(e) {
        e.preventDefault();
        $('#registerForm').hide();
        $('#loginForm').show();
    });

    // Logout
    $('#logoutBtn').on('click', function(e) {
        e.preventDefault();
        logout();
    });

    // Menu Navigation
    $('.menu-link').on('click', function(e) {
        e.preventDefault();
        const section = $(this).data('section');
        if (section) {
            switchSection(section);
        }
    });

    // Tenant Selector
    $('#tenantSelector').on('change', function() {
        const selected = $(this).val();
        if (typeof selected === 'string' && selected.trim() !== '' && selected !== 'undefined') {
            window.currentTenantId = selected;
            localStorage.setItem('currentTenantId', window.currentTenantId);
            sessionStorage.setItem('currentTenantId', window.currentTenantId);
        } else {
            window.currentTenantId = null;
            localStorage.removeItem('currentTenantId');
            sessionStorage.removeItem('currentTenantId');
        }

        if (window.currentTenantId) {
            const activeSection = $('.menu-link.active').data('section');
            if (activeSection) {
                switchSection(activeSection);
            }
        }
    });

    // Modal Events
    $('#produtoModal').on('show.bs.modal', function() {
        if (!window.currentTenantId) {
            showAlert('Selecione um tenant primeiro', 'warning');
            return false;
        }
    });

    $('#clienteModal').on('show.bs.modal', function() {
        if (!window.currentTenantId) {
            showAlert('Selecione um tenant primeiro', 'warning');
            return false;
        }
    });

    $('#pedidoModal').on('show.bs.modal', function() {
        if (!window.currentTenantId) {
            showAlert('Selecione um tenant primeiro', 'warning');
            return false;
        }
        loadProdutosForPedido();
    });

    // Save Buttons
    $('#saveProdutoBtn').on('click', saveProduto);
    $('#saveClienteBtn').on('click', saveCliente);
    $('#savePedidoBtn').on('click', savePedido);
    $('#saveTenantBtn').on('click', function() {
        const data = {
            identificador: $('#tenantIdentificador').val(),
            nome: $('#tenantNome').val()
        };
        createTenant(data);
    });
    $('#saveUsuarioBtn').on('click', saveUsuario);

    // Page Size Change Handlers
    $('#produtosPageSize').on('change', function() {
        loadProdutos(1, parseInt($(this).val()));
    });

    $('#clientesPageSize').on('change', function() {
        loadClientes(1, parseInt($(this).val()));
    });

    $('#pedidosPageSize').on('change', function() {
        loadPedidos(1, parseInt($(this).val()));
    });

    $('#tenantsPageSize').on('change', function() {
        loadTenantsTable(1, parseInt($(this).val()));
    });

    $('#usuariosPageSize').on('change', function() {
        loadUsuarios(1, parseInt($(this).val()));
    });

    // Add Item to Pedido
    $('#addItemBtn').on('click', function() {
        const newItem = `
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
                    <button type="button" class="btn btn-danger remove-item-btn">
                        <i class="bi bi-trash"></i>
                    </button>
                </div>
            </div>
        `;
        $('#pedidoItens').append(newItem);
        loadProdutosForPedido();
        
        if ($('.pedido-item').length > 1) {
            $('.remove-item-btn').show();
        }
    });

    // Remove Item from Pedido
    $(document).on('click', '.remove-item-btn', function() {
        $(this).closest('.pedido-item').remove();
        
        if ($('.pedido-item').length === 1) {
            $('.remove-item-btn').hide();
        }
    });

    // Search Functionality
    $('#searchProduto').on('keyup', function() {
        const searchTerm = $(this).val().toLowerCase();
        $('#produtosTableBody tr').each(function() {
            const text = $(this).text().toLowerCase();
            $(this).toggle(text.indexOf(searchTerm) > -1);
        });
    });

    $('#searchCliente').on('keyup', function() {
        const searchTerm = $(this).val().toLowerCase();
        $('#clientesTableBody tr').each(function() {
            const text = $(this).text().toLowerCase();
            $(this).toggle(text.indexOf(searchTerm) > -1);
        });
    });

    $('#searchPedido').on('keyup', function() {
        const searchTerm = $(this).val().toLowerCase();
        $('#pedidosTableBody tr').each(function() {
            const text = $(this).text().toLowerCase();
            $(this).toggle(text.indexOf(searchTerm) > -1);
        });
    });

    $('#searchUsuario').on('keyup', function() {
        const searchTerm = $(this).val().toLowerCase();
        $('#usuariosTableBody tr').each(function() {
            const text = $(this).text().toLowerCase();
            $(this).toggle(text.indexOf(searchTerm) > -1);
        });
    });

    $('#searchTenant').on('keyup', function() {
        const searchTerm = $(this).val().toLowerCase();
        $('#tenantsTableBody tr').each(function() {
            const text = $(this).text().toLowerCase();
            $(this).toggle(text.indexOf(searchTerm) > -1);
        });
    });

    // CPF Mask
    $('#clienteCpf').on('input', function() {
        let value = $(this).val().replace(/\D/g, '');
        if (value.length <= 11) {
            value = value.replace(/(\d{3})(\d)/, '$1.$2');
            value = value.replace(/(\d{3})(\d)/, '$1.$2');
            value = value.replace(/(\d{3})(\d{1,2})$/, '$1-$2');
            $(this).val(value);
        }
    });

    // Phone Mask
    $('#clienteTelefone').on('input', function() {
        let value = $(this).val().replace(/\D/g, '');
        if (value.length <= 11) {
            value = value.replace(/(\d{2})(\d)/, '($1) $2');
            value = value.replace(/(\d{5})(\d)/, '$1-$2');
            $(this).val(value);
        }
    });
});

// Make toggleTenantStatus globally accessible
window.toggleTenantStatus = toggleTenantStatus;