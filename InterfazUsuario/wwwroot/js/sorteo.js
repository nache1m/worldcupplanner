const { gsap } = window;
const PASO = 0.96;          // segundos por equipo: 48 equipos, unos 55 s con las pausas
const RAPIDO = 3;
let actual = null;

export function detener() {
    if (!actual) return;
    actual.tl.kill();
    actual.abortar.abort();
    actual = null;
}

export function iniciar(raiz, pasos, dotnet) {
    detener();
    const $ = s => raiz.querySelector(s);
    const nombre = $('[data-nombre]'), destino = $('[data-destino]'), explicacion = $('[data-explicacion]');
    const cuenta = $('[data-cuenta]'), franja = $('.sorteo-franja path');
    const pausa = $('[data-pausa]'), rapido = $('[data-rapido]');
    const casilla = (g, b) => raiz.querySelector(`[data-casilla="${g}${b}"]`);
    const quieto = matchMedia('(prefers-reduced-motion: reduce)');
    const abortar = new AbortController();
    let i = -1;

    // Todo lo que se ve en un paso depende solo de su índice, así pausar, acelerar o cambiar el tamaño no lo desarma.
    const mostrar = n => {
        i = n;
        const p = pasos[n];
        nombre.textContent = p.equipo;
        ajustarNombre();
        destino.textContent = `Bombo ${p.bombo + 1}, va al grupo ${p.grupo}.`;
        explicacion.textContent = p.explicacion;
        raiz.querySelectorAll('.descartada').forEach(c => c.classList.remove('descartada'));
        p.descartados.forEach(g => casilla(g, p.bombo).classList.add('descartada'));
        trazar();
    };

    const ajustarNombre = () => {
        nombre.style.fontSize = '';
        const libre = nombre.clientWidth, ancho = nombre.scrollWidth;
        if (ancho > libre) nombre.style.fontSize = parseFloat(getComputedStyle(nombre).fontSize) * libre / ancho + 'px';
    };

    // Del nombre a la casilla: horizontal, 45 grados, baja por la calle libre y entra a 45.
    const trazar = () => {
        const p = pasos[i], base = raiz.getBoundingClientRect();
        const c = casilla(p.grupo, p.bombo).getBoundingClientRect(), n = nombre.getBoundingClientRect();
        const calle = parseFloat(getComputedStyle(raiz).getPropertyValue('--calle'));
        const x0 = n.left - base.left, y0 = $('.campo').getBoundingClientRect().bottom - base.top - calle * 2.6;
        const x = c.left - base.left - calle / 2, y = c.top - base.top + c.height / 2;
        const giro = Math.min(calle * 3.6, Math.abs(x - x0));
        const lado = Math.sign(x - x0) || 1;
        franja.setAttribute('d', `M${x0} ${y0}H${x - lado * giro}L${x} ${y0 + giro}V${y - calle}L${x + calle} ${y}`);
    };

    const revelar = n => {
        const p = pasos[n];
        casilla(p.grupo, p.bombo).classList.add('salio');
        cuenta.textContent = n + 1;
    };

    const tl = gsap.timeline({ paused: true, onComplete: terminar });
    pasos.forEach((p, n) => {
        const c = casilla(p.grupo, p.bombo);
        // La explicación necesita tiempo de lectura; el primer equipo de cada bombo también respira.
        const extra = p.explicacion ? 0.35 : 0;
        const t = tl.duration() + (n && pasos[n - 1].bombo !== p.bombo ? 0.5 : 0);
        tl.call(mostrar, [n], t);
        if (quieto.matches) {
            tl.call(revelar, [n], t + 0.1);
        } else {
            tl.fromTo(nombre, { yPercent: 18, autoAlpha: 0 }, { yPercent: 0, autoAlpha: 1, duration: 0.26, ease: 'expo.out', immediateRender: false }, t)
              .fromTo(franja, { strokeDashoffset: 1 }, { strokeDashoffset: 0, duration: 0.5, ease: 'power2.inOut', immediateRender: false }, t + 0.06)
              .call(revelar, [n], t + 0.54)
              // Llega en blanco y recién ahí toma el color de su confederación.
              .fromTo(c, { '--blanco': 1 }, { '--blanco': 0, duration: 0.3, ease: 'power2.out', immediateRender: false }, t + 0.66 + extra)
              .to(franja, { strokeDashoffset: -1, duration: 0.28, ease: 'power2.in' }, t + 0.66 + extra);
        }
        tl.call(() => {}, null, t + PASO + extra);
    });

    function terminar() {
        detener();
        dotnet.invokeMethodAsync('AlTerminar');
    }

    const oir = (el, ev, f) => el.addEventListener(ev, f, { signal: abortar.signal });
    oir($('[data-saltar]'), 'click', terminar);
    oir(pausa, 'click', () => {
        tl.paused(!tl.paused());
        pausa.textContent = tl.paused() ? 'Seguir' : 'Pausar';
    });
    oir(rapido, 'click', () => {
        const ya = rapido.getAttribute('aria-pressed') === 'true';
        rapido.setAttribute('aria-pressed', String(!ya));
        tl.timeScale(ya ? 1 : RAPIDO);
    });
    oir(window, 'resize', () => { if (i >= 0) { ajustarNombre(); trazar(); } });

    actual = { tl, abortar };
    pausa.focus({ preventScroll: true }); // El botón que abrió el sorteo ya no existe: el teclado sigue acá.
    // Archivo define los anchos: medir antes de que cargue descuadra el nombre.
    document.fonts.ready.then(() => { if (actual?.tl === tl) tl.play(); });
}
