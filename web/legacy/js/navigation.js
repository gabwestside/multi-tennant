// Navigation Functions

function switchSection(sectionName) {
    // Hide all sections
    $('.content-section').hide();
    
    // Remove active class from all menu links
    $('.menu-link').removeClass('active');
    
    // Show selected section
    $(`#${sectionName}Section`).show();
    
    // Add active class to clicked menu link
    $(`.menu-link[data-section="${sectionName}"]`).addClass('active');

    // Load data based on section
    switch(sectionName) {
        case 'dashboard':
            loadDashboard();
            break;
        case 'produtos':
            loadProdutos();
            break;
        case 'clientes':
            loadClientes();
            break;
        case 'pedidos':
            loadPedidos();
            break;
        case 'tenants':
            loadTenantsTable();
            break;
        case 'usuarios':
            loadUsuarios();
            break;
    }
}

async function loadDashboard() {
    // Load all stats
    loadTenants();

    // Always try to load tenant-specific data
    loadProdutos();
    loadClientes();
    loadPedidos();
}