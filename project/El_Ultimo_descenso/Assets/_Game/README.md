# El Último Descenso · Candidato para pruebas del MVP

Unity **6000.4.8f1**. Abrir **El Último Descenso > Abrir juego** y pulsar Play.
La entrada sigue siendo `Assets/_Game/Scenes/RunPrototype.unity`. El combate aislado se conserva en **Abrir sala de pruebas**.
Toda la partida evoluciona dentro de la misma escena; solo una habitación está activa a la vez.
Al abrir aparece durante tres segundos la presentación con el título del juego; pasa automáticamente al menú principal o se omite pulsando cualquier tecla. Jugar abre la selección de partida: Nueva partida empieza desde cero y Continuar recupera el progreso y empieza en el Valhalla. El prólogo y la guía aparecen al entrar en la partida si aún no se han leído.

## Recorrido de un descenso

- **Valhalla:** comprar mejoras de salud o daño y cruzar la puerta derecha.
- **Umbral de Hel:** cinco encuentros seleccionados entre seis diseños, un refugio y el Custodio. Se introduce primero al errante y después al vigía. El refugio aparece tras esos dos encuentros introductorios. Los encuentros posteriores combinan enemigos y pueden conectarse con una bifurcación que permite elegir su orden.
- **Profundidades de Hel:** cinco encuentros seleccionados entre otros seis diseños, un refugio, la inscripción y el Guardián del Vínculo. Se introduce primero al acorazado; después se combinan enemigos y pinchos. El refugio aparece en el tramo intermedio, antes de los dos últimos encuentros, para que la tercera bendición tenga uso antes del jefe.
- Para acceder al Custodio y a la inscripción hay que completar los cinco encuentros de la región correspondiente. Una puerta sellada indica cuántos quedan pendientes; hay que explorar el otro camino si aún falta alguno.
- La inscripción se lee con E. Explica el regreso al Valhalla y bloquea el acceso al jefe final hasta comprender el vínculo.
- Derrotar al jefe final permite acercarse al sello y pulsar E para renunciar al retorno. El reencuentro con Sigrid precede a la pantalla final. Ambos permanecen muertos, juntos en Hel; no hay combate después del sello.

El catálogo contiene **17 diseños funcionales más Valhalla**: doce de combate, dos refugios, dos arenas y la sala narrativa. Cada intento utiliza quince habitaciones de las regiones más Valhalla: siete en el Umbral y ocho en Profundidades. Se seleccionan cinco de seis diseños de combate por región sin repetir.

## Qué cambia entre intentos

La distribución de obstáculos, los diseños seleccionados, ciertas composiciones y posiciones de enemigos, el orden de encuentros y las conexiones compatibles. Los tramos centrales pueden ser lineales o bifurcarse y reunirse; todos los combates previstos siguen siendo necesarios para avanzar de región.

Se conservan la introducción gradual de amenazas, los guardianes, el orden narrativo y las reglas de recompensas. Las habitaciones mantienen su estado al revisitar: no reaparecen enemigos ni recursos y no cambian de diseño. Un nuevo intento genera un recorrido nuevo.

Las puertas pueden estar al norte, sur, este u oeste. Se aparece dentro de la sala junto al portal recíproco, con un margen de seguridad. Las aberturas sin conexión quedan cerradas como muro. La cámara continúa fija y muestra toda la sala.

El HUD muestra el nombre de la habitación y el progreso de los cinco encuentros previos al jefe. Acercarse a una puerta permite consultar su destino y si está superado. **Esc** abre la pausa, donde se puede consultar el recorrido, las conexiones y el estado de cada habitación.

## Controles

**WASD** mueve, el ratón orienta, **clic izquierdo** ataca, **espacio** esquiva, **E** interactúa y **Esc** pausa.
Las mejoras, bendiciones, narrativa y desenlace detienen el mundo y bloquean ataques. Las curaciones y los recuerdos se recogen por contacto. En **Esc → Opciones** se ajustan música, efectos y las señales opcionales de impacto.

## Combate y recompensas provisionales

| Enemigo | Salud | Daño | Patrón |
| --- | ---: | ---: | --- |
| Guerrero errante | 75 | 30 | Persigue, anuncia el golpe y se recupera |
| Vigía espectral | 60 | 25 | Mantiene distancia y dispara en dirección anunciada, sin perseguir al jugador |
| Guardián acorazado | 125 | 35 | Básico: anuncia y ejecuta una carga recta, después se recupera |
| Custodio del Umbral | 300 | 40 | Alterna golpe frontal y carga |
| Guardián del Vínculo | 400 | 40 / 35 | Alterna arco de golpe y oleada con hueco verde; espera a que termine antes de atacar de nuevo |

