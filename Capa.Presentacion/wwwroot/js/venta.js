// ==========================================
// SISTEMA POS - D'MaryuMarket
// ==========================================

// Estado global de la venta
let ventaActual = {
    idVenta: null,
    productos: [],
    subtotal: 0,
    total: 0,
    totalItems: 0
};

let ultimaBoletaGenerada = null;

// ==========================================
// INICIALIZACIÓN
// ==========================================

function inicializarPOS() {
    console.log('Inicializando POS...');
    nuevaVenta();
}

// ==========================================
// GESTIÓN DE VENTA
// ==========================================

function nuevaVenta() {
    // Llamar al API para iniciar nueva venta
    fetch('/Venta/IniciarVenta', {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json'
        }
    })
        .then(response => response.json())
        .then(data => {
            if (data.success) {
                ventaActual = {
                    idVenta: data.idVenta,
                    productos: [],
                    subtotal: 0,
                    total: 0,
                    totalItems: 0
                };

                actualizarUI();
                limpiarFormulario();

                // Cerrar modal si está abierto
                const modal = bootstrap.Modal.getInstance(document.getElementById('modalConfirmacion'));
                if (modal) modal.hide();

                // Focus en búsqueda
                document.getElementById('txtBusqueda').focus();

                mostrarMensaje('success', 'Nueva venta iniciada');
            } else {
                mostrarMensaje('error', data.mensaje);
            }
        })
        .catch(error => {
            console.error('Error:', error);
            mostrarMensaje('error', 'Error al iniciar venta');
        });
}

// ==========================================
// BÚSQUEDA DE PRODUCTOS
// ==========================================

function buscarProducto() {
    const txtBusqueda = document.getElementById('txtBusqueda');
    const codigo = txtBusqueda.value.trim();

    if (!codigo) {
        mostrarMensaje('warning', 'Ingrese un código o nombre de producto');
        return;
    }

    fetch(`/Venta/BuscarProducto?codigo=${encodeURIComponent(codigo)}`)
        .then(response => response.json())
        .then(data => {
            if (data.success) {
                if (data.multiple) {
                    // Múltiples productos encontrados
                    mostrarSelectorProductos(data.productos);
                } else {
                    // Un solo producto
                    agregarProductoAVenta(data.producto);
                }
            } else {
                mostrarMensaje('error', data.mensaje);
            }

            // Limpiar búsqueda
            txtBusqueda.value = '';
            txtBusqueda.focus();
        })
        .catch(error => {
            console.error('Error:', error);
            mostrarMensaje('error', 'Error al buscar producto');
        });
}

function mostrarSelectorProductos(productos) {
    const html = productos.map(p => `
        <div class="list-group-item list-group-item-action" onclick='seleccionarProducto(${JSON.stringify(p)})' style="cursor: pointer;">
            <div class="d-flex justify-content-between align-items-center">
                <div>
                    <h6 class="mb-1">${p.nombreProducto}</h6>
                    <small class="text-muted">Código: ${p.codigoBarras}</small>
                </div>
                <div class="text-end">
                    <strong class="text-primary">S/ ${p.precioVenta.toFixed(2)}</strong><br>
                    <small class="text-muted">Stock: ${p.stockActual}</small>
                </div>
            </div>
        </div>
    `).join('');

    document.getElementById('listaProductosModal').innerHTML = `
        <div class="list-group">
            ${html}
        </div>
    `;

    const modal = new bootstrap.Modal(document.getElementById('modalProductos'));
    modal.show();
}

function seleccionarProducto(producto) {
    agregarProductoAVenta(producto);
    bootstrap.Modal.getInstance(document.getElementById('modalProductos')).hide();
}

// ==========================================
// AGREGAR/QUITAR PRODUCTOS
// ==========================================

function agregarProductoAVenta(producto, cantidad = 1) {
    if (!ventaActual.idVenta) {
        mostrarMensaje('error', 'No hay venta activa');
        return;
    }

    fetch('/Venta/AgregarProducto', {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json'
        },
        body: JSON.stringify({
            idVenta: ventaActual.idVenta,
            codigoBarras: producto.codigoBarras,
            cantidad: cantidad
        })
    })
        .then(response => response.json())
        .then(data => {
            if (data.success) {
                // Actualizar estado local
                actualizarEstadoVenta(data.resumen);
                mostrarMensaje('success', data.mensaje, 2000);
            } else {
                mostrarMensaje('error', data.mensaje);
            }
        })
        .catch(error => {
            console.error('Error:', error);
            mostrarMensaje('error', 'Error al agregar producto');
        });
}

function quitarProducto(idProducto, nombreProducto) {
    if (confirm(`¿Quitar "${nombreProducto}" de la venta?`)) {
        fetch('/Venta/QuitarProducto', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json'
            },
            body: JSON.stringify({
                idVenta: ventaActual.idVenta,
                idProducto: idProducto,
                quitarTodo: true
            })
        })
            .then(response => response.json())
            .then(data => {
                if (data.success) {
                    actualizarEstadoVenta(data.resumen);
                    mostrarMensaje('success', 'Producto eliminado');
                } else {
                    mostrarMensaje('error', data.mensaje);
                }
            })
            .catch(error => {
                console.error('Error:', error);
                mostrarMensaje('error', 'Error al quitar producto');
            });
    }
}

