# El Último Descenso · Prueba de aceptación del MVP

Estado: candidato para probar; aceptación humana pendiente. Gráficos y animaciones definitivos fuera de esta revisión.

## Preparación

- Reservar 30–45 minutos por persona; si el descenso dura más, registrar el tiempo real. Probar al menos con tres personas, incluyendo alguien que no conozca el proyecto. El observador no explica las reglas al empezar: anota dónde se necesita ayuda.
- En Linux, abrir `ElUltimoDescenso.x86_64` (dar permiso de ejecución si la copia lo perdió). En Windows, abrir `ElUltimoDescenso.exe` de la compilación Windows. Conservar toda la carpeta del juego.
- Probar en el ordenador y pantalla de la presentación, con teclado, ratón y sonido. Registrar sistema, resolución, auriculares/altavoces y el identificador de `VERSION.txt`.
- Usar una cuenta de sistema de pruebas para empezar sin tocar partidas personales. **Nueva partida sustituye el progreso tras confirmar**. Continuar conserva lo permanente y empieza en el Valhalla; no reanuda una habitación a medias.
- Una compilación de Linux no sirve para Windows. Cada plataforma requiere su compilación y su propia comprobación. Los guardados son locales al equipo y cuenta.

## Primera partida: comprensión sin ayuda

1. En el menú, abrir Jugar y elegir Nueva partida o Continuar según el guardado de pruebas. Leer prólogo y guía. ¿Se entiende quién es Björn, por qué desciende y cómo empezar?
2. Encontrar el altar y la puerta; reconocer que al principio puede faltar moneda para mejorar.
3. Vencer al primer errante y después al vigía. Probar movimiento, ataque dirigido y esquiva. Anotar golpes cuya causa no se haya entendido, avisos difíciles de distinguir o controles que no respondan como se esperaba.
4. Recoger recuerdos, elegir una bendición y visitar el refugio. Leer el fragmento opcional con E. ¿Se distinguen moneda, curación y lectura? ¿Se entiende qué se conserva al morir?
5. Ante un acceso sellado, explorar las salas pendientes. Consultar el recorrido en pausa si hace falta. Anotar desorientación y tiempo perdido.
6. Llegar al Custodio y después a Profundidades. Escuchar y observar los avisos, los pinchos y los ataques encadenados de los jefes. Anotar daño recibido, muertes y si hubo una oportunidad clara para responder.
7. Llegar al segundo refugio, completar los encuentros pendientes y leer la inscripción. Vencer al Guardián del Vínculo, romper voluntariamente el sello y leer el reencuentro. ¿Se entiende la renuncia y la decisión compartida de Sigrid?

Si no se alcanza el final en la sesión, registrar dónde y por qué. No presentar el recorrido como completado ni conceder mejoras artificiales para medir dificultad.

## Segunda pasada: persistencia, comodidad y presentación

- Comprobar Jugar, Opciones, Créditos y Salir en el menú. Entrar en Jugar y volver con el botón y con Esc sin iniciar partida ni cambiar el guardado. Sin progreso, Continuar debe estar desactivado; con progreso, debe poder recuperarlo. Cancelar la confirmación de Nueva partida debe conservar los datos y volver a la selección.

- Abrir Créditos desde el menú, comprobar los cuatro nombres del equipo y volver mediante el botón y mediante Esc. La partida no debe iniciarse ni cambiar su progreso.

- Morir, gastar recuerdos en salud o hacha y descender otra vez. Verificar mejoras conservadas y bendiciones reiniciadas. Comparar si la mejora se percibe.
- Abrir pausa durante un encuentro. Cambiar a otra aplicación: el juego debe quedar pausado al regresar y esperar Reanudar. Comprobarlo también con audio.
- Abrir opciones desde menú y pausa, ajustar volúmenes y desactivar impactos; volver con Esc. Los avisos de peligro deben seguir visibles y el combate no debe reanudarse al cerrar opciones.
- Reducir la ventana, abrir pausa, bendiciones, mejoras y lecturas. Desplazarse hasta el último botón. Probar navegación por teclado y ratón; anotar textos cortados, solapamientos o foco perdido.
- Cancelar el regreso al menú durante un combate: sala, salud y enemigos se conservan. Confirmarlo en otra ocasión: se conserva lo permanente y termina el intento.
- Cerrar y abrir: aparece el menú, Continuar conserva moneda, mejoras e historia. Prólogo y guía ya leídos no se repiten. Opciones se conservan.
- Tras el final, volver al menú y continuar: repetición desde el Valhalla fuera del epílogo, con progreso conservado.
- Probar Salir, su cancelación y su confirmación en el ejecutable. Comprobar el arranque sin Unity Hub ni editor abierto.

## Registro por persona (copiar para cada sesión)

- Persona y experiencia con juegos similares:
- Fecha, sistema, resolución, audio e identificador de compilación:
- Partida nueva / progreso inicial (salud, hacha):
- Tiempo hasta entender controles / primer refugio / Custodio / final:
- Intentos y muertes; sala y causa de cada una:
- Bendiciones elegidas; compras; recuerdos al terminar:
- Ayuda externa necesaria y momento:
- Legibilidad de avisos (1–5) y ejemplo:
- Comodidad de controles (1–5) y ejemplo:
- Claridad del objetivo e historia (1–5) y ejemplo:
- Dificultad: demasiado fácil / adecuada / demasiado difícil; dónde:
- Sonido: avisos distinguibles, volumen y repetición:
- ¿Querrías intentar otro descenso? ¿Por qué?:
- Lo mejor / principal frustración / cambio prioritario:
- Resultado: completó / no completó / interrumpió; motivo:

## Incidencias y ajustes

| ID | Compilación / sistema | Sala y pasos para reproducir | Esperado / observado | Frecuencia | Prioridad | Estado / comprobación tras arreglo |
|---|---|---|---|---|---|---|
| — | — | — | — | — | — | Sin sesiones registradas |

Prioridad: **bloqueante** (no arranca, bloqueo del recorrido o pérdida de progreso), **alta** (impide jugar o entender un aviso esencial), **media** (confusión o incomodidad frecuente), **baja** (detalle de presentación).

Cambiar una familia de valores por vez, registrar motivo y volver a probar. Ejemplos: daño enemigo si castiga de forma desproporcionada; tiempo de aviso si el golpe no se puede leer; economía si morir no permite avanzar; oferta de bendiciones si siempre se descartan las mismas. No reducir automáticamente el daño solicitado antes de observar partidas. Las notas 1–5 orientan la conversación; no son una prueba objetiva de diversión.

## Criterio de entrega

- Sin bloqueantes ni incidencias altas abiertas; se puede recorrer de menú a desenlace, morir, mejorar y volver a jugar.
- Persistencia y navegación verificadas en la compilación, sin recurrir al editor.
- Al menos una partida completa observada y una sesión desde cero en cada plataforma de presentación. Registrar si el final requiere varios intentos y cuánto tiempo real lleva.
- Revisar la mezcla escuchando una partida con varios enemigos y ambos guardianes.
- Repetir los pasos afectados después de cada arreglo y ejecutar las pruebas automáticas si cambia comportamiento.
- Compilar de nuevo tras los últimos cambios, identificar la versión, probar ese mismo paquete en los dos equipos y conservar una copia local para la presentación.

**Pendiente:** resultados humanos, ajustes derivados, aceptación de Linux y Windows. Una compilación y las pruebas automáticas no cierran por sí solas el punto 8.