- Salud inicial de Björn: 100; daño del hacha: 25. El contacto normal no causa daño.
- Los muros bloquean golpes, proyectiles y movimiento; la esquiva pasa a través de enemigos, pero no de paredes. La invulnerabilidad cubre solo parte de la esquiva.
- Protección tras impactos: 0,45 s en Björn y 0,05 s en enemigos, compatible con golpes y ecos independientes.
- **Pinchos:** 2 s de reposo, 1 s de aviso ámbar y 0,7 s de actividad roja. 20 de daño, una vez por activación. Se detienen en pausa, reinician el reposo al volver y se desarman al superar la sala. Dejan libres los puntos de llegada.
- **Curación:** hasta 35 puntos tras el Custodio y en ambos refugios. Con salud completa permanece disponible. Se consume una vez por intento; no requiere E y no revive.
- **Recuerdos:** 90 en los cinco encuentros del Umbral, 50 del Custodio, 125 en los cinco encuentros de Profundidades y 75 del jefe final: **340 en total** si se recoge todo. Los refugios no entregan moneda.
- Salud permanente: +20 por nivel, máximo cinco niveles, de 100 a 200; costes 30, 60, 90, 120 y 150 recuerdos (450 en total).
- Daño permanente: +5 por nivel, máximo cinco niveles, de 25 a 50; costes 40, 80, 120, 160 y 200 recuerdos (600 en total). Se suma al daño base antes de Filo y Eco.

### Primera propuesta de ritmo (punto 3)

- Umbral: dos introducciones individuales, refugio, dos encuentros de dos enemigos y una sala de tres antes del Custodio. En las bifurcaciones se puede llegar a la sala de tres antes de completar la otra rama; el jefe sigue exigiendo todos los encuentros.
- Profundidades: introducción individual al acorazado sin pinchos, dos combinaciones de dos enemigos, refugio, otro encuentro de dos y cierre con los tres tipos básicos juntos. Las variantes cambian los papeles presentes, conservando el tamaño del grupo de cada tramo.
- Al activar una sala transcurren **0,8 s antes de permitir el primer aviso de ataque**. Los enemigos pueden moverse durante ese margen. Volver a activar la sala reinicia este intervalo y los avisos.
- Entre comienzos de avisos hay al menos **0,35 s**. No es un turno exclusivo: pueden coincidir preparaciones, proyectiles y cargas. El objetivo es poder leer el grupo sin eliminar su presión. La pausa congela estos tiempos.
- Custodio: recuperación estacionaria de **1,2 s tras el frontal y 1,6 s tras la carga**. Guardián del Vínculo: **1,5 s tras el frontal y 1,9 s tras desaparecer la oleada**. Su barra indica preparación, ejecución y oportunidad de contraataque. No hay aumento de daño recibido por atacar en esa ventana.

Se conservan como referencia los daños, salud, tres curaciones de 35 y efectos de bendiciones ya implementados. Con 100 de salud, tres cargas de 35 o tres golpes de jefe de 40 son letales; cada curación compensa aproximadamente un error. Vigor permite absorber un impacto adicional de esos ataques. Filo reduce de tres a dos los golpes necesarios contra errantes/vigías y de cinco a cuatro contra acorazados; Eco necesita que el objetivo siga dentro de su área original. Las combinaciones, avisos y contraataques buscan que el posicionamiento siga importando aunque se mantenga pulsado el ataque.

Esta es una propuesta comprobable, pendiente de partidas humanas completas para ajustar dificultad y duración. El punto 4 incorpora la economía y la mejora permanente de daño descritas a continuación.

## Cinco bendiciones, tres elecciones

Las recompensas aparecen tras el primer encuentro del Umbral, tras el Custodio y en el refugio de Profundidades. Cada altar ofrece tres opciones distintas no adquiridas y concede una. Cerrar y reabrir conserva la oferta. Si se obtiene en otro altar una opción de una oferta pendiente, se sustituye únicamente esa opción al regresar.

- **Filo del guerrero:** +15 de daño del hacha.
- **Escarcha de Hel:** los impactos que causan daño ralentizan un 40 % a básicos durante 2 s. Se renueva la duración sin acumular intensidad. Ambos jefes son inmunes; respeta paredes y protección tras impactos.
- **Paso del cuervo:** reduce la recuperación de esquiva de 0,65 a 0,39 s; conserva distancia, duración e invulnerabilidad.
- **Vigor del caído:** +30 de salud máxima temporal y recupera esos 30 puntos. De 40/100 pasa a 70/130, sin alterar las mejoras permanentes.
- **Eco del hacha:** repite una sola vez el área original tras 0,55 s con mitad de daño redondeada hacia arriba. Respeta paredes y equipos; combina con Filo y Escarcha. No sigue al jugador ni genera ecos adicionales.

Las bendiciones se combinan sin repetirse. Se pierden al morir, abandonar, recargar o romper el sello. La pausa detiene sus temporizadores; cambiar de sala cancela los ecos pendientes.

## Guardado

`progress-v1.json` reside en `Application.persistentDataPath`, fuera del repositorio. Conserva recuerdos, niveles de salud y daño, introducción y guía inicial leídas, los tres fragmentos de historia y los indicadores de descubrimiento del vínculo y desenlace. Los guardados anteriores siguen siendo compatibles.

No se guarda un descenso a medias: al abrir se inicia en Valhalla con el progreso permanente. El recorrido, los estados de sala y las bendiciones son temporales. Romper el sello no borra el progreso.

Las escrituras usan temporal y sustitución atómica con copia `.bak`. Una escritura fallida no concede compras, recuerdos ni descubrimientos; el objeto o acción sigue disponible. Si falla la lectura principal se prueba la copia; si ambas fallan se informa y se conservan los archivos.

## Diseños editables y organización

- `Data/RoomLayouts`: doce recursos editables con nombre, región, obstáculos, posiciones de enemigos y trampas. Mantener tres puntos de aparición, espacios libres en las llegadas y acceso al centro y las salidas.
- `Scripts/Generation`: selección de diseños, composición de encuentros y conexiones por intento.
- `Scripts/Rooms`: estado de habitación, puertas, interacciones y recursos.
- `Scripts/Combat` y `Scripts/Characters`: ataques, salud, movimiento y enemigos.
- `Scripts/Progression`: ciclo, bendiciones y guardado.
- `Tests/PlayMode`: comportamiento y aceptación de generación, combate, recompensas, interfaz y persistencia. Usan guardados temporales independientes del progreso real.

La navegación conserva la rejilla del prototipo de salas de 18 × 10. Cambiar el tamaño de habitación requerirá adaptar también la navegación. Las pruebas comprueban los doce diseños y cien semillas de conexiones, además de diez descensos generados en ejecución.

## Comprobación manual

1. En el menú, abrir Jugar y usar Continuar para conservar una partida o Nueva partida para empezar desde cero. Leer el prólogo y la guía cuando aparezcan; Esc → Diario permite releer el prólogo y Opciones → Controles permite repasar cómo jugar. Iniciar varios descensos y observar diseños y ofertas diferentes.
2. Completar los dos encuentros introductorios y visitar el refugio del Umbral. Acercarse a la marca azulada y pulsar E para leer el primer fragmento.
3. Ante una bifurcación, elegir una salida y consultar el recorrido en pausa. Completar el otro camino si el acceso al Custodio sigue sellado.
4. Volver a una sala superada: conserva distribución, enemigos derrotados y recursos consumidos.
5. Entrar por portales verticales: aparecer dentro de la sala, sin rebote automático ni trampas bajo Björn.
6. Vencer al Custodio, leer el segundo fragmento, recoger su bendición y continuar por cinco encuentros de Profundidades.
7. Visitar el segundo refugio y leer el tercer fragmento; después comprender la inscripción, vencer al Guardián y acercarse al sello. Leer el diálogo compartido con Sigrid antes de la pantalla final.
8. Morir o abandonar y volver a descender: recorrido renovado, progreso permanente conservado.

## Estado del punto 8

Preparación técnica de aceptación y compilación de presentación disponible. Pendientes las partidas humanas completas en Linux y Windows, los ajustes derivados de ellas, la revisión auditiva y la aceptación del paquete final. Arte y animaciones definitivos fuera de esta revisión. Las pruebas automáticas comprueban reglas y regresiones, no diversión ni equilibrio final. Ver `Presentation/PRUEBA_DE_JUEGO.md`.

## Validación del punto 2

**74 pruebas PlayMode superadas**: se conservan las comprobaciones anteriores y se añaden cien semillas de generación, selección sin repeticiones, conexiones recíprocas sin puertos duplicados, acceso obligatorio a guardianes y narrativa, navegación y llegadas seguras en los doce diseños, bifurcaciones y bloqueo de región, portales verticales sin rebote, revisitas sin duplicación, diez generaciones reales hasta ambos jefes y un recorrido completo con 280 recuerdos y desenlace. El ejecutable Linux se ha compilado y arrancado durante ocho segundos sin excepciones detectadas. Las pruebas usan guardados temporales; no modifican el progreso real.

## Validación del punto 3

**77 pruebas PlayMode superadas**, incluidas las 74 anteriores. Se comprueban las composiciones y descansos en cien semillas, el margen de llegada, la congelación en pausa, el escalonado con preparaciones solapadas y ataques repetidos de ambos enemigos, y dos golpes de contraataque durante la recuperación de una carga real del Custodio, con indicación en la interfaz. Se actualiza la comprobación de reentrada para exigir primero el nuevo margen seguro y después un aviso completo. Los guardados usados en pruebas son temporales.
El ejecutable Linux se ha compilado y ha permanecido ocho segundos en ejecución sin excepciones detectadas, con una carpeta temporal de preferencias independiente.

Para la prueba humana: jugar descensos completos, registrar duración, habitación de derrota, amenaza que causó el último impacto y bendiciones elegidas. Comparar opciones de bendición y probar con salud inicial de 100 antes de valorar el efecto de mejoras permanentes. Comprobar especialmente las salas de tres enemigos, las oportunidades de castigar a los jefes y si se llega a los refugios con necesidad de curación. Mantener pulsado el ataque debería exigir igualmente moverse y esquivar; si permite ignorar amenazas de forma consistente, queda pendiente otro ajuste.

## Mejoras y economía (punto 4)

El mismo altar del Valhalla ofrece las dos mejoras: indica nivel actual, valor actual y siguiente, coste y recuerdos disponibles. Cada rama tiene su propio precio y límite. Solo se compra desde el Valhalla y la compra cierra el panel; repetir la confirmación no realiza otra compra. Las opciones sin fondos o al máximo se desactivan. Un fallo de escritura conserva moneda, nivel y daño y permite reintentar.

La primera mejora de salud requiere los 30 recuerdos de los dos encuentros introductorios; la primera de daño cuesta 40. Los jefes conceden ahora 50 y 75, para dar más peso al avance. Un descenso con todos los objetos recogidos aporta 340; ambas ramas completas cuestan 1.050. Por ejemplo, dos niveles de salud y tres de daño cuestan 330: un descenso completo permite una inversión importante, sin completar ninguna rama por sí solo. No se han aumentado el daño enemigo, la salud enemiga ni las curaciones.

El daño permanente tiene su propio sumando: perder las bendiciones nunca lo elimina. Al nivel máximo son 50 de daño; con Filo, 65. Eco usa la mitad redondeada hacia arriba del total: con el primer nivel y Filo, 45 + 23 si el objetivo permanece dentro del área. Esta suma se conserva al escoger otras bendiciones; morir, abandonar o terminar elimina solo el componente temporal.

Los guardados de versión 1 siguen siendo compatibles. Si no contienen nivel de daño se interpreta como cero; se mantienen recuerdos, salud y descubrimientos. Compras, recogidas y registros narrativos conservan ambos niveles. No se reinicia ni se modifica el guardado real durante las pruebas.

Para la prueba humana, comparar una inversión en salud con otra en daño y anotar si alguna opción parece obligatoria. Comprobar que ganar profundidad se siente más valioso que repetir las primeras salas. Las cantidades son una propuesta de equilibrio; estos efectos necesitan partidas reales para validarse.

## Validación del punto 4

**84 pruebas PlayMode superadas**: límites y costes independientes, compras sin fondos, compatibilidad con guardados anteriores sin nivel de daño, rechazo de niveles inválidos sin sobrescribir archivos, escritura fallida sin gasto ni mejora y reintento, preservación de ambos niveles y descubrimientos en sucesivas escrituras, compra desde el botón real del altar y bloqueo de doble confirmación o compra fuera del Valhalla, combinación real de daño permanente con Filo y Eco, conservación al morir, abandonar, terminar y recargar. El recorrido completo recoge 340 recuerdos; los importes de las pruebas previas se actualizan para las nuevas recompensas de jefes. Los guardados son temporales y separados del progreso real.

El ejecutable Linux se ha compilado y arrancado durante ocho segundos sin excepciones detectadas, con preferencias temporales independientes.

## Narrativa y diario (punto 5)

Primera versión jugable de los textos del GDD, reunida en `Scripts/Progression/StoryCatalog.cs` para su revisión por el equipo. No añade ilustraciones, voces ni animación definitiva.

- **Prólogo:** presenta la muerte de Björn, el Valhalla, el destino de Sigrid en Hel y su decisión de descender. Aparece una sola vez por guardado, se confirma con E o el botón y se conserva después en el diario. Un guardado anterior sin este indicador muestra el prólogo una vez, preservando todos los demás datos.
- **Un lugar al que volver:** en el refugio del Umbral, Sigrid invita a Björn a dejar de justificar el descanso mediante hazañas.
- **Sin promesas de gloria:** tras derrotar al Custodio, recuerda que el afecto de Sigrid no dependía de su reconocimiento en batalla.
- **Elegir juntos:** en el refugio de Profundidades, Sigrid cuestiona que Björn decida por ambos con la intención de protegerla.
- **Inscripción obligatoria:** mantiene la explicación del sello, el retorno y la renuncia. Björn comprende también que llegar hasta Sigrid no le concede el derecho de decidir por ella.
- **Reencuentro:** tras romper voluntariamente el sello con E, Björn pregunta si Sigrid desea compartir su destino y ella expresa su elección. Ambos permanecen muertos en Hel; no se plantea un rescate de una prisionera ni un regreso a la vida.

Las marcas azuladas de fragmento están en (-4, -2,5) de las tres salas indicadas, sin colisión. Se leen con E dentro del alcance y únicamente con la habitación despejada. Son opcionales y permanecen disponibles para releer. No se confunden con los recuerdos de moneda: no conceden ni gastan recursos y no bloquean las salidas. Revisitar o reiniciar un intento no duplica las marcas ni los descubrimientos.

**Esc → Diario** permite releer el prólogo, los fragmentos encontrados y, después de sus descubrimientos, la inscripción y el reencuentro. Los fragmentos pendientes no muestran títulos ni texto. Cerrar el diario devuelve a la pausa, manteniendo el mundo detenido; Reanudar vuelve al juego. Las lecturas también detienen el combate y bloquean movimiento y ataques.

Confirmar una lectura guarda el descubrimiento antes de continuar. Si la escritura falla, el lector permanece abierto y ofrece el mismo botón para reintentar. Releer un fragmento ya conservado no necesita otra escritura. Muerte, abandono, compras, nuevos descensos y recarga conservan los descubrimientos. No se serializa una partida a medias.

## Validación del punto 5

**93 casos PlayMode verificados**: las 84 comprobaciones anteriores, cinco casos de persistencia narrativa y cuatro pruebas de la experiencia de lectura y diario. Tras ajustar la espera de cálculo de la interfaz en una prueba, los cuatro casos de StoryTests pasan en su última ejecución; los otros 89 pasan en la ejecución general.

Se comprueban prólogo inicial detenido, confirmación, fallo de escritura y reintento, ausencia de repetición al recargar, diario sin anticipar contenido, disponibilidad y navegación hasta los tres fragmentos, bloqueo durante combate o fuera de alcance, lectura y relectura sin moneda ni duplicados, conservación de mejoras y descubrimientos al morir, abandonar y recargar, recuperación desde copia y rechazo de datos inválidos sin sobrescribirlos. El desenlace verifica el diálogo de Sigrid y su decisión compartida. Los escenarios previos reconocen el prólogo mediante una ayuda de pruebas; las pruebas nuevas ejercitan explícitamente ese flujo. Todo usa guardados temporales, sin modificar el progreso real.

La prueba humana debe valorar extensión, claridad y continuidad emocional de los textos, la localización de los fragmentos y si la decisión de Sigrid se entiende como propia. La redacción queda abierta a revisión del equipo.

El ejecutable Linux se ha compilado y arrancado durante ocho segundos sin excepciones detectadas, usando preferencias temporales independientes.

## Audio y respuesta del combate (punto 6)

El banco contiene 29 efectos mono y dos marchas estéreo originales de 48 segundos en PCM a 44,1 kHz. Para regenerarlos, ejecuta `python3 Assets/_Game/Editor/GenerateFeedbackAudio.py` desde la raíz de Unity con NumPy, SciPy y FFmpeg instalados. Las 18 mezclas de muestras CC0 se pueden regenerar por separado con `python3 AudioSources/mix.py`. Consulta `AudioSources/CREDITOS.txt` para conocer las fuentes. Se conservan los GUID existentes. Las dependencias de Python solo se necesitan para regenerar el audio.

- Sonidos diferenciados para hacha, golpes enemigos, eco, inicio de esquiva, impacto evitado durante la invulnerabilidad de esquiva, daño recibido, derrotas y muerte del jugador.
- Avisos distintos para golpe, disparo, carga, oleada y pinchos, además de sus ejecuciones. La oleada tiene una señal para el conjunto, evitando reproducir un disparo por cada proyectil.
- Señales de curación efectiva, recuerdos recogidos, bendición, compra guardada, puerta cruzada, sala superada, fragmento nuevo y desenlace. Los fallos de guardado no reproducen la confirmación de la compra o recogida.
- Pulsos breves, destellos de daño en el actor y cifras del daño o curación **realmente aplicados**. Curar con salud completa, restaurar el personaje al volver al Valhalla y los impactos bloqueados por protección no producen daño ficticio. El ataque al aire conserva su sonido de movimiento sin señalar un impacto.
- Música ambiental en preparación y encuentros normales; transición gradual a música de guardianes y vuelta al ambiente al vencerlos. En pausa y lecturas la música baja; los efectos del mundo se pausan. La confirmación de interfaz y el desenlace pueden sonar con el mundo detenido.

Los efectos de presentación conservan las reglas y tiempos de combate: no aplican retroceso físico, ralentización global ni pausas de impacto. Las áreas de aviso y los huecos de oleada permanecen visibles con audio silenciado y con los efectos opcionales desactivados.

### Ajustes y límites

**Esc → Opciones** ofrece dos volúmenes independientes, un botón de prueba y el interruptor de destellos, pulsos y cifras. Volver devuelve a la pausa, sin reanudar automáticamente el combate. Los ajustes iniciales son música al 45 %, efectos al 70 % e impactos opcionales activados. Se guardan en `audio-settings-v1.json`, separado de `progress-v1.json`; un fallo de escritura mantiene los ajustes de la sesión e informa en el panel.

La presentación utiliza un máximo de doce voces de efectos del mundo, una voz de interfaz, dos de música y dieciséis pulsos/cifras. La mezcla reparte su margen entre efectos activos dando más peso a avisos y daño recibido; las repeticiones muy cercanas se agrupan. Los cambios de habitación cancelan efectos transitorios anteriores. No se crean fuentes de sonido nuevas por cada golpe ni se conservan duplicadas al recargar.

`Resources/FeedbackBank.asset` referencia las pistas de `Audio`. Los efectos cortos se precargan y descomprimen para evitar espera al sonar; la música se reproduce en continuo. `Editor.FeedbackAssetBuilder.ConfigureAudio` aplica estos ajustes de importación compatibles con Unity 6.4. Para sustituir recursos, conservar sus `.meta` y actualizar las referencias del banco si se cambia el catálogo. El orden de su lista corresponde al enum `FeedbackCue`.

### Validación del punto 6