function cambiarCantidad(idProducto, nuevaCantidad) {
    // Implementar según necesidad
    // Podrías quitar el producto y agregarlo con la nueva cantidad
}

// ==========================================
// FINALIZAR VENTA
// ==========================================

function finalizarVenta() {
    if (!ventaActual.idVenta || ventaActual.productos.length === 0) {
        mostrarMensaje('warning', 'No hay productos en la venta');
        return;
    }

    const montoPagado = parseFloat(document.getElementById('txtMontoPagado').value) || 0;
    const tipoPago = document.querySelector('input[name="tipoPago"]:checked').value;
    const esDeclarable = document.getElementById('chkDeclarable').checked;

    // Validar monto pagado
    if (montoPagado < ventaActual.total) {
        mostrarMensaje('error', `El monto pagado (S/ ${montoPagado.toFixed(2)}) no cubre el total (S/ ${ventaActual.total.toFixed(2)})`);
        return;
    }

    // Validar DNI si es declarable
    let dniCliente = null;
    let nombreCliente = null;

    if (esDeclarable) {
        dniCliente = document.getElementById('txtDNI').value.trim();
        nombreCliente = document.getElementById('txtNombreCliente').value.trim();

        if (!dniCliente || dniCliente.length !== 8) {
            mostrarMensaje('error', 'Debe ingresar un DNI válido de 8 dígitos');
            return;
        }
    }

    // Mostrar loading
    const btnFinalizar = event.target;
    btnFinalizar.disabled = true;
    btnFinalizar.innerHTML = '<i class="fas fa-spinner fa-spin me-2"></i>Procesando...';

    fetch('/Venta/FinalizarVenta', {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json'
        },
        body: JSON.stringify({
            idVenta: ventaActual.idVenta,
            tipoPago: tipoPago,
            montoPagado: montoPagado,
            esDeclarable: esDeclarable,
            dniCliente: dniCliente,
            nombreCliente: nombreCliente
        })
    })
        .then(response => response.json())
        .then(data => {
            if (data.success) {
                // Guardar datos de la boleta
                ultimaBoletaGenerada = {
                    idBoleta: data.idBoleta,
                    numeroBoleta: data.numeroBoleta,
                    total: data.total,
                    montoPagado: data.montoPagado,
                    vuelto: data.vuelto
                };

                // Mostrar confirmación
                mostrarConfirmacionVenta(data);
            } else {
                mostrarMensaje('error', data.mensaje);
                btnFinalizar.disabled = false;
                btnFinalizar.innerHTML = '<i class="fas fa-check-circle me-2"></i><span class="fw-bold">FINALIZAR VENTA</span>';
            }
        })
        .catch(error => {
            console.error('Error:', error);
            mostrarMensaje('error', 'Error al finalizar venta');
            btnFinalizar.disabled = false;
            btnFinalizar.innerHTML = '<i class="fas fa-check-circle me-2"></i><span class="fw-bold">FINALIZAR VENTA</span>';
        });
}

function mostrarConfirmacionVenta(data) {
    document.getElementById('confNumeroBoleta').textContent = data.numeroBoleta;
    document.getElementById('confTotal').textContent = `S/ ${data.total.toFixed(2)}`;
    document.getElementById('confPagado').textContent = `S/ ${data.montoPagado.toFixed(2)}`;
    document.getElementById('confVuelto').textContent = `S/ ${data.vuelto.toFixed(2)}`;

    const modal = new bootstrap.Modal(document.getElementById('modalConfirmacion'));
    modal.show();
}

// ==========================================
// CANCELAR VENTA
// ==========================================

function cancelarVenta() {
    if (!ventaActual.idVenta) return;

    if (ventaActual.productos.length === 0 || confirm('¿Está seguro de cancelar esta venta?')) {
        fetch('/Venta/CancelarVenta', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json'
            },
            body: JSON.stringify({
                idVenta: ventaActual.idVenta
            })
        })
            .then(response => response.json())
            .then(data => {
                if (data.success) {
                    mostrarMensaje('info', 'Venta cancelada');
                    nuevaVenta();
                }
            })
            .catch(error => console.error('Error:', error));
    }
}

function limpiarCarrito() {
    if (ventaActual.productos.length > 0 && confirm('¿Limpiar todos los productos?')) {
        cancelarVenta();
    }
}

// ==========================================
// CÁLCULOS
// ==========================================

function calcularVuelto() {
    const montoPagado = parseFloat(document.getElementById('txtMontoPagado').value) || 0;
    const vuelto = montoPagado - ventaActual.total;

    const divVuelto = document.getElementById('divVuelto');
    const lblVuelto = document.getElementById('lblVuelto');

    if (vuelto >= 0) {
        lblVuelto.textContent = `S/ ${vuelto.toFixed(2)}`;
        divVuelto.style.display = 'block';
    } else {
        divVuelto.style.display = 'none';
    }
}

