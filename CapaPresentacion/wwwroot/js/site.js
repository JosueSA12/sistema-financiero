// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

(() => {
    document.querySelectorAll('form[data-loading]').forEach(form => {
        form.addEventListener('submit', () => {
            const boton = form.querySelector('button[type="submit"]');
            if (!boton || boton.disabled) return;

            boton.disabled = true;
            boton.setAttribute('aria-busy', 'true');
            boton.innerHTML = `<span class="spinner-border spinner-border-sm me-2" role="status" aria-hidden="true"></span>${form.dataset.loadingText || 'Procesando...'}`;
        });
    });

    document.querySelectorAll('table[data-paginable]').forEach((table, tableIndex) => {
        const rows = Array.from(table.querySelectorAll('tbody tr'));
        const pageSize = Number(table.dataset.pageSize) || 10;
        const wrapper = table.closest('.table-responsive');
        if (!wrapper || rows.length <= pageSize) return;

        const navigation = document.createElement('nav');
        navigation.className = 'tabla-paginacion';
        navigation.setAttribute('aria-label', `Paginación de tabla ${tableIndex + 1}`);
        navigation.innerHTML = '<span class="tabla-paginacion__summary"></span><div class="pagination pagination-sm mb-0"></div>';
        wrapper.insertAdjacentElement('afterend', navigation);

        const summary = navigation.querySelector('.tabla-paginacion__summary');
        const buttons = navigation.querySelector('.pagination');
        let currentPage = 1;

        const render = () => {
            const totalPages = Math.ceil(rows.length / pageSize);
            const start = (currentPage - 1) * pageSize;
            const end = Math.min(start + pageSize, rows.length);
            rows.forEach((row, index) => row.style.display = index >= start && index < end ? '' : 'none');
            summary.textContent = `Mostrando ${start + 1}–${end} de ${rows.length}`;
            buttons.innerHTML = '';
            for (let page = 1; page <= totalPages; page++) {
                const button = document.createElement('button');
                button.type = 'button';
                button.className = `page-link ${page === currentPage ? 'active' : ''}`;
                button.textContent = page;
                button.setAttribute('aria-label', `Ir a la página ${page}`);
                button.addEventListener('click', () => {
                    currentPage = page;
                    render();
                });
                buttons.appendChild(button);
            }
        };

        render();
    });
})();
