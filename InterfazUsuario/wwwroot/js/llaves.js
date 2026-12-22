const { gsap } = window;
const CAMPEON = 5;
const SVG = 'http://www.w3.org/2000/svg';
let actual = null;

export function detener() {
    if (!actual) return;
    actual.cortar();
    actual.observador.disconnect();
    document.removeEventListener('visibilitychange', actual.alOcultar);
    actual = null;
}

// Con crear, la promesa termina cuando las llaves quedan armadas.
export function iniciar(raiz, ronda, ultima, crear) {
    detener();
    const svg = raiz.querySelector('.llaves-franjas');
    const rondas = [...raiz.querySelectorAll('.ronda')];
    const cruces = rondas.map(r => [...r.querySelectorAll('.cruce')]);
    const equipos = c => c.querySelectorAll('.equipo');
    const ancho = matchMedia('(min-width: 1280px)');
    const quieto = matchMedia('(prefers-reduced-motion: reduce)');
    let n = ronda, tl = null, extras = [];

    const ver = (r, n, ultima) => r > n ? 0 : r < n || n === ultima ? 2 : 1;

    // En pantallas angostas se ven dos rondas: la que se jugó y la que viene.
    const ventana = n => Math.min(Math.max(n - 1, 0), 3);
    const abrir = v => rondas.forEach((r, i) => {
        if (i === v || i === v + 1) r.dataset.ventana = i === v ? 'a' : 'b';
        else r.dataset.ventana = '';
    });

    const nuevo = (clase, d) => {
        const p = document.createElementNS(SVG, 'path');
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

    const extra = (clase, html = '', tag = 'div') => {
        const el = document.createElement(tag);
        el.className = clase;
        el.innerHTML = html;
        raiz.append(el);
        extras.push(el);
        return el;
    };

    // La copa que queda junto al nombre la pone la página; mientras la otra vuela hacia ella, espera oculta.
    const copaFija = () => raiz.closest('main')?.querySelector('.campo .copa');

    const limpiar = () => {
        copaFija()?.style.removeProperty('visibility');
        extras.forEach(e => e.remove());
        extras = [];
        raiz.classList.remove('creando');
        raiz.style.removeProperty('--media');
        gsap.set([raiz, ...raiz.querySelectorAll('.equipo')], { clearProps: 'all' });
    };

    const cortar = () => {
        const viva = tl;
        tl = null;
        if (viva) { viva.tl.kill(); viva.fin(); }
    };

    // Toda animación termina igual, sola o interrumpida: el cuadro completo de su ronda.
    const animar = (hasta, ultima, armar) => new Promise(resolve => {
        const fin = () => { tl = null; limpiar(); pintar(hasta, ultima); resolve(); };
        const t = gsap.timeline({ onComplete: fin });
        tl = { tl: t, fin };
        armar(t, resolve);
    });

    // Lo creado dentro de una llamada sigue siendo parte de la línea de tiempo, para poder cortarlo.
    const sumar = (t, hija) => { if (tl?.tl === t) t.add(hija, t.time()); };

    const botonSaltar = () => {
        const b = extra('boton llaves-saltar', 'Saltar', 'button');
        b.type = 'button';
        b.onclick = cortar;
        b.focus({ preventScroll: true });
        return b;
    };

    const pelota = (padre, radio) => {
        const g = document.createElementNS(SVG, 'g');
        const p = [0, 1, 2, 3, 4].map(k => [Math.sin(k * 1.2566) * radio * .42, -Math.cos(k * 1.2566) * radio * .42]);
        g.innerHTML = `<circle r="${radio}" fill="#fff" stroke="#10264a" stroke-width="2"/><polygon points="${p.join(' ')}" fill="#10264a"/>`
            + p.map(([x, y]) => `<path d="M${x} ${y}L${x * 2.2} ${y * 2.2}" style="stroke:#10264a;stroke-width:2"/>`).join('');
        padre.append(g);
        return g;
    };

    // El tablero se vuelve cancha y cada pase presenta un partido.
    const crearLlaves = ultima => animar(0, ultima, t => {
        n = 0;
        abrir(0);
        raiz.classList.add('creando');
        scrollTo(0, 0);
        const angosto = !ancho.matches;
        // En pantallas angostas los 16 partidos entran a la vista en dos columnas; al final cada uno va a su lugar.
        if (angosto) raiz.style.setProperty('--media', `${gsap.utils.clamp(24, 38, (innerHeight - raiz.getBoundingClientRect().top - 100) / 16)}px`);

        const plata = raiz.parentElement.getBoundingClientRect(), r = raiz.getBoundingClientRect();
        const dx = r.left - plata.left, dy = r.top - plata.top, W = plata.width, H = plata.height;
        const cancha = extra('cancha');
        const m = Math.min(18, dx / 2), y0 = dy + 6, y1 = H - 12, my = (y0 + y1) / 2, a = (y1 - y0) * .32, w = W * .14, c = Math.min((y1 - y0) * .18, W * .16);
        const rayas = extra('dibujo', `<svg>${[`M${m} ${y0}H${W - m}V${y1}H${m}Z`, `M${W / 2} ${y0}V${y1}`, `M${m} ${my - a}h${w}v${2 * a}h${-w}`,
            `M${W - m} ${my - a}h${-w}v${2 * a}h${w}`, `M${W / 2} ${my - c}a${c} ${c} 0 1 1 -.01 0`].map(d => `<path pathLength="1" d="${d}"/>`).join('')}</svg>`);
        const juego = extra('dibujo juego', '<svg></svg>');
        [cancha, rayas, juego].forEach(e => gsap.set(e, { left: -dx, top: -dy, width: W, height: H }));
        botonSaltar();

        const lineas = rayas.querySelectorAll('path'), radio = angosto ? 11 : 14, g = pelota(juego.firstChild, radio);
        const poner = (x, y, giro) => g.setAttribute('transform', `translate(${x} ${y}) rotate(${giro})`);
        let de = { x: W / 2, y: my }, at = 1.35;
        poner(de.x, de.y, 0);
        t.fromTo(cancha, { scaleY: 0 }, { scaleY: 1, duration: .55, ease: 'power3.inOut' }, 0)
            .fromTo(lineas, { strokeDashoffset: 1 }, { strokeDashoffset: 0, duration: .8, ease: 'power2.inOut', stagger: .07 }, .35)
            .fromTo(g, { autoAlpha: 0 }, { autoAlpha: 1, duration: .15 }, 1.05);

        for (let k = 0; k < 16; k++) {
            // Izquierda, derecha, derecha, izquierda: la pelota cruza la cancha y baja de a un partido.
            const fila = k >> 1, izq = (k % 2 === 0) === (fila % 2 === 0), cruce = cruces[0][izq ? fila : fila + 8];
            const b = caja(cruce.querySelector('button')), lados = equipos(cruce);
            const desde = de, hasta = { x: dx + (izq ? b.x2 + radio + 3 : b.x - radio - 3), y: dy + b.y };
            const largo = Math.hypot(hasta.x - desde.x, hasta.y - desde.y), dura = .15 + Math.min(1, largo / W) * .16;
            const giro = largo / radio * 57.3 * (hasta.x > desde.x ? 1 : -1), o = { p: 0 };
            t.to(o, { p: 1, duration: dura, ease: 'power1.out',
                onUpdate: () => poner(desde.x + (hasta.x - desde.x) * o.p, desde.y + (hasta.y - desde.y) * o.p, giro * o.p) }, at)
                .call(() => lados.forEach(e => e.classList.add('llego')), null, at + dura)
                .fromTo(lados, { x: izq ? -14 : 14 }, { x: 0, duration: .3, ease: 'back.out(2.5)', stagger: .03, immediateRender: false }, at + dura);
            at += dura + .05;
            de = hasta;
        }

        t.to(g, { autoAlpha: 0, duration: .2 }, at + .1)
            .to(lineas, { strokeDashoffset: -1, duration: .5, ease: 'power2.in' }, at + .15)
            .to(cancha, { scaleY: 0, duration: .5, ease: 'power3.inOut' }, at + .45)
            .call(() => {
                const fichas = cruces[0].flatMap(x => [...equipos(x)]);
                const antes = fichas.map(e => e.getBoundingClientRect());
                raiz.classList.remove('creando');
                raiz.style.removeProperty('--media');
                pintar(0, ultima);
                const cierre = gsap.timeline();
                fichas.forEach((e, i) => {
                    const d = e.getBoundingClientRect();
                    if (angosto) cierre.from(e, { x: antes[i].left - d.left, y: antes[i].top - d.top, duration: .5, ease: 'power3.inOut' }, 0);
                });
                cierre.fromTo(svg.children, { strokeDasharray: '1 2', strokeDashoffset: 1 },
                    { strokeDashoffset: 0, duration: .45, stagger: .012, ease: 'power2.out' }, angosto ? .4 : 0);
                sumar(t, cierre);
            }, null, at + .95)
            .call(() => {}, null, at + 2.1);
    });

    // Los 32 equipos entran por los costados y arman la copa. El campeón llega último, al centro del borde.
    const armarCopa = (t, telon, campeon, W, H, at) => {
        const alto = Math.min(H * .5, W * .8), k = alto / 228, arriba = H * .12;
        const copa = extra('copa-final', '<svg viewBox="-104 -8 208 228"></svg><img src="copa.svg" alt="">');
        copa.setAttribute('aria-hidden', 'true');
        Object.assign(copa.style, { height: `${alto}px`, width: `${208 * k}px`, left: `${(W - 208 * k) / 2}px`, top: `${innerHeight - H + arriba}px` });
        const dibujo = copa.firstChild, entera = copa.lastChild;

        const nombre = document.createElement('div');
        nombre.className = 'duelo-nombre';
        nombre.textContent = campeon.nombre;
        Object.assign(nombre.style, { color: campeon.letra, top: `${arriba + alto + H * .04}px`, fontSize: `${Math.min(H * .2, W * .86 / (campeon.nombre.length * .56))}px` });
        telon.append(nombre);

        const lugares = [5, 5, 5, 4, 2, 1, 1, 3].flatMap((n, fila) => Array.from({ length: n }, (_, i) => [(i - (n - 1) / 2) * 25, fila * 27 + 13, 23, 25]));
        for (const s of [-1, 1]) lugares.push([s * 78, 12, 27, 13], [s * 91.5, 33, 13, 24], [s * 75, 58, 27, 13]);
        const todos = cruces[0].flatMap(c => [...equipos(c)]);
        const suyo = todos.findIndex(e => e.querySelector('span').textContent === campeon.nombre);
        const quien = todos.map((_, i) => i).filter(i => i !== suyo);
        quien.splice(2, 0, suyo);
        const piezas = lugares.map(([x, y, w, h], i) => {
            const p = document.createElementNS(SVG, 'rect');
            for (const [a, v] of Object.entries({ x: x - w / 2, y: y - h / 2, width: w, height: h })) p.setAttribute(a, v);
            p.style.fill = getComputedStyle(todos[quien[i]]).getPropertyValue('--c');
            dibujo.append(p);
            return p;
        });

        gsap.set([entera, nombre, ...piezas], { autoAlpha: 0 });
        t.to(campeon.texto, { autoAlpha: 0, duration: .2 }, at)
            .fromTo(nombre, { autoAlpha: 0, y: -H * .1 }, { autoAlpha: 1, y: 0, duration: .45, ease: 'power3.out', immediateRender: false }, at + .12);

        // De la base al borde, y de adentro hacia afuera.
        const orden = lugares.map((_, i) => i).filter(i => i !== 2)
            .sort((a, b) => lugares[b][1] - lugares[a][1] || Math.abs(lugares[a][0]) - Math.abs(lugares[b][0])).concat(2);
        orden.forEach((i, n) => {
            const [x, y] = lugares[i], de = quien[i], ultima = i === 2, dura = ultima ? .4 : .5, sale = at + (ultima ? 1.65 : .25 + n * .038);
            t.set(piezas[i], { autoAlpha: 1 }, sale)
                .fromTo(piezas[i], { x: (de < 16 ? -1 : 1) * (W / 2 + 60) / k - x, y: (de % 16 / 15 * H - arriba) / k - y },
                    { x: 0, duration: dura, ease: 'power3.in', immediateRender: false }, sale)
                .to(piezas[i], { y: 0, duration: dura, ease: 'power2.inOut' }, sale);
        });

        // El golpe de la última pieza recorre la copa, la vuelve una sola y suelta el papel picado.
        const golpe = at + 2.05;
        piezas.forEach((p, i) => t.to(p, { fill: '#fff', duration: .14 }, golpe + (Math.abs(lugares[i][0]) + lugares[i][1]) * .0019));
        t.fromTo(copa, { scale: 1 }, { keyframes: [{ scale: 1.05, duration: .09 }, { scale: 1, duration: .3, ease: 'power2.out' }], immediateRender: false }, golpe)
            .to(entera, { autoAlpha: 1, duration: .22 }, golpe + .45)
            .to(dibujo, { autoAlpha: 0, duration: .1 }, golpe + .65);

        const tonos = getComputedStyle(raiz), azar = gsap.utils.random;
        const colores = ['uefa', 'conmebol', 'concacaf', 'caf', 'afc', 'ofc'].map(c => tonos.getPropertyValue(`--${c}`)).filter(c => c !== campeon.color).concat('#fff', '#fff');
        for (let i = 0; i < (W < 700 ? 70 : 130); i++) {
            const p = document.createElement('i'), lado = azar(8, 22);
            p.className = 'papel';
            Object.assign(p.style, { width: `${lado}px`, height: `${i % 3 ? lado : lado * .45}px`, left: `${azar(0, 100)}%`, background: colores[i % colores.length],
                clipPath: i % 4 ? '' : 'polygon(0 0, 100% 0, 0 100%)' });
            telon.append(p);
            t.fromTo(p, { y: -40 }, { y: H + 40, x: azar(-110, 110), rotation: azar(-450, 450), duration: azar(1.6, 3), ease: 'none' }, golpe + azar(0, 1));
        }
        return { copa, listo: at + 4.2 };
    };

    // La final ocupa la pantalla: chocan los dos colores, se cuentan los goles y el del campeón tapa al rival y se arma la copa.
    const jugarFinal = ultima => animar(CAMPEON, ultima, (t, listo) => {
        const telon = extra('duelo'), W = innerWidth, arriba = Math.max(0, raiz.closest('main').getBoundingClientRect().top), H = innerHeight - arriba;
        telon.style.top = `${arriba}px`;
        telon.setAttribute('aria-hidden', 'true');
        telon.style.setProperty('--s', `${Math.min(W, H) * .18}px`);
        const saltar = botonSaltar();

        const lados = [...equipos(cruces[4][0])].map((e, i) => {
            const nombre = e.querySelector('span').textContent, estilo = getComputedStyle(e);
            const el = document.createElement('div');
            el.className = `lado ${i ? 'der' : 'izq'}`;
            el.innerHTML = '<div><p><span></span><b>0</b><small>Gana por penales</small></p></div>';
            el.querySelector('span').textContent = nombre;
            el.style.setProperty('--c', estilo.getPropertyValue('--c'));
            el.style.setProperty('--t', estilo.getPropertyValue('--t') || 'var(--noche)');
            el.style.fontSize = `${Math.min(H * .2, W * .4 / (nombre.length * .56))}px`;
            telon.append(el);
            return { el, nombre, color: estilo.getPropertyValue('--c'), letra: el.style.getPropertyValue('--t'), texto: el.querySelector('p'), gol: el.querySelector('b'), goles: parseInt(e.querySelector('b').textContent),
                penales: e.querySelector('b').textContent.includes('p'), gana: e.classList.contains('gana'), s: i ? 1 : -1 };
        });
        const campeon = lados.find(l => l.gana), rival = lados.find(l => !l.gana);

        lados.forEach(l => t.fromTo(l.el, { xPercent: 101 * l.s }, { xPercent: 0, duration: .45, ease: 'power3.in' }, 0)
            .to(l.texto, { x: 40 * l.s, duration: .08 }, .45)
            .to(l.texto, { x: 0, duration: .3 }, .53));

        // Se arma desde el último gol, que siempre es del campeón.
        const goles = [];
        for (let a = campeon.goles, b = rival.goles, turno = true; a || b; turno = !turno)
            goles.unshift((turno && a) || !b ? [campeon, a--] : [rival, b--]);
        const paso = Math.min(.42, 2.6 / goles.length);
        let at = 1.15;
        for (const [l, valor] of goles) {
            t.call(() => { l.gol.textContent = valor; }, null, at)
                .fromTo(l.gol, { yPercent: 30, scale: .9 }, { yPercent: 0, scale: 1, duration: Math.min(.28, paso), ease: 'back.out(3)', immediateRender: false }, at);
            at += paso;
        }
        if (campeon.penales) t.set(campeon.el.querySelector('small'), { visibility: 'visible' }, at += .2);
        at += .7;

        t.set(campeon.el, { zIndex: 1 }, at)
            .to(campeon.el, { '--q': campeon.s > 0 ? '-40%' : '140%', duration: .55, ease: 'power3.inOut' }, at)
            .to(campeon.texto, { x: -campeon.s * W / 4, scale: 1.25, duration: .55, ease: 'power3.inOut' }, at)
            .call(() => pintar(CAMPEON, ultima), null, at + .6);
        const { copa, listo: sube } = armarCopa(t, telon, campeon, W, H, at + .6);

        // Con la pantalla tapada, la página ya cambia de título: al subir el telón está todo en su lugar.
        t.call(() => { saltar.remove(); scrollTo(0, 0); listo(); }, null, sube - .7)
            .to(telon, { yPercent: -100, duration: .7, ease: 'power3.inOut' }, sube)
            .call(() => {
                trazar();
                const fija = copaFija(), de = copa.getBoundingClientRect(), a = fija?.getBoundingClientRect();
                if (fija) fija.style.visibility = 'hidden';
                sumar(t, fija
                    ? gsap.to(copa, { x: a.left - de.left, y: a.top - de.top, scale: a.height / de.height, transformOrigin: '0 0', duration: .75, ease: 'power3.inOut',
                        onComplete: () => { fija.style.removeProperty('visibility'); copa.remove(); } })
                    : gsap.to(copa, { y: -H, duration: .7, ease: 'power3.inOut' }));
                const tramos = svg.querySelectorAll('.franja'), sube = gsap.timeline();
                gsap.set(tramos, { strokeDashoffset: 1 });
                tramos.forEach((p, i) => sube.to(p, {
                    strokeDashoffset: 0, duration: i === 4 ? .55 : .2, ease: i === 4 ? 'power3.out' : 'none'
                }, i ? '>' : .4));
                sumar(t, sube);
            }, null, sube)
            .call(() => {}, null, sube + 1.9);
    });

    const ir = (hasta, ultima) => {
        cortar();
        if (hasta <= n || quieto.matches || document.hidden) { pintar(hasta, ultima); return; }
        const antes = ventana(n);
        if (hasta > n + 1) pintar(hasta - 1, ultima);
        if (hasta === CAMPEON) return jugarFinal(ultima);
        return animar(hasta, ultima, t => {
            const r = hasta - 1;

            if (!ancho.matches && ventana(hasta) !== antes) {
                abrir(ventana(hasta));
                n = hasta - 1;
                svg.replaceChildren();
                t.fromTo(raiz, { x: 28, autoAlpha: 0 }, { x: 0, autoAlpha: 1, duration: 0.3, ease: 'expo.out' });
            }

            // Primero los resultados: quien pierde se vacía. Después una pelota lleva a cada ganador.
            const faltan = cruces[r].some(c => c.dataset.ver !== '2');
            t.call(() => { cruces[r].forEach(c => { c.dataset.ver = 2; }); trazar(); });
            const salida = t.duration() + (faltan ? 0.85 : 0.1);

            const lista = cruces[r];
            lista.forEach((c, i) => {
                // Los dos lados avanzan a la par, de arriba hacia abajo.
                const inicio = salida + (ancho.matches ? i % (lista.length / 2) : i) * 0.045;
                const llegada = equipos(cruces[r + 1][i >> 1])[i % 2];
                let g;
                t.call(() => {
                    const via = nuevo('nexo paso', enlace(r, i).d), largo = via.getTotalLength(), o = { p: 0 };
                    g = pelota(svg, 9);
                    sumar(t, gsap.to(o, { p: 1, duration: 0.5, ease: 'power2.inOut', onUpdate: () => {
                        const q = via.getPointAtLength(o.p * largo);
                        g.setAttribute('transform', `translate(${q.x} ${q.y}) rotate(${o.p * largo * 6.4})`);
                    } }));
                }, null, inicio);
                t.call(() => { llegada.classList.add('llego', 'llega'); g.remove(); }, null, inicio + 0.52);
                t.call(() => llegada.classList.remove('llega'), null, inicio + 0.68);
                t.call(() => {}, null, inicio + 1);
            });
        });
    };

    const observador = new ResizeObserver(() => { if (!tl) trazar(); });
    // Con la pestaña oculta el navegador frena la animación y el servidor se cansa de esperar.
    const alOcultar = () => { if (document.hidden) cortar(); };
    document.addEventListener('visibilitychange', alOcultar);
    const mostrar = crear && !quieto.matches && !document.hidden;
    if (!mostrar) { limpiar(); pintar(ronda, ultima); }
    observador.observe(raiz);
    ancho.addEventListener('change', () => { if (actual?.raiz === raiz) { cortar(); trazar(); } });
    document.fonts.ready.then(() => { if (actual?.raiz === raiz && !tl) trazar(); });
    actual = { raiz, ir, cortar, observador, alOcultar };
    if (mostrar) return crearLlaves(ultima);
}

export const ir = (ronda, ultima) => actual?.ir(ronda, ultima);
