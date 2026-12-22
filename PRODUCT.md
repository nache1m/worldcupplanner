# Product

<!-- impeccable:product-schema 1 -->

## Platform

web

## Users

- **Principal:** quien visita el portfolio y recorre la demo en pocos minutos, sin conocer el producto. Tiene que entender qué hace y ver el sorteo y las llaves funcionando.
- **Roles dentro del producto**, que el visitante puede asumir:
  - **Administrador:** gestiona usuarios, estadios, equipos, partidos, fixture, importación, logs y exportación.
  - **Editor:** gestiona equipos, partidos, fixture e importación, consulta logs y administra su cuenta.
  - **Periodista:** consulta equipos, partidos y fixture, y recibe notificaciones. No genera ni edita.

## Product Purpose

WorldCup Planner 2026 administra un torneo de 48 selecciones de punta a punta: carga de equipos y estadios, sorteo de grupos, calendario, resultados, tablas, llaves eliminatorias y campeón. Nació como proyecto académico (ORT) y esta versión es una pieza de portfolio.

Éxito: en una visita corta, la persona genera un fixture, sigue el sorteo, simula el torneo y llega al campeón sin ayuda.

## Positioning

El torneo es reproducible: la misma semilla, con los mismos equipos y parámetros, produce el mismo sorteo. El sorteo respeta reglas reales de confederación, no es un reparto al azar.

## Operating Context

Recorrido central: 48 equipos y al menos 4 estadios → generar fixture (semilla, fecha de inicio, máximo de partidos por día, días entre jornadas, motor de simulación) → resultados de grupos, manuales o simulados → dieciseisavos, octavos, cuartos, semifinal, tercer puesto y final. "Simular torneo" recorre todo de una vez.

El sorteo y las llaves se componen primero para escritorio. En celular tienen una versión propia y toda la funcionalidad está disponible.

## Capabilities and Constraints

- **Stack:** Blazor Server en .NET 8, EF Core y SQL Server. Se mantiene.
- **Alcance del rediseño:** solo `InterfazUsuario`. `Dominio`, `Servicio` y sus tests no se modifican. Bootstrap se retira.
- **Movimiento:** GSAP para las secuencias, con el criterio de las skills de Emil Kowalski para decidir qué se anima, cuánto dura y cómo se interrumpe.
- **Diseño:** toda la interfaz se diseña con Impeccable y taste-skill (`design-taste-frontend`). Ante un choque, manda la dirección visual elegida con el usuario.
- **Sorteo:** 4 bombos de 12 por ranking, 12 grupos (A–L) de 4; máximo 2 equipos UEFA por grupo y 1 de cada una de las demás confederaciones. El servicio devuelve el resultado terminado: la animación representa ese resultado, nunca lo inventa.
- **Cupos por confederación:** UEFA 16, CAF 9, AFC 8, CONMEBOL 7, CONCACAF 7, OFC 1.
- **Motores de simulación:** probabilístico y aleatorio.
- **Acceso:** el login se mantiene. Se suma acceso demo de un clic por rol, solo con `"Demo": true` en la configuración, que también crea las cuentas que falten.
- **Terminología:** fixture, bombo, cruces, semilla, dieciseisavos, tercer puesto. Interfaz en español rioplatense.

### Decisiones abiertas

- Los cupos del servicio pueden no coincidir con las selecciones clasificadas a 2026. Hay que contrastarlo con fuentes y decidir cómo armar la lista de 48.
- En la demo pública cualquiera entra como administrador y puede borrar datos o cuentas. Falta definir cada cuánto se restaura.
- Dónde se publica la demo y con qué base de datos.

## Brand Commitments

Nombre: WorldCup Planner 2026. No hay otros compromisos de marca confirmados.

## Evidence on Hand

- `README.md`: descripción, puesta en marcha y usuarios demo.
- El repositorio no contiene selecciones, estadios ni banderas. Se preparará un conjunto con 48 selecciones reales, banderas de libre uso y estadios de 2026, con sus fuentes registradas.
- No hay testimonios, métricas de uso ni clientes. No inventarlos.

## Product Principles

1. **El sorteo y las llaves son el producto.** El resto de las pantallas ayuda a llegar ahí.
2. **La animación explica.** Muestra de qué bombo sale un equipo, a qué grupo va y quién avanza.
3. **Quien mira manda.** Toda secuencia larga se puede saltear, y el resultado final siempre es accesible.
4. **Lo mostrado es lo calculado.** La interfaz nunca contradice ni adorna los datos del servicio.
5. **Se entiende en la primera visita.** Cada estado indica cuál es el próximo paso.

## Accessibility & Inclusion

Sin norma exigida. Las secuencias deben respetar `prefers-reduced-motion` y dejar el mismo resultado visible.
