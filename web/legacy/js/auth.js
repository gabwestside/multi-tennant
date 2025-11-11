// Authentication Functions

async function login(email, password, tenantIdentifier = null, rememberMe = false) {
    try {
        const response = await apiCall('/api/auth/login', 'POST', {
            email,
            password,
            tenantIdentifier,
            rememberMe
        });

        if (response.success) {
            window.authToken = response.token;
            window.currentUser = response.user;
            
            if (rememberMe) {
                localStorage.setItem('authToken', window.authToken);
                localStorage.setItem('currentUser', JSON.stringify(window.currentUser));
            } else {
                sessionStorage.setItem('authToken', window.authToken);
                sessionStorage.setItem('currentUser', JSON.stringify(window.currentUser));
            }

            showMainApp();
            loadUserData();

            const selector = $('#tenantSelector');

            if (tenantIdentifier) {
                window.currentTenantId = tenantIdentifier;
                if (typeof window.currentTenantId === 'string' && window.currentTenantId.trim() !== '' && window.currentTenantId !== 'undefined') {
                    localStorage.setItem('currentTenantId', window.currentTenantId);
                    sessionStorage.setItem('currentTenantId', window.currentTenantId);
                }
            }
            else {
                const saved = localStorage.getItem('currentTenantId') || sessionStorage.getItem('currentTenantId');
                if (saved && typeof saved === 'string' && saved.trim() !== '' && saved !== 'undefined') {
                    window.currentTenantId = saved;
                } else {
                    const currentValue = selector.val();
                    window.currentTenantId = (typeof currentValue === 'string' && currentValue.trim() !== '' && currentValue !== 'undefined') ? currentValue : null;
                }
            }

            // Always load all tenants to populate the selector
            await loadTenants();
            if (window.currentTenantId) {
                selector.val(window.currentTenantId);
            }

            showAlert('Login realizado com sucesso!');
        } else {
            throw new Error(response.message || 'Erro ao fazer login');
        }
    } catch (error) {
        showAlert(error.message, 'danger');
    }
}

async function register(data) {
    try {
        const response = await apiCall('/api/auth/register', 'POST', data);

        if (response.success) {
            showAlert('Cadastro realizado com sucesso! Faça login para continuar.', 'success');
            $('#showLogin').click();
        } else {
            throw new Error(response.message || 'Erro ao fazer cadastro');
        }
    } catch (error) {
        showAlert(error.message, 'danger');
    }
}

function logout() {
    window.authToken = null;
    window.currentUser = null;
    window.currentTenantId = null;
    localStorage.clear();
    sessionStorage.clear();
    showAuthContainer();
    showAlert('Logout realizado com sucesso!', 'info');
}

function showAuthContainer() {
    $('#authContainer').show();
    $('#mainContainer').hide();
}

function showMainApp() {
    $('#authContainer').hide();
    $('#mainContainer').show();
}

function loadUserData() {
    if (window.currentUser) {
        $('#userName').text(`${window.currentUser.firstName} ${window.currentUser.lastName}`);
        $('#userEmail').text(window.currentUser.email);
        const initials = (window.currentUser.firstName[0] + window.currentUser.lastName[0]).toUpperCase();
        $('#userAvatar').text(initials);
    }
}