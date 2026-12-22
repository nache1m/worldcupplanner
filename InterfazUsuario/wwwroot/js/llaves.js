const { gsap } = window;
const CAMPEON = 5;
let actual = null;

export function detener() {
    if (!actual) return;
    actual.cortar();
    actual.observador.disconnect();
    actual = null;
}

export function iniciar(raiz, ronda, ultima) {
    detener();
    const svg = raiz.querySelector('.llaves-franjas');
    const rondas = [...raiz.querySelectorAll('.ronda')];
    const cruces = rondas.map(r => [...r.querySelectorAll('.cruce')]);
    const equipos = c => c.querySelectorAll('.equipo');
    const ancho = matchMedia('(min-width: 1280px)');
    const quieto = matchMedia('(prefers-reduced-motion: reduce)');
    let n = ronda, tl = null;

    const ver = (r, n, ultima) => r > n ? 0 : r < n || n === ultima ? 2 : 1;

    // En pantallas angostas se ven dos rondas: la que se jugó y la que viene.
    const ventana = n => Math.min(Math.max(n - 1, 0), 3);
    const abrir = v => rondas.forEach((r, i) => {
        if (i === v || i === v + 1) r.dataset.ventana = i === v ? 'a' : 'b';
        else r.dataset.ventana = '';
    });

    const nuevo = (clase, d) => {
        const p = document.createElementNS('http://www.w3.org/2000/svg', 'path');
        p.setAttribute('class', clase);
        p.setAttribute('pathLength', 1);
        p.setAttribute('d', d);
        svg.append(p);
        return p;
    };

    const caja = el => {
        const b = raiz.getBoundingClientRect(), c = el.getBoundingClientRect();
        return { x: c.left - b.left, x2: c.right - b.left, y: (c.top + c.bottom) / 2 - b.top };
    };

    // Del ganador (o del medio del partido, si no se jugó) a su lugar en la ronda siguiente, con quiebres a 45 grados.
    const enlace = (r, i) => {
        const de = cruces[r][i], gano = de.dataset.ver === '2' && de.querySelector('.gana');
        const a = caja(gano || de.querySelector('button')), b = caja(equipos(cruces[r + 1][i >> 1])[i % 2]);
        const s = b.x > a.x ? 1 : -1;
        const x0 = s > 0 ? a.x2 : a.x, x1 = s > 0 ? b.x : b.x2, medio = (x0 + x1) / 2;
        const alto = b.y - a.y, k = Math.min(6, Math.abs(alto) / 2), v = Math.sign(alto);
        return { medio, y: b.y, d: `M${x0} ${a.y}H${medio - s * k}L${medio} ${a.y + v * k}V${b.y - v * k}L${medio + s * k} ${b.y}H${x1}` };
    };

    const enlaces = () => {
        const v = ventana(n), lista = [];
        for (let r = 0; r < 4; r++)
            if (ancho.matches || r === v) for (let i = 0; i < 16 >> r; i++) lista.push([r, i]);
        return lista;
    };

    // El camino del campeón queda en blanco. En escritorio sube hasta su nombre, como la franja del sorteo pero al revés.
    const camino = () => {
        const final = [...equipos(cruces[4][0])].findIndex(e => e.classList.contains('gana'));
        if (final < 0) return [];
        const tramos = [];
        for (let r = 3, i = final; r >= 0; r--) {
            tramos.unshift(enlace(r, i));
            i = i * 2 + [...equipos(cruces[r][i])].findIndex(e => e.classList.contains('gana'));
        }
        if (!ancho.matches) return [tramos[3].d];
        const { medio, y } = tramos[3], campo = raiz.closest('main').querySelector('.campo').getBoundingClientRect();
        const alto = campo.bottom - raiz.getBoundingClientRect().top - 20;
        return [...tramos.map(t => t.d), `M${medio} ${y}V${alto + 28}L${medio - 28} ${alto}H0`];
    };

    const trazar = () => {
        svg.replaceChildren();
        for (const [r, i] of enlaces()) nuevo(r < n && cruces[r][i].querySelector('.gana') ? 'nexo paso' : 'nexo', enlace(r, i).d);
        if (n === CAMPEON) camino().forEach(d => nuevo('franja', d));
    };

    // Un cuadro completo, sin movimiento: todo depende solo de la ronda.
    const pintar = (ronda, ultima) => {
        n = ronda;
        abrir(ventana(n));
        cruces.forEach((lista, r) => lista.forEach(c => {
            c.dataset.ver = ver(r, n, ultima);
            equipos(c).forEach(e => e.classList.remove('llego', 'llega'));
        }));
        trazar();
    };

    const cortar = () => {
        const viva = tl;
        tl = null;
        if (viva) { viva.tl.kill(); gsap.set(raiz, { clearProps: 'all' }); viva.fin(); }
    };

    const ir = (hasta, ultima) => {
        cortar();
        if (hasta <= n || quieto.matches) { pintar(hasta, ultima); return; }
        const antes = ventana(n);
        if (hasta > n + 1) pintar(hasta - 1, ultima);
        return new Promise(resolve => {
            const r = hasta - 1;
            const t = gsap.timeline({ onComplete: () => { tl = null; pintar(hasta, ultima); resolve(); } });
            tl = { tl: t, fin: () => { pintar(hasta, ultima); resolve(); } };

            if (!ancho.matches && ventana(hasta) !== antes) {
                abrir(ventana(hasta));
                n = hasta - 1;
                svg.replaceChildren();
                t.fromTo(raiz, { x: 28, autoAlpha: 0 }, { x: 0, autoAlpha: 1, duration: 0.3, ease: 'expo.out' });
            }

            // Primero los resultados: quien pierde se vacía. Después la franja lleva a cada ganador.
            const faltan = cruces[r].some(c => c.dataset.ver !== '2');
            t.call(() => { cruces[r].forEach(c => { c.dataset.ver = 2; }); trazar(); });
            const salida = t.duration() + (faltan ? 0.85 : 0.1);

            if (hasta === CAMPEON) {
                t.call(() => {
                    const tramos = camino().map(d => nuevo('franja', d));
                    gsap.set(tramos, { strokeDashoffset: 1 });
                    const sube = gsap.timeline();
                    tramos.forEach((p, i) => sube.to(p, {
                        strokeDashoffset: 0, duration: i === 4 ? 0.55 : 0.2, ease: i === 4 ? 'power3.out' : 'none'
                    }));
                    if (tl) t.add(sube, t.time());
                }, null, salida);
                t.call(() => {}, null, salida + (ancho.matches ? 1.35 : 0.2));
                return;
            }

            const lista = cruces[r];
            lista.forEach((c, i) => {
                // Los dos lados avanzan a la par, de arriba hacia abajo.
                const inicio = salida + (ancho.matches ? i % (lista.length / 2) : i) * 0.045;
                const llegada = equipos(cruces[r + 1][i >> 1])[i % 2];
                let franja;
                t.call(() => {
                    franja = nuevo('franja', enlace(r, i).d);
                    gsap.fromTo(franja, { strokeDashoffset: 1 }, { strokeDashoffset: 0, duration: 0.36, ease: 'power3.inOut' });
                }, null, inicio);
                t.call(() => llegada.classList.add('llego', 'llega'), null, inicio + 0.34);
                t.call(() => {
                    llegada.classList.remove('llega');
                    gsap.to(franja, { strokeDashoffset: -1, duration: 0.26, ease: 'power3.in' });
                }, null, inicio + 0.5);
                t.call(() => {}, null, inicio + 0.8);
            });
        });
    };

    const observador = new ResizeObserver(() => { if (!tl) trazar(); });
    pintar(ronda, ultima);
    observador.observe(raiz);
    ancho.addEventListener('change', () => { if (actual?.raiz === raiz) { cortar(); trazar(); } });
    document.fonts.ready.then(() => { if (actual?.raiz === raiz && !tl) trazar(); });
    actual = { raiz, ir, cortar, observador };
}

export const ir = (ronda, ultima) => actual?.ir(ronda, ultima);
