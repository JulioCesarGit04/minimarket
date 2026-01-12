(function () {
    'use strict';

    const sidebar = document.querySelector('.sidebar');
    const sidebarToggle = document.getElementById('sidebarToggle');
    const body = document.body;

    // Crear u obtener overlay
    const sidebarOverlay = document.querySelector('.sidebar-overlay') || (function () {
        const overlay = document.createElement('div');
        overlay.className = 'sidebar-overlay';
        body.appendChild(overlay);
        return overlay;
    })();

    // --- FUNCIONES CORE ---
    function toggleSidebar() {
        const isCollapsed = sidebar.classList.toggle('collapsed');
        localStorage.setItem('sidebarCollapsed', isCollapsed);
    }

    function restoreSidebarState() {
        const wasCollapsed = localStorage.getItem('sidebarCollapsed') === 'true';
        if (wasCollapsed && window.innerWidth > 992) {
            sidebar.classList.add('collapsed');
        }
    }

    // --- SUBMENÚS ---
    const submenuToggles = document.querySelectorAll('[data-toggle="submenu"]');
    submenuToggles.forEach(toggle => {
        toggle.addEventListener('click', function (e) {
            e.preventDefault();
            const submenu = this.nextElementSibling;
            const menuId = this.textContent.trim();

            this.classList.toggle('open');
            submenu.classList.toggle('show');

            // Persistencia de submenús
            let openMenus = JSON.parse(localStorage.getItem('openSubmenus') || '[]');
            if (this.classList.contains('open')) {
                if (!openMenus.includes(menuId)) openMenus.push(menuId);
            } else {
                openMenus = openMenus.filter(id => id !== menuId);
            }
            localStorage.setItem('openSubmenus', JSON.stringify(openMenus));
        });
    });

    function restoreOpenSubmenus() {
        const openMenus = JSON.parse(localStorage.getItem('openSubmenus') || '[]');
        submenuToggles.forEach(toggle => {
            const menuId = toggle.textContent.trim();
            if (openMenus.includes(menuId)) {
                toggle.classList.add('open');
                if (toggle.nextElementSibling) toggle.nextElementSibling.classList.add('show');
            }
        });
    }

    // --- MÓVIL ---
    function showMobileSidebar() {
        sidebar.classList.add('show');
        sidebarOverlay.classList.add('show');
        body.classList.add('no-scroll');
    }

    function closeMobileSidebar() {
        sidebar.classList.remove('show');
        sidebarOverlay.classList.remove('show');
        body.classList.remove('no-scroll');
    }

    // --- ALERTAS (FETCH) ---
    function cargarAlerta(url, elementId) {
        const badge = document.getElementById(elementId);
        if (!badge) return;

        fetch(url)
            .then(res => res.json())
            .then(data => {
                const cantidad = data.cantidad || 0;
                badge.textContent = cantidad;
                badge.style.display = cantidad > 0 ? 'inline-block' : 'none';
            })
            .catch(() => badge.style.display = 'none');
    }

    function actualizarTodasLasAlertas() {
        cargarAlerta('/Almacen/ObtenerCantidadStockBajo', 'alertaStockBajo');
        cargarAlerta('/Lote/ObtenerCantidadAlertas', 'alertaVencimientos');
        cargarAlerta('/SUNAT/ObtenerCantidadPendientes', 'alertaSUNAT');
    }

    // --- EVENTOS ---
    if (sidebarToggle) sidebarToggle.addEventListener('click', (e) => {
        e.preventDefault();
        window.innerWidth <= 992 ? showMobileSidebar() : toggleSidebar();
    });

    sidebarOverlay.addEventListener('click', closeMobileSidebar);

    window.addEventListener('resize', () => {
        if (window.innerWidth > 992) closeMobileSidebar();
    });

    // Atajos de teclado
    document.addEventListener('keydown', (e) => {
        if (e.ctrlKey && e.key === 'b') { e.preventDefault(); toggleSidebar(); }
        if (e.key === 'Escape') closeMobileSidebar();
    });

    // --- INICIALIZACIÓN ---
    function init() {
        restoreSidebarState();
        restoreOpenSubmenus();
        actualizarTodasLasAlertas();
        setInterval(actualizarTodasLasAlertas, 300000); // 5 min
    }

    document.readyState === 'loading'
        ? document.addEventListener('DOMContentLoaded', init)
        : init();

})();