function pagoRapido(monto) {
    document.getElementById('txtMontoPagado').value = monto.toFixed(2);
    calcularVuelto();
}

function pagoExacto() {
    document.getElementById('txtMontoPagado').value = ventaActual.total.toFixed(2);
    calcularVuelto();
}

// ==========================================
// ACTUALIZACIÓN DE UI
// ==========================================

function actualizarEstadoVenta(resumen) {
    ventaActual.productos = resumen.productos || [];
    ventaActual.subtotal = resumen.resumen?.subtotal || 0;
    ventaActual.total = resumen.resumen?.total || 0;
    ventaActual.totalItems = resumen.resumen?.totalItems || 0;

    actualizarUI();
}

function actualizarUI() {
    // Actualizar totales
    document.getElementById('lblSubtotal').textContent = `S/ ${ventaActual.subtotal.toFixed(2)}`;
    document.getElementById('lblTotal').textContent = `S/ ${ventaActual.total.toFixed(2)}`;
    document.getElementById('lblTotalItems').textContent = ventaActual.totalItems;

    // Actualizar lista de productos
    const listaProductos = document.getElementById('listaProductos');
    const emptyState = document.getElementById('emptyState');

    if (ventaActual.productos.length === 0) {
        emptyState.style.display = 'block';
        listaProductos.innerHTML = '';
        listaProductos.appendChild(emptyState);
    } else {
        emptyState.style.display = 'none';

        const html = ventaActual.productos.map(p => `
            <div class="producto-item">
                <div class="d-flex justify-content-between align-items-start">
                    <div class="flex-grow-1">
                        <h6 class="mb-1">${p.nombreProducto}</h6>
                        <small class="text-muted">Código: ${p.codigoBarras}</small>
                    </div>
                    <button class="btn btn-sm btn-outline-danger" onclick="quitarProducto(${p.idProducto}, '${p.nombreProducto}')">
                        <i class="fas fa-times"></i>
                    </button>
                </div>
                <div class="d-flex justify-content-between align-items-center mt-2">
                    <div>
                        <span class="badge bg-primary">${p.cantidad} x S/ ${p.precioUnitario.toFixed(2)}</span>
                    </div>
                    <strong class="text-primary">S/ ${p.subTotal.toFixed(2)}</strong>
                </div>
            </div>
        `).join('');

        listaProductos.innerHTML = html;
    }

    // Recalcular vuelto
    calcularVuelto();
}

function limpiarFormulario() {
    document.getElementById('txtMontoPagado').value = '';
    document.getElementById('chkDeclarable').checked = false;
    document.getElementById('divDatosCliente').style.display = 'none';
    document.getElementById('txtDNI').value = '';
    document.getElementById('txtNombreCliente').value = '';
    document.getElementById('divVuelto').style.display = 'none';
}

// ==========================================
// IMPRESIÓN
// ==========================================

function imprimirBoleta() {
    if (ultimaBoletaGenerada) {
        window.open(`/Venta/ImprimirBoleta?idBoleta=${ultimaBoletaGenerada.idBoleta}`, '_blank');
    }
}

// ==========================================
// UTILIDADES
// ==========================================

function mostrarMensaje(tipo, mensaje, duracion = 3000) {
    // Usar SweetAlert2 o Toastr si están disponibles
    // Por ahora, usamos alert simple
    const iconos = {
        success: '✓',
        error: '✗',
        warning: '⚠',
        info: 'ℹ'
    };

    const colores = {
        success: '#10b981',
        error: '#ef4444',
        warning: '#f59e0b',
        info: '#3b82f6'
    };

    // Crear elemento de notificación
    const toast = document.createElement('div');
    toast.style.cssText = `
        position: fixed;
        top: 20px;
        right: 20px;
        background: ${colores[tipo]};
        color: white;
        padding: 1rem 1.5rem;
        border-radius: 0.5rem;
        box-shadow: 0 4px 6px rgba(0,0,0,0.1);
        z-index: 9999;
        animation: slideIn 0.3s ease;
    `;
    toast.innerHTML = `
        <strong>${iconos[tipo]}</strong>
        <span class="ms-2">${mensaje}</span>
    `;

    document.body.appendChild(toast);

    setTimeout(() => {
        toast.style.animation = 'slideOut 0.3s ease';
        setTimeout(() => toast.remove(), 300);
    }, duracion);
}

// Agregar animaciones CSS
const style = document.createElement('style');
style.textContent = `
    @keyframes slideIn {
        from { transform: translateX(100%); opacity: 0; }
        to { transform: translateX(0); opacity: 1; }
    }
    @keyframes slideOut {
        from { transform: translateX(0); opacity: 1; }
        to { transform: translateX(100%); opacity: 0; }
    }
`;
document.head.appendChild(style);