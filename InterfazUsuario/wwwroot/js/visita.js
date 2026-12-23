// Copia de la visita en esta pestaña: el servidor de la demo la pierde cuando se corta la conexión.
const leer = clave => sessionStorage.getItem('visita.' + clave) ?? '';

export const hayDatos = () => leer('datos') !== '';
export const datos = () => new Blob([leer('datos')]);
export const sesion = () => [leer('email'), leer('pagina')];
export const guardarEmail = email => sessionStorage.setItem('visita.email', email);

export function guardarDatos(json) {
    try { sessionStorage.setItem('visita.datos', json); }
    catch { /* No entra, por ejemplo por una bandera muy pesada: queda la copia anterior. */ }
}

export function iniciar() {
    addEventListener('pagehide', () => sessionStorage.setItem('visita.pagina', location.pathname.replace(/^\/(login)?/, '')));
    const aviso = document.getElementById('components-reconnect-modal');
    // Rechazada: el servidor responde pero ya no tiene esta visita. Al recargar se recupera la copia.
    new MutationObserver(() => aviso.classList.contains('components-reconnect-rejected') && location.reload())
        .observe(aviso, { attributes: true, attributeFilter: ['class'] });
}