**102 pruebas PlayMode superadas en la ejecución final**: las 93 anteriores y nueve casos de audio y respuesta visual. Se verifican recursos distintos y muestras legibles, niveles reales de los efectos tras importar, daño y curación efectivos, muerte y restauración sin impactos falsos, esquiva aceptada y rechazada por recuperación, impacto evitado, aviso y disparo del vigía, música contextual del guardián, pausa y cambio de sala, controles reales del panel, persistencia y silenciamiento, avisos visuales conservados, confirmación solo tras compras y recogidas guardadas, fallo y reintento de ajustes, límites de objetos y ausencia de duplicados al recargar. Usan progreso y ajustes temporales independientes.

También se comprobaron los 31 WAV: formato, duración, señal no silenciosa, picos por debajo de saturación en cada archivo y continuidad de unión de los bucles. Estas comprobaciones no sustituyen una escucha humana de la mezcla durante partidas.

Para probar: jugar un descenso con sonido, distinguir avisos de cargas y disparos, confirmar un golpe evitado y escuchar el cambio musical en ambos guardianes. Comparar efectos con música, silenciar ambos y comprobar que los avisos visuales siguen claros; desactivar los impactos opcionales y comprobar controles y daño. Revisar especialmente si los avisos destacan entre varios enemigos, si las cifras resultan legibles y si los sonidos se vuelven repetitivos.

El ejecutable Linux se ha compilado y arrancado durante ocho segundos sin excepciones ni errores de audio detectados en el registro, con preferencias temporales independientes. La prueba de arranque no sustituye la escucha de una partida.

## Menú, opciones y guía inicial (punto 7)

El juego sigue usando la misma escena. Tras la presentación inicial, el menú de **El Último Descenso** ofrece Jugar, Opciones, Créditos y Salir. Jugar abre Nueva partida y Continuar. El mundo queda detenido y el personaje no recibe controles mientras se navega por estas pantallas. El menú oculta el HUD de combate.

- **Nueva partida:** si existe guardado, muestra los recuerdos y niveles actuales y pide confirmar la sustitución de moneda, mejoras, historia y desenlace. Cancelar conserva el estado. La escritura se confirma antes de reiniciar la partida; un fallo conserva los datos en memoria y disco y permite reintentar. Los ajustes de audio quedan aparte y se mantienen.
- **Continuar:** está desactivado si no hay guardado. Vuelve a leer los datos y comienza en el Valhalla con sus recuerdos, mejoras y descubrimientos; no recupera un descenso a medias. Después del desenlace se presenta como repetición fuera del epílogo. Si falla la lectura, se conservan los archivos y se ofrecen reintento, opciones y salida.
- **Opciones:** música, efectos, impactos opcionales y consulta de controles y reglas. Se abre desde el menú o la pausa y vuelve a su origen. Controles vuelve a la pantalla desde la que se consultó. Esc realiza el mismo regreso; desde pausa, otro Esc reanuda. Esc en el menú principal no cierra el juego.
- **Volver al menú:** disponible en pausa, derrota y final, además del prólogo y la guía. Desde un descenso pausado requiere confirmar la pérdida del intento; cancelar conserva habitación, enemigos, salud y bendiciones. Confirmar conserva lo permanente y descarta el intento. Desde el Valhalla, derrota y final vuelve directamente. El reencuentro se completa antes de permitir salir al menú desde el final.
- **Salir:** pide confirmación y deja el foco inicial en Cancelar. En el ejecutable cierra la aplicación; en el editor detiene Play. La prueba sustituye el cierre para verificar la confirmación sin detener Unity Test Runner.

Las confirmaciones que sustituyen progreso, abandonan el descenso o cierran el juego enfocan primero Cancelar. El menú principal enfoca Jugar. Al abrir la selección con una partida disponible, Continuar recibe el foco inicial. Las confirmaciones repetidas no repiten la acción.

Tras el prólogo aparece una guía breve de preparación, combate y exploración. Se guarda su lectura y no se repite al continuar. Un guardado anterior conserva sus datos y muestra la guía una vez si aún no tiene ese indicador. La guía siempre puede consultarse mediante **Opciones → Controles y cómo jugar**. Los primeros encuentros y refugios también ofrecen indicaciones contextuales: ataque, esquiva, disparo anunciado y lectura de fragmentos.

### Validación del punto 7

**112 pruebas PlayMode superadas**: las 102 anteriores, ocho pruebas de navegación y dos de persistencia. Se comprueban menú inicial detenido, Continuar desactivado sin progreso, arranque mediante botones reales, regreso desde prólogo, guía única, nueva partida con cancelación y fallo/reintento sin pérdida, sustitución confirmada de progreso conservando audio, abandono cancelado con combate intacto, continuación desde el Valhalla, opciones/controles con retorno a origen, navegación real con Esc, regreso tras derrota y final, salida confirmada una sola vez, datos inválidos preservados y guía compatible con guardados anteriores. Los escenarios existentes entran por el flujo real del menú mediante una ayuda de pruebas. Todos los guardados y ajustes modificados en las pruebas son temporales.

