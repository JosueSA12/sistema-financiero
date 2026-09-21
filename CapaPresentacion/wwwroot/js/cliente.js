// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.

(function () {
    // Configuración de longitudes por tipo de documento
    const reglas = {
        DNI: { max: 8, regex: "^\\d*$", replace: /[^0-9]/g },
        Pasaporte: { max: 9, regex: "^[A-Za-z0-9]*$", replace: /[^A-Za-z0-9]/g },
        CarnetExtranjeria: { max: 12, regex: "^[A-Za-z0-9]*$", replace: /[^A-Za-z0-9]/g }
    };

    function aplicarRegla() {
        const tipo = document.getElementById('tipoDocumento');
        const numero = document.getElementById('numeroDocumento');
        if (!tipo || !numero) return;

        const regla = reglas[tipo.value];
        if (regla) {
            numero.maxLength = regla.max;
            numero.dataset.regex = regla.regex;
            numero.dataset.replace = regla.replace.toString();
        }
        else {
            numero.maxLength = 20;
            delete numero.dataset.regex;
            delete numero.dataset.replace;
        }
    }

    function permitirSoloSegunPatron(e) {
        const numero = e.target;
        if (!numero.dataset.regex) return;
        const regex = new RegExp(numero.dataset.regex);
        // Si el nuevo valor no cumple, eliminar caracteres inválidos
        if (!regex.test(numero.value)) {
            // recuperar replace regex desde dataset (string form)
            const replaceStr = numero.dataset.replace;
            let replaceRegex = /[^0-9A-Za-z]/g;
            try {
                // replaceStr es como "/[^0-9]/g" -> construir expresion
                const parts = replaceStr.split('/');
                replaceRegex = new RegExp(parts[1], parts[2]);
            } catch (err) {
                // fallback
            }
            numero.value = numero.value.replace(replaceRegex, '');
        }
    }

    // Validación asíncrona para documento duplicado
    async function validarDuplicado() {
        const numero = document.getElementById('numeroDocumento');
        if (!numero || !numero.value) return;
        const idEl = document.getElementById('clienteId')?.value || null;
        const url = `/Cliente/ValidarDocumento?numeroDocumento=${encodeURIComponent(numero.value)}${idEl ? `&id=${idEl}` : ''}`;
        try {
            const res = await fetch(url);
            if (!res.ok) return;
            const data = await res.json();
            const feedback = document.querySelector('#numeroDocumento + .text-danger.dup') || createFeedback();
            if (!data.valido) {
                feedback.textContent = 'El número de documento ya existe en el sistema';
            } else {
                feedback.textContent = '';
            }
        } catch (err) {
            console.error('Error validando documento', err);
        }
    }

    function createFeedback() {
        const numero = document.getElementById('numeroDocumento');
        const span = document.createElement('span');
        span.className = 'text-danger dup';
        numero.parentNode.appendChild(span);
        return span;
    }

    document.addEventListener('DOMContentLoaded', function () {
        const tipo = document.getElementById('tipoDocumento');
        const numero = document.getElementById('numeroDocumento');
        if (tipo) tipo.addEventListener('change', aplicarRegla);
        if (numero) {
            numero.addEventListener('input', permitirSoloSegunPatron);
            numero.addEventListener('blur', validarDuplicado);
        }

        // Aplicar al cargar si ya hay valores
        aplicarRegla();
    });
})();
