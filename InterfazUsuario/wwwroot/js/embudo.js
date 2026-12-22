const { gsap } = window;
const SVG = 'http://www.w3.org/2000/svg';
const LUGARES = [48, 32, 16, 8, 4, 2];
// La muestra de la entrada: una letra por confederación; cada ronda dice qué lugares de la anterior siguen.
const CONF = { u: 'uefa', s: 'conmebol', n: 'concacaf', f: 'caf', a: 'afc', o: 'ofc' };
const MUESTRA = 'sfanusfausnfunuauufauafnusufuaufsaunfusonufsuanu';
const SIGUEN = [[42, 29, 14, 27, 4, 13, 16, 28, 41, 18, 30, 17, 36, 10, 24, 40, 3, 6, 0, 11, 35, 43, 34, 5, 8, 32, 12, 20, 23, 25, 39, 45],
    [1, 2, 5, 7, 8, 11, 12, 15, 17, 18, 20, 23, 24, 27, 29, 30], [1, 3, 4, 6, 9, 10, 12, 15], [1, 2, 4, 7], [1, 2]];
let actual = null;

export function detener() {
    actual?.tl?.kill();
    actual?.observador.disconnect();
    actual = null;
}

const muestra = () => {
    const rondas = [[...MUESTRA].map((c, i) => ({ nombre: String(i), conf: CONF[c] }))];
    SIGUEN.forEach(s => rondas.push(s.map(i => rondas.at(-1)[i])));
    return rondas;
};

export function iniciar(raiz, datos, campeon, ritmo) {
    detener();
    const rondas = datos ?? muestra();
    campeon ??= datos ? null : rondas[5][1].nombre;

    const armar = () => {
        raiz.replaceChildren();
        const W = raiz.clientWidth, H = raiz.clientHeight - 30, chico = W < 800, g = chico ? 3 : 6, alto = Math.min(H / 16 * .78, 30);
        // Cuántas columnas ocupa cada ronda y el ancho de sus fichas.
        const pesos = chico ? [[4, 11], [2, 15], [1, 26], [1, 30], [1, 34], [1, 38]] : [[4, 46], [2, 62], [1, 100], [1, 108], [1, 116], [1, 128]];
        const copaW = chico ? 62 : Math.min(H * .62, 230), copaH = copaW * 228 / 208;
        const total = pesos.reduce((s, [n, w]) => s + n * w + (n - 1) * g, 0);
        const k = (W - total - copaW) / 6 < (chico ? 8 : 30) ? (W - copaW - (chico ? 48 : 180)) / total : 1, sep = (W - total * k - copaW) / 6;
        let x = 0;
        const rotulos = [], cols = pesos.map(([n, w], c) => {
            const bw = w * k, ancho = n * bw + (n - 1) * g * k;
            const lista = rondas[c].map((equipo, i) => {
                const el = document.createElement('span'), left = x + (i % n) * (bw + g * k), top = (Math.floor(i / n) + .5) / (LUGARES[c] / n) * H - alto / 2;
                el.className = `ficha ${equipo?.conf ?? ''}`;
                el.style.cssText = `left:${left}px;top:${top}px;width:${bw}px;height:${alto}px;line-height:${alto}px`;
                if (datos && c > 2 && W >= 1100) el.textContent = equipo?.nombre ?? '';
                raiz.append(el);
                return { el, nombre: equipo?.nombre, left, top, fin: left + bw };
            });
            const rotulo = document.createElement('b');
            rotulo.textContent = LUGARES[c];
            rotulo.style.left = x + 'px';
            raiz.append(rotulo);
            rotulos.push(rotulo);
            x += ancho + sep;
            return lista;
        });

        const copa = new Image();
        copa.src = 'copa.svg';
        copa.alt = '';
        copa.className = campeon ? '' : 'falta';
        copa.style.cssText = `left:${W - copaW}px;top:${(H - copaH) / 2}px;width:${copaW}px;height:${copaH}px`;
        raiz.append(copa);

        // La franja sigue al campeón: sale de su ficha entre las 48 y dobla a 45 grados entre ronda y ronda.
        let linea = null;
        const puntos = cols.map(l => l.find(p => p.nombre === campeon));
        if (campeon && puntos.every(Boolean)) {
            const doblar = (x0, x1, y0, y1) => {
                const m = (x0 + x1) / 2, q = Math.min(Math.abs(y1 - y0) / 2, (x1 - x0) * .4), v = Math.sign(y1 - y0);
                return `H${m - q}L${m} ${y0 + v * q}V${y1 - v * q}L${m + q} ${y1}`;
            };
            const y = p => p.top + alto / 2;
            let d = `M${puntos[0].left} ${y(puntos[0])}`;
            puntos.slice(1).forEach((p, i) => { d += doblar(Math.max(...cols[i].map(q => q.fin)), cols[i + 1][0].left, y(puntos[i]), y(p)); });
            d += doblar(puntos[5].fin, W - copaW, y(puntos[5]), H / 2) + `H${W - copaW * .8}`;
            const svg = document.createElementNS(SVG, 'svg');
            linea = document.createElementNS(SVG, 'path');
            linea.setAttribute('pathLength', 1);
            linea.setAttribute('d', d);
            linea.style.strokeWidth = chico ? 5 : 9;
            svg.append(linea);
            raiz.prepend(svg);
        }
        return { cols, rotulos, copa, linea };
    };

    let { cols, rotulos, copa, linea } = armar(), ancho = raiz.clientWidth, tl = null;
    if (!matchMedia('(prefers-reduced-motion: reduce)').matches && !document.hidden) {
        tl = gsap.timeline().timeScale(ritmo);
        tl.from(cols[0].map(p => p.el), { scaleX: 0, transformOrigin: '0 50%', duration: .25, ease: 'power2.out', stagger: .009 }, .1);
        // Cada ronda sale de las fichas de la anterior.
        cols.slice(1).forEach((lista, c) => {
            const at = .7 + c * .28;
            lista.forEach((p, i) => {
                const de = p.nombre && cols[c].find(q => q.nombre === p.nombre);
                tl.from(p.el, { x: de ? de.left - p.left : 0, y: de ? de.top - p.top : 0, autoAlpha: 0, duration: .42, ease: 'power3.inOut' }, at + i / lista.length * .14);
            });
            tl.from(rotulos[c + 1], { autoAlpha: 0, duration: .25 }, at + .25);
        });
        // La copa espera en su lugar y salta cuando la franja la alcanza.
        if (linea) tl.fromTo(linea, { strokeDashoffset: 1 }, { strokeDashoffset: 0, duration: 1.8, ease: 'power1.inOut' }, 2.2)
            .fromTo(copa, { opacity: .3 }, { opacity: 1, duration: .2 }, 3.85)
            .fromTo(copa, { scale: .92 }, { scale: 1, transformOrigin: '50% 100%', duration: .5, ease: 'back.out(3)' }, 3.85);
    }

    const observador = new ResizeObserver(() => {
        if (raiz.clientWidth === ancho) return;
        ancho = raiz.clientWidth;
        tl?.kill();
        armar();
    });
    observador.observe(raiz);
    actual = { tl, observador };
}
