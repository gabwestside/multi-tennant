// Utility Functions
function showAlert(message, type = 'success') {
    const alertDiv = $(`
        <div class="alert alert-${type} alert-dismissible fade show" role="alert">
            ${message}
            <button type="button" class="btn-close" data-bs-dismiss="alert"></button>
        </div>
    `);
    $('.content-area').prepend(alertDiv);
    setTimeout(() => alertDiv.fadeOut(() => alertDiv.remove()), 5000);
}

function formatCurrency(value) {
    return new Intl.NumberFormat('pt-BR', {
        style: 'currency',
        currency: 'BRL'
    }).format(value);
}

function formatDate(dateString) {
    return new Date(dateString).toLocaleDateString('pt-BR');
}

function formatDateTime(dateString) {
    return new Intl.DateTimeFormat('pt-BR', {
        dateStyle: 'short',
        timeStyle: 'short'
    }).format(new Date(dateString));
}

function formatCPF(cpf) {
    if (!cpf) return '';
    const cleaned = cpf.replace(/\D/g, '');
    if (cleaned.length !== 11) return cpf;
    return cleaned.replace(/(\d{3})(\d{3})(\d{3})(\d{2})/, '$1.$2.$3-$4');
}

function generatePagination(currentPage, pageSize, totalPages, hasNextPage, hasPreviousPage, loadFunction) {
    if (totalPages <= 1) return '';

    let paginationHtml = '<ul class="pagination justify-content-center">';

    // Previous button
    if (hasPreviousPage) {
        paginationHtml += `<li class="page-item"><a class="page-link" href="#" onclick="${loadFunction}(${currentPage - 1}, ${pageSize})">Anterior</a></li>`;
    } else {
        paginationHtml += '<li class="page-item disabled"><span class="page-link">Anterior</span></li>';
    }

    // Page numbers
    const startPage = Math.max(1, currentPage - 2);
    const endPage = Math.min(totalPages, currentPage + 2);

    if (startPage > 1) {
        paginationHtml += `<li class="page-item"><a class="page-link" href="#" onclick="${loadFunction}(1, ${pageSize})">1</a></li>`;
        if (startPage > 2) {
            paginationHtml += '<li class="page-item disabled"><span class="page-link">...</span></li>';
        }
    }

    for (let i = startPage; i <= endPage; i++) {
        if (i === currentPage) {
            paginationHtml += `<li class="page-item active"><span class="page-link">${i}</span></li>`;
        } else {
            paginationHtml += `<li class="page-item"><a class="page-link" href="#" onclick="${loadFunction}(${i}, ${pageSize})">${i}</a></li>`;
        }
    }

    if (endPage < totalPages) {
        if (endPage < totalPages - 1) {
            paginationHtml += '<li class="page-item disabled"><span class="page-link">...</span></li>';
        }
        paginationHtml += `<li class="page-item"><a class="page-link" href="#" onclick="${loadFunction}(${totalPages}, ${pageSize})">${totalPages}</a></li>`;
    }

    // Next button
    if (hasNextPage) {
        paginationHtml += `<li class="page-item"><a class="page-link" href="#" onclick="${loadFunction}(${currentPage + 1}, ${pageSize})">Próximo</a></li>`;
    } else {
        paginationHtml += '<li class="page-item disabled"><span class="page-link">Próximo</span></li>';
    }

    paginationHtml += '</ul>';
    return paginationHtml;
}