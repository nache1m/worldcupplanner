---
version: 1
slug: "interfazusuario-components-pages-fixture-razor"
primary_target: "InterfazUsuario/Components/Pages/Fixture.razor"
related_targets: []
---

# Fixture: sorteo y llaves

- **Scope:** `/fixture` (sorteo, grupos, llaves). El mundo visual se extiende luego al resto de la app.
- **Mode:** experience. **Build path:** code-led (sin generación de imágenes).
- **Audience / job:** visitante del portfolio; entender el sorteo y llegar al campeón en pocos minutos.
- **Constraints:** solo `InterfazUsuario`; `Dominio` y `Servicio` intactos. GSAP para secuencias. Escritorio primero, versión propia en celular.
- **Confirmed behavior:** sorteo guiado, 40 a 60 s, bombo por bombo, con pausa, acelerar y saltar. Llaves ronda por ronda; el visitante decide cuándo avanzar.
- **Must not feel like:** plantilla de administración; show que tape la lectura; sitio oficial de la FIFA. Tampoco usar emblemas olímpicos.
- **Approved sketch:** `.impeccable/mocks/decision/munich.html` y `.png` (datos de muestra).

## Direction contract

- **THESIS:** El sorteo es un tablero legible de una mirada: 12 grupos por 4 bombos. Rechaza el estadio oscuro con dorado y las tarjetas de tablas.
- **OWN-WORLD:** Celeste pleno y plata; seis colores planos, uno por confederación; azul noche para texto; blanco reservado al equipo en juego y al campeón. Grotesca firme, ángulos de 0, 45 y 90 grados, sin sombras ni esquinas redondeadas. Cada estado lleva marca además de color.
- **STORY:** Se ve quién sale, a qué grupo va y por qué otro grupo no puede recibirlo. Después, quién avanza ronda a ronda hasta el campeón.
- **FIRST VIEWPORT:** Arriba, campo celeste con el equipo en letra enorme a la izquierda; explicación y controles a la derecha. Abajo, la grilla completa. Una franja blanca baja a 45 grados desde el nombre hasta su casilla. Antes del sorteo, la acción principal es "Generar fixture".
- **FORM:** Sistema gráfico de Múnich 1972, candidato 4 de 7. seed:08467bc7cf8b88e4
- **FINISH:** "unreviewed and undocumented is unfinished; this build ends with the finish review, the verdict, DESIGN.md, and every shipping raster carrying its provenance"

## Signature interaction and motion

La franja se traza, entrega el color de la confederación a la casilla y se retira. En las llaves, la pelota presenta los cruces y lleva a cada ganador; la franja vuelve con el camino del campeón. Con movimiento reducido se ve directamente el resultado.

## Llaves

Escritorio (desde 1280 px): cuadro completo en espejo, final al centro. Debajo, dos rondas por vez. Al avanzar aparecen los resultados, quien pierde queda en contorno y una pelota lleva al ganador a su lugar.

Creación (unos 7 s, se puede saltar): el tablero se vuelve cancha y cada pase presenta un partido. En pantallas angostas los 16 cruces entran a la vista en dos columnas y después van a su lugar. Final: los dos colores chocan a pantalla completa, se cuentan los goles y el del campeón tapa al rival. Los 32 equipos arman la copa pieza por pieza, cae papel picado y la copa queda junto al nombre. Es un trofeo propio, geométrico: no imita al de la FIFA. Con el campeón, su camino queda en blanco y en escritorio sube hasta su nombre.

El celeste es `#349bd3` (antes `#5bb8e8`, el del boceto): blanco a 3,10:1 para texto grande y azul noche a 4,85:1.

## Entrada e inicio

"De 48 a uno": portada y login son una sola pantalla. Los 48 equipos se reducen a 32, 16, 8, 4 y 2, y la franja blanca se traza desde las 48 fichas hasta la copa. Sin torneo terminado se dibuja una muestra sin nombres. Después de entrar, el mismo gráfico muestra el estado real: lo que falta va en contorno, y el título y el botón dicen el próximo paso.

Toda franja se ve trazarse, nunca aparece entera (salvo con movimiento reducido).

## taste-skill en este proyecto

Se aplica a toda la interfaz, según el tipo de pantalla.

- **Inicio y login:** una sola pantalla de acceso, elegida con el usuario; no lleva las secciones de una página comercial ni su control final (`gate.mjs`).
- **Fixture, partidos, equipos y gestión:** bordes iguales, un solo sistema de botones, tarjetas y formularios, texto de lectura desde 16 px y nada bajo 13 px, controles de 44 px, foco visible, respuesta al pasar y presionar, textos concretos, y revisión a 1440, 1024, 768, 390 y 320.
- **No se aplica a pantallas de trabajo:** una sección por pantalla, pie comercial, fotografías y momentos sorteados.
- **Manda Múnich 72:** no se sortean paleta, tipografía ni fondos. El color ocupa regiones enteras aunque la skill pida una interfaz casi neutra. Esquinas rectas.
- **Movimiento:** GSAP para sorteo y llaves; nada aparece ni se mueve por hacer scroll. Botones, enlaces y menús siguen los tiempos de taste-skill.
- **Sin violeta:** OFC pasa de violeta a rosa `#c8326e`. El boceto aprobado todavía muestra el violeta.
- Los avisos del control que choquen con lo anterior se exceptúan uno por uno, con motivo.

## Open decisions

- Lista de 48 selecciones frente a los cupos del servicio.
- Uso de banderas junto al color de confederación.