Prueba humana recomendada: arrancar desde el menú, continuar una partida existente, consultar opciones desde menú y combate pausado, entrar y volver de controles, cancelar un abandono y comprobar la sala, confirmar otro y continuar desde el Valhalla. Probar Nueva partida con un guardado de prueba para revisar el aviso de sustitución y el prólogo/guía. Completar derrota y desenlace, y probar la salida en el ejecutable de presentación.

El ejecutable Linux se ha compilado y arrancado durante ocho segundos sin excepciones ni errores detectados en el registro, con preferencias temporales independientes. Esta comprobación de arranque no sustituye la revisión visual y sonora de una partida.

## Preparación de aceptación y presentación (punto 8)

- Pausa automática al perder el foco de la ventana o suspender la aplicación durante juego activo. Volver a la ventana no reanuda por sí solo. Las opciones, lecturas y confirmaciones abiertas permanecen en su pantalla. Usa la misma pausa que Esc y conserva el combate.
- El panel modal completo admite desplazamiento vertical, incluidos los botones. Está limitado al 94 % de la altura y 92 % del ancho disponibles; las acciones no se encogen para forzar su entrada. Se comprueban los últimos botones de menú, opciones, controles, mejoras, bendiciones, pausa y diario con un espacio lógico de 960 × 540. Sigue pendiente revisar visualmente en las pantallas reales y con navegación por teclado.
- `Presentation/PRUEBA_DE_JUEGO.md`: protocolo de primera partida sin ayuda, recorrido hasta desenlace, persistencia y comodidad, ficha por persona, incidencias y criterios de entrega. No contiene resultados humanos inventados. El daño, tiempos, ofertas y economía se mantienen hasta disponer de observaciones.

### Generar una versión de presentación

Con Play detenido: **El Último Descenso → Compilar presentación → Linux / Windows**. Requiere soporte del destino en ese editor; si falta, informa antes de compilar. Los métodos de ejecución por lotes son `ElUltimoDescenso.Editor.PresentationBuilder.BuildLinux` y `ElUltimoDescenso.Editor.PresentationBuilder.BuildWindows`.

Crea una carpeta distinta por plataforma y fecha UTC en `Builds/Presentation/`, excluida del repositorio. Compila únicamente la escena principal, sin modo Development ni laboratorio de combate. Incluye `VERSION.txt` con identificación, la ficha de prueba y todos los datos necesarios del juego. La configuración de compilación del editor y el método anterior `RunSceneBuilder.BuildLinux` del laboratorio se conservan.

Distribuir **toda la carpeta**. Linux usa `ElUltimoDescenso.x86_64`; Windows usa `ElUltimoDescenso.exe`. Cada plataforma requiere su ejecutable y una prueba en el equipo de destino. No cambiar nombre de empresa/producto ni rutas de guardado durante este paso: se conserva la compatibilidad con el progreso existente. Compilar no equivale a aceptar la versión para entregar.

### Validación técnica del punto 8

**114 pruebas PlayMode superadas**: las 112 anteriores y dos nuevas de aceptación. Se verifica pausa por pérdida de foco/suspensión sin reanudación automática, conservación de la sala y salud, respeto de opciones y confirmaciones, y accesibilidad mediante desplazamiento de las acciones finales en ventanas pequeñas. Los escenarios de aceptación de generación ya recorren diez semillas hasta ambos guardianes, y un descenso completo con 340 recuerdos y desenlace; eliminan enemigos mediante ayudas de prueba, por lo que no miden dificultad ni duración humana.

Queda pendiente registrar sesiones reales y resolver sus incidencias antes de declarar cerrado el punto 8.

El candidato Linux se ha compilado sin modo Development y arrancado durante ocho segundos sin excepciones ni errores detectados en el registro, con preferencias temporales independientes. Se ha empaquetado toda la carpeta para distribución. La consulta de soporte de Unity devuelve Linux disponible y Windows no disponible en este editor; la compilación y validación de Windows siguen pendientes en un editor compatible. La prueba de arranque es sin gráficos y no acredita revisión visual ni auditiva.

## Primera entrega · Presentación inicial

Al pulsar Play en la escena principal o arrancar el ejecutable se presenta **EL ÚLTIMO DESCENSO**, un subtítulo y la indicación de continuar por teclado. A los **tres segundos reales**, sin entrada, pasa automáticamente al menú. Cualquier tecla permite omitir la espera. La tecla de omisión no inicia una partida ni confirma otra acción.

Se implementa como el estado `Splash` de la misma escena: mundo detenido, personaje sin controles y HUD de combate oculto. El temporizador usa tiempo independiente de la pausa. No sustituye el prólogo ni la guía. Aparece en cada arranque de la escena; no al volver al menú desde una partida ni al reintentar la lectura del guardado. No escribe progreso. Si al arrancar no se puede leer el guardado ni su copia, al terminar la presentación muestra el error con las opciones de recuperación existentes.

**118 pruebas PlayMode superadas**: las 114 anteriores y cuatro escenarios nuevos de presentación. Verifican título visible y paso automático con tiempo de juego detenido; omisión real por Enter sin iniciar partida y retorno al menú sin repetición; omisión por espacio con progreso conservado y continuación desde el Valhalla; datos dañados preservados y recuperación tras presentación. Las ayudas de otros escenarios omiten la presentación mediante su transición real para mantener el alcance de sus comprobaciones.

Prueba manual: abrir **El Último Descenso → Abrir juego**, pulsar Play y esperar sin tocar teclas hasta el menú; detener Play y repetir omitiendo con Enter o espacio. Usar Continuar para conservar el progreso existente. Volver al menú desde pausa y comprobar que no reaparece la presentación. La entrada Jugar se detalla en el apartado siguiente de primera entrega.

Se ha generado el candidato Linux con esta presentación y comprobado su arranque durante ocho segundos, con preferencias temporales independientes y sin excepciones ni errores detectados en el registro. La comprobación de arranque es sin gráficos y no sustituye la revisión visual en la pantalla de presentación.

## Primera entrega · Créditos

El menú principal incorpora **Créditos**, que abre una pantalla con los cuatro integrantes del GDD, en el mismo orden y con sus nombres completos:

- Pablo Raga Riera.
- Enrique Sopeña Urbano.
- Carlos Cebellán Férriz.
- Iris María Lorente Cutanda.

Se presentan conjuntamente como equipo de desarrollo, sin atribuir funciones exclusivas. **Volver al menú principal** y **Esc** cierran la pantalla; no se reanuda una partida ni se repite la presentación inicial. El mundo permanece detenido, el personaje no recibe controles y se oculta el HUD de combate. La pantalla utiliza el mismo panel desplazable y no modifica progreso ni crea un guardado al abrirse.

**119 pruebas PlayMode superadas**: las 118 anteriores y una comprobación nueva del recorrido completo de créditos. Se verifican el botón real de entrada, los cuatro nombres exactos, el regreso mediante botón y Esc, el acceso al botón final en ventana pequeña, el estado detenido, ausencia de guardado nuevo, conservación de progreso existente y rechazo de apertura desde juego activo.

Prueba manual: Play → presentación → menú → Créditos. Revisar los cuatro nombres y volver con el botón; repetir usando Esc. Para mantener la partida existente, usar después Continuar. La entrada Jugar se detalla en el apartado siguiente.

Se ha compilado el candidato Linux con créditos y comprobado su arranque durante ocho segundos sin excepciones ni errores detectados en el registro, con preferencias temporales independientes. Esta comprobación es sin gráficos y no sustituye revisar visualmente los nombres en la pantalla de presentación.

## Primera entrega · Entrada Jugar

El menú principal muestra **Jugar, Opciones, Créditos y Salir**. Jugar abre la selección de partida, dentro de la misma escena y con el mundo detenido. Ofrece:

- **Nueva partida:** inicia desde cero, con prólogo y guía. Si hay progreso, requiere confirmación antes de sustituirlo; cancelar vuelve a la selección y mantiene los datos. Un fallo al guardar informa en esa pantalla y permite reintentar sin pérdida.
- **Continuar:** desactivado sin guardado; con progreso disponible se enfoca por defecto. Vuelve a leer los datos y entra desde el Valhalla, mostrando prólogo/guía solo si aún corresponden. Conserva recuerdos, mejoras e historia; no recupera un descenso a medias.
- **Volver al menú principal / Esc:** cierra la selección sin iniciar partida, generar recorrido ni crear un guardado.

Las acciones de iniciar/continuar solo se aceptan desde la selección de partida. Abrir Jugar no ejecuta ninguna de ellas ni sustituye progreso. El menú principal enfoca Jugar; la confirmación de nueva partida sigue enfocando Cancelar. La presentación inicial y créditos conservan su recorrido.

**120 pruebas PlayMode superadas**: las 119 anteriores y un nuevo escenario de Jugar. Las comprobaciones existentes se han adaptado al recorrido real de selección. Se verifica presencia literal de Jugar, acceso mediante botones, inicio nuevo y continuación, omisión de presentación sin activar una partida, cancelación y fallo/reintento de sustitución, salida mediante botón y Esc, controles bloqueados, ausencia de escritura al navegar, última acción accesible en ventana pequeña y rechazo de selección desde juego activo. Los guardados de las pruebas son temporales.

Prueba manual final de menús: Play → presentación → Jugar → Nueva partida / Continuar. Volver al menú, abrir Créditos, regresar con Esc y revisar Salir y su cancelación. Con un guardado de prueba, cancelar Nueva partida y comprobar que Continuar mantiene sus mejoras y recuerdos. Los tres cambios de interfaz identificados para la primera entrega están implementados; queda revisar el ejecutable en el equipo de presentación y las pruebas humanas de aceptación del MVP.

Se ha compilado el candidato Linux con la entrada Jugar y comprobado su arranque durante ocho segundos sin excepciones ni errores detectados en el registro, con preferencias temporales independientes. La comprobación es sin gráficos y no sustituye revisar visualmente el menú y el recorrido hasta el primer encuentro.
