// API Calls
async function apiCall(endpoint, method = 'GET', data = null, requiresTenant = false) {
    const headers = {
        'Content-Type': 'application/json'
    };

    if (window.authToken) {
        headers['Authorization'] = `Bearer ${window.authToken}`;
    }

    // Enviar header X-Tenant-Id somente quando for um identificador válido
    if (requiresTenant && typeof window.currentTenantId === 'string' && window.currentTenantId.trim() !== '' && window.currentTenantId !== 'undefined') {
        headers['X-Tenant-Id'] = window.currentTenantId;
    }

    const options = {
        method,
        headers
    };

    if (data && (method === 'POST' || method === 'PUT' || method === 'PATCH')) {
        options.body = JSON.stringify(data);
    }

    try {
        const response = await fetch(`${API_BASE_URL}${endpoint}`, options);

        if (!response.ok) {
            const error = await response.json().catch(() => ({ message: 'Erro na requisição' }));
            throw new Error(error.message || error.title || 'Erro na requisição');
        }

        if (response.status === 204) {
            return null;
        }

        return await response.json();
    } catch (error) {
        console.error('API Error:', error);
        throw error;
    }
}