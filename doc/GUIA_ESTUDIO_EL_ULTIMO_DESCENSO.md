# El Último Descenso: guía de estudio y defensa del proyecto

**Revisión del código y los recursos locales: 22 de noviembre de 2026. Presentación prevista: martes 24 de noviembre.**

Esta guía explica el proyecto para una persona que conoce lo básico de programación pero no lo ha construido. Relaciona lo que se ve al jugar con los objetos de Unity, los datos del Inspector y las clases que lo hacen funcionar. Incluye cómo reproducir su arquitectura, qué ajustes tienen efecto, qué recursos son provisionales y qué se puede afirmar en una defensa.

**Repositorio analizado:** `/home/enrique-sopena/Documentos/kike/github/proyectos-universidad/EVI-el_ultimo_descenso`.

**Proyecto que debe abrir Unity:** `project/El_Ultimo_descenso`, dentro del repositorio. Las rutas `Assets/…`, `Packages/…` y `ProjectSettings/…` de esta guía parten de esa carpeta. Las rutas `doc/…` parten de la raíz del repositorio.

**Base de la revisión:** commit `f3ef510`, junto con los archivos actuales del directorio de trabajo. Había cambios locales previos en ajustes del proyecto y renderizado; se han tenido en cuenta al leer la configuración. Esta revisión es documental y estática: no se ha vuelto a ejecutar Unity, la batería PlayMode ni una partida humana. Los resultados de ejecuciones anteriores se identifican como información del README, no como pruebas realizadas hoy. No se ha modificado la lógica del juego.

## Cómo estudiar este documento

Si esta noche tienes una hora, lee los capítulos 1–5, las tablas de combate y bendiciones, el capítulo de ajustes y las preguntas de defensa. Después abre Unity y localiza los objetos que se mencionan. Para entenderlo a fondo, sigue el orden completo y utiliza las fichas de clases como consulta. El apéndice de archivos sirve para comprobar que no queda una pieza del repositorio sin ubicar.

No hace falta memorizar identificadores internos de Unity, coordenadas de cada pilar ni los 120 nombres de pruebas. Sí interesa poder explicar **quién decide, qué datos usa, qué objeto modifica y qué sucede después**. Por ejemplo: «Cuando muere el último enemigo, `RoomController` detecta que no queda ninguno vivo, marca la sala como superada, habilita sus recompensas y actualiza las puertas».

## Índice de estudio

1. [Qué juego tenemos realmente](#capitulo-1)
2. [Cómo pensar en Unity para entender este proyecto](#capitulo-2)
3. [Estructura completa del repositorio](#capitulo-3)
4. [Las cuatro escenas y cómo se han construido](#capitulo-4)
5. [Ciclo de partida y coordinación: `RunSession.cs`](#capitulo-5)
6. [Habitaciones, mapa y generación variable](#capitulo-6)
7. [Puertas, cámara y navegación entre habitaciones](#capitulo-7)
8. [Björn: movimiento, orientación y esquiva](#capitulo-8)
9. [Salud y cálculo del ataque de hacha](#capitulo-9)
10. [IA de enemigos y guardianes](#capitulo-10)
11. [Proyectiles y pinchos](#capitulo-11)
12. [Interacciones, moneda y curación](#capitulo-12)
13. [Bendiciones: ofertas, aplicación y sinergias](#capitulo-13)
14. [Mejoras permanentes y guardado](#capitulo-14)
15. [Historia, fragmentos y final](#capitulo-15)
16. [Interfaz: cómo se construye y por qué sigue funcionando en pausa](#capitulo-16)
17. [Recursos visuales: qué existe y cómo se produce](#capitulo-17)
18. [Sonido y efectos: sistema audiovisual completo](#capitulo-18)
19. [Configuración del proyecto y herramientas del editor](#capitulo-19)
20. [Pruebas: qué verifican y cómo explicarlas](#capitulo-20)
21. [Tabla práctica de ajustes: dónde tocar y qué cambia](#capitulo-21)
22. [Cómo reconstruir la arquitectura desde cero](#capitulo-22)
23. [Cinco recorridos explicados de principio a fin](#capitulo-23)
24. [Diferencias entre GDD, implementación y trabajo pendiente](#capitulo-24)
25. [Preguntas probables del profesor y respuestas para practicar](#capitulo-25)
26. [Guion de explicación y repaso para esta noche](#capitulo-26)

[Apéndices: archivos C#, diseños, configuración e inventario](#apendices)


<a id="capitulo-1"></a>

## 1. Qué juego tenemos realmente

El Último Descenso es un **roguelite de acción 2D, cenital, para PC y un jugador**. Controlamos a Björn con teclado y ratón. Combate con un hacha, esquiva ataques anunciados y atraviesa dos regiones de Hel para reunirse con Sigrid. Al morir pierde las bendiciones del intento, pero conserva moneda, mejoras y descubrimientos narrativos.

La relación entre historia y mecánica es el centro de la propuesta: el vínculo con el Valhalla explica por qué Björn puede regresar tras cada derrota. Para quedarse con Sigrid debe derrotar al guardián y **renunciar voluntariamente al retorno**, rompiendo un sello. Ambos siguen muertos y el final expresa una elección compartida, no un rescate de una prisionera ni una resurrección.

### 1.1 Alcance implementado

| Sistema | Qué existe en el repositorio |
|---|---|
| Entrada | Presentación de 3 segundos, menú principal, selección Nueva partida/Continuar, opciones, créditos y salida confirmada |
| Jugador | Movimiento en ocho direcciones, orientación independiente por cursor, golpe en arco, esquiva, salud y protección tras daño |
| Enemigos | Guerrero errante, vigía espectral, acorazado, Custodio del Umbral y Guardián del Vínculo |
| Recorrido | Valhalla y 15 habitaciones regionales por intento; selección de diseños y conexiones variables |
| Combate ambiental | Obstáculos sólidos y pinchos con reposo, aviso y activación |
| Recompensas | Moneda por contacto, tres curaciones y tres elecciones entre cinco bendiciones |
| Progresión | Dos ramas permanentes de cinco niveles: salud y daño |
| Narrativa | Prólogo, guía inicial, tres fragmentos opcionales, inscripción obligatoria, reencuentro y diario |
| Audiovisual | Figuras provisionales, señales con líneas, destellos, números, pulsos, 29 efectos y dos músicas procedurales |
| Persistencia | JSON local de progreso y JSON separado de opciones de audio |
| Herramientas | Generadores de escenas/recursos y compiladores para pruebas y presentación |
| Calidad | 120 casos de prueba declarados en los archivos; protocolo de prueba humana pendiente de cumplimentar |

### 1.2 Qué sigue siendo provisional

El prototipo tiene reglas y recorrido desarrollados, pero el arte jugable sigue siendo geométrico. No hay clips `.anim`, controladores Animator ni sprites de personajes definitivos entre los archivos versionados. Tampoco hay voces, cinemáticas animadas, inventario espacial, multijugador, reasignación de teclas ni lógica de control del personaje con mando.

El GDD incluye ilustraciones de fantasía oscura, pero están en `doc/assets`, fuera de `Assets`: no son los gráficos del ejecutable. El equilibrio de daño, economía y duración necesita observación de partidas humanas. La ficha de aceptación contiene una tabla sin sesiones registradas. Que una prueba automatizada complete el recorrido no demuestra que un jugador pueda hacerlo en un tiempo razonable.

**Frase para defender el estado:** «Tenemos un prototipo funcional del ciclo completo, con combate, progresión, generación y desenlace. Estamos usando recursos visuales provisionales para validar las mecánicas; quedan la producción artística definitiva y la aceptación mediante partidas humanas».

<a id="capitulo-2"></a>

## 2. Cómo pensar en Unity para entender este proyecto

### 2.1 Escena, objeto, componente y recurso

Una **escena** es un conjunto guardado de objetos. Un **GameObject** es un contenedor con nombre y posición; por sí solo no combate ni se dibuja. Sus **componentes** añaden capacidades: `SpriteRenderer` dibuja, `CircleCollider2D` define una forma de colisión, `Health` almacena salud y `PlayerController` interpreta controles.

Un **prefab** es una plantilla reutilizable de un objeto con sus componentes y valores. `Bjorn.prefab` es la plantilla del jugador; los enemigos se instancian desde prefabs al entrar por primera vez en cada habitación. Cambiar un prefab puede afectar a todas sus instancias, salvo las propiedades sobrescritas en una instancia concreta.

Un **ScriptableObject** es un recurso de datos independiente de una escena. Aquí se usa para los doce `RoomLayout` y el banco de audio. Un diseño de sala describe posiciones y tamaños; no ejecuta el combate. Un `MonoBehaviour`, por el contrario, se añade a un GameObject y participa en el ciclo de ejecución.

Una habitación del juego **no equivale a un archivo de escena**. Tampoco existe un archivo C# distinto para cada enemigo: cinco enemigos comparten `EnemyController`, configurado con un tipo y unos valores.

### 2.2 Inspector y serialización: por qué cambiar una cifra en C# puede no bastar

`[SerializeField] float speed = 4.5f;` permite guardar un campo privado en una escena o prefab y editarlo desde el Inspector. El `4.5f` es el valor inicial de código; si el recurso tiene un valor serializado, Unity recupera el del recurso. Cambiar el inicializador no sustituye automáticamente los valores ya guardados.

Por eso esta guía contrasta código y prefabs. Por ejemplo, el daño inicial de `MeleeAttack` en código es 25, pero el prefab del errante guarda 30. El daño real del errante es 30. Además hay dos campos llamados `recovery`: el de `MeleeAttack` regula cuándo puede repetirse un golpe; el de `EnemyController` regula cuánto dura el estado de recuperación de la IA.

`[Min]` y `[Range]` ayudan a editar valores válidos en el Inspector; no sustituyen todas las validaciones de ejecución. `[RequireComponent]` obliga a añadir componentes de los que depende una clase. `sealed` impide heredar de la clase; no impide configurarla en el Inspector.

### 2.3 Funciones que llama Unity

| Función | Papel en este proyecto |
|---|---|
| `Awake` | Buscar componentes del mismo objeto, crear líneas auxiliares e inicializar referencias |
| `OnEnable` | Preparar objetos que se activan: reiniciar margen de llegada, aviso enemigo o reposo de pinchos |
| `Start` | Inicializar la sesión y el guardado; construir la rejilla de navegación del enemigo |
| `Update` | Leer teclado/ratón, actualizar menús, temporizadores de presentación y efectos |
| `FixedUpdate` | Ejecutar movimiento y consultas de combate a intervalos de física |
| `LateUpdate` | Actualizar orientación visual y barra de salud después del resto del frame |
| `OnDisable` | Cancelar ataques, avisos y proyectiles cuando un objeto deja de estar activo |
| `OnDestroy` | Quitar suscripciones a eventos y restablecer estados globales cuando corresponde |

El paso de física configurado es **0,02 s**, equivalente a 50 pasos por segundo de tiempo de juego. `Time.deltaTime`, `Time.fixedDeltaTime` y `Time.time` dependen de la escala temporal. Con `Time.timeScale = 0` el mundo se detiene. `Update` y la interfaz pueden seguir ejecutándose, y `Time.unscaledDeltaTime` sigue avanzando: eso permite que la presentación termine en tres segundos aunque el juego esté parado.

### 2.4 Eventos: comunicar sin juntar todas las responsabilidades

`Health` publica `Changed`, `Damaged`, `Healed`, `DodgeAvoided` y `Died`. Al morir un enemigo, la sala escucha `Died`; los efectos escuchan daño y curación. Así salud no necesita conocer las puertas ni construir la interfaz.

`RoomController.Completed` avisa a `RunSession` de una sala terminada. La sesión actualiza mensajes, música y requisitos de puertas. El operador `?.Invoke()` dispara un evento solo si hay suscriptores. Las desuscripciones en `OnDestroy`/reinicios evitan que una instancia ya descartada siga recibiendo avisos.

<a id="capitulo-3"></a>

## 3. Estructura completa del repositorio

| Ruta | Contenido y motivo |
|---|---|
| `doc/main.tex` | GDD en LaTeX: diseño, historia, planificación, referentes, bocetos y propuestas |
| `doc/README.md` | Notas de la revisión visual v0.8 del GDD |
| `doc/FUENTES_IMAGENES.md` | Procedencia de capturas y conceptos, fechas y prompts |
| `doc/assets` | Imágenes documentales y conceptuales; no se importan al juego |
| `project/El_Ultimo_descenso/Assets/_Game` | Código y recursos propios del prototipo |
| `_Game/Art/Prototype` | Cuadrado, círculo, material y ajustes de UI Toolkit |
| `_Game/Audio` | 31 WAV: 29 efectos y dos bucles musicales |
| `_Game/Data/RoomLayouts` | Doce diseños editables de combate |
| `_Game/Editor` | Herramientas que construyen recursos/escenas y compilan |
| `_Game/Prefabs` | Nueve plantillas: jugador, cinco enemigos, dos proyectiles y curación |
| `_Game/Resources` | Banco de audio cargado por nombre durante la ejecución |
| `_Game/Scenes` | Juego principal y laboratorio de combate |
| `_Game/Scripts` | Lógica de ejecución, organizada por responsabilidad |
| `_Game/Tests/PlayMode` | Pruebas y ayudas para probar las reglas |
| `_Game/Presentation` | Protocolo de aceptación y presentación |
| `Assets/Scenes`, `Assets/Settings` | Escena de ejemplo, plantilla 2D y ajustes de renderizado |
| `Packages` | Dependencias y versiones resueltas |
| `ProjectSettings` | Ajustes compartidos: editor, física, entrada, calidad y compilación |
| `.gitignore` | Evita versionar cachés, compilaciones y ficheros locales regenerables |

Hay **340 archivos versionados** en la revisión: 55 C#, 153 `.meta`, cuatro escenas `.unity`, nueve prefabs, doce layouts dentro de los 42 `.asset`, 31 WAV y el resto de documentos, imágenes y configuración. De los 55 C#, 33 pertenecen a ejecución, cuatro al editor y 18 a pruebas o sus utilidades.

### 3.1 Dependencias que sí hay que entender

La revisión exacta de Unity está en `ProjectSettings/ProjectVersion.txt`: **6000.4.8f1**. El GDD habla de Unity 6.3 LTS, pero para abrir el estado actual hay que tomar como referencia el archivo del proyecto.

`manifest.json` declara, entre otras, **URP 17.4.0**, **Input System 1.19.0** y **Test Framework 1.6.0**. También trae herramientas 2D, Tilemap, animación, Timeline, Visual Scripting e integraciones de IDE. Su presencia no significa que el juego utilice todas: no se encuentra una implementación jugable con Tilemap, Timeline ni Visual Scripting en el código propio.

`packages-lock.json` fija dependencias directas y transitivas resueltas. Al abrir un clon, Unity recupera paquetes a partir de estos archivos. No necesita recibir la carpeta `Library` de otro compañero.

### 3.2 Ensamblados y separación editor/juego/pruebas

- `ElUltimoDescenso.Runtime.asmdef` agrupa la lógica jugable y referencia `Unity.InputSystem`.
- `ElUltimoDescenso.Editor.asmdef` referencia Runtime y se limita a la plataforma Editor. Las operaciones `AssetDatabase`, `PrefabUtility` y construcción de escenas pertenecen aquí.
- `ElUltimoDescenso.Tests.asmdef` referencia Runtime e Input System y habilita ensamblados de pruebas.
- `Scripts/AssemblyInfo.cs` permite que las pruebas accedan a miembros `internal` mediante `InternalsVisibleTo("ElUltimoDescenso.Tests")`. Así pueden probar pasos de proyectiles o transiciones sin exponerlos como API pública general.

### 3.3 `.meta` y Git

Los `.meta` guardan identificadores GUID y ajustes de importación. Una escena referencia un script, sprite o prefab por identificadores, no solo por nombre. Borrar un `.meta` y dejar que Unity lo regenere puede romper referencias aunque el recurso siga teniendo el mismo nombre.

Se comparten `Assets`, `Packages`, `ProjectSettings` y `.meta`. Se excluyen `Library`, `Temp`, `Obj`, `Logs`, `Builds`, proyectos de IDE y salidas LaTeX. Los patrones `**/…` del `.gitignore` son importantes porque Unity está dentro de varias subcarpetas. El repositorio también excluye los PDF compilados: la fuente documental es el `.tex`, junto con las imágenes.

<a id="capitulo-4"></a>

## 4. Las cuatro escenas y cómo se han construido

### 4.1 `RunPrototype.unity`: la escena principal

Ruta: `Assets/_Game/Scenes/RunPrototype.unity`.

Contiene una cámara, Björn, el objeto **Ciclo de partida**, la **Interfaz provisional** y dieciséis objetos raíz de habitación. La escena guarda 385 GameObjects explícitos, además de objetos procedentes de instancias de prefab. Esta cifra describe el archivo serializado, no el número de enemigos que se ven simultáneamente.

| Objeto | Componentes o contenido esencial |
|---|---|
| `Main Camera` | Cámara ortográfica, etiqueta `MainCamera`, posición Z = −10 y `AudioListener` |
| `Bjorn` | Instancia de `Bjorn.prefab`, situada inicialmente en (−5, 0) |
| `Ciclo de partida` | `RunSession` con referencia al jugador y array ordenado de salas; `RunGenerator` con layouts y prefabs básicos |
| `Interfaz provisional` | `UIDocument` con `RunPanelSettings`, más `RunHud` enlazado a la sesión |
| `Valhalla` y demás habitaciones | Suelo, paredes, portales, `RoomController` y recursos específicos |

Solo la habitación actual está activa. Las habitaciones comparten el mismo espacio de coordenadas: cambiar de sala desactiva una raíz y activa otra. El jugador y la cámara permanecen. No hay un mapa continuo enorme por el que se desplace la cámara ni una carga de archivo `.unity` por puerta.

Los menús se dibujan como interfaz de esta misma escena. La presentación, prólogo y final también son **estados**, no escenas Unity adicionales.

### 4.2 Construcción mediante `RunSceneBuilder`

La herramienta `RunSceneBuilder` crea o actualiza la escena desde código de editor. `Create()` carga los recursos básicos, abre una escena vacía, crea cámara, jugador, habitaciones y UI, guarda el resultado y llama a la actualización del juego principal. Si el archivo ya existe, evita recrearlo por esa entrada.

`UpgradeMainGame()` y `ConfigureGeneratedRun()` reorganizan una escena existente: preparan las dieciséis salas, sus puertas, recompensas, referencias al generador y layouts. Esto explica por qué hay geometría y referencias guardadas que no se construyen manualmente cada vez que se pulsa Play.

Hay dos momentos diferentes:

1. **Edición:** las herramientas generan y guardan prefabs, escenas y assets; esos archivos se versionan.
2. **Ejecución:** `RunSession`, `RunGenerator` y `RoomController` construyen la distribución concreta del intento e instancian enemigos cuando corresponde.

Los builders no sustituyen la inspección de los archivos existentes. Varias funciones crean un prefab solo si no existe; editar el código de creación no actualiza automáticamente ese prefab guardado. `CreateLayouts()`, en cambio, rellena los datos de los assets cuando se ejecuta la actualización. Conviene entender esa diferencia antes de usar herramientas de regeneración sobre trabajo manual.

### 4.3 `CombatPrototype.unity`: laboratorio aislado

Ruta: `Assets/_Game/Scenes/CombatPrototype.unity`.

Conserva una sala de 18 × 10, cuatro paredes, dos pilares, Björn y un guerrero errante. Permite estudiar movimiento, colisiones, daño, avisos y derrota sin recorrer el roguelite. `CombatPrototype` ofrece una interfaz inmediata mediante `OnGUI`, pausa con Esc y reinicio con **R** que recarga esta escena.

No contiene el ciclo de economía, mapa y narrativa de `RunSession`. Es una herramienta de desarrollo, no una región adicional. La cámara está guardada con tamaño ortográfico 6,7, pero `CombatPrototype.Update()` lo ajusta durante el juego a `max(7.4, 10/aspect)`. Es otro ejemplo de un valor del archivo que puede cambiar al ejecutar.

`PrototypeSceneBuilder` creó las figuras de base, los dos primeros prefabs y esta escena. Sus métodos de captura y compilación son utilidades de prueba.

### 4.4 `SampleScene.unity` y `URP2DSceneTemplate.unity`

`Assets/Scenes/SampleScene.unity` es la escena de ejemplo de la plantilla 2D. `Assets/Settings/Scenes/URP2DSceneTemplate.unity` es una plantilla de escena con cámara y luz global 2D. No contienen el recorrido ni la lógica principal.

`Assets/Settings/Lit2DSceneTemplate.scenetemplate` referencia la plantilla. Conservar estos archivos no añade otra mecánica ni otro nivel.

### 4.5 Qué escenas entran al compilar

`EditorBuildSettings.asset` tiene habilitadas, en este orden, `RunPrototype` y `CombatPrototype`. Sin embargo, **`PresentationBuilder` pasa su propia lista con solo `RunPrototype`** al compilar la presentación. Por ello, que el laboratorio figure en Build Settings no significa que se distribuya en el candidato de presentación generado con esa herramienta.

<a id="capitulo-5"></a>

## 5. Ciclo de partida y coordinación: `RunSession.cs`

Esta clase es la coordinadora principal. Conoce el jugador, las habitaciones, el progreso, las bendiciones y la pantalla actual. No resuelve directamente todas las colisiones ni dibuja todos los botones: delega combate, salas, persistencia y UI en otras clases.

### 5.1 Arranque

`Start()` garantiza que existe `GameFeedback`, recupera `Health` y `MeleeAttack`, escucha muerte del jugador y finalización de salas, y llama a `InitializeProgress()`.

La inicialización lee el guardado, prepara el Valhalla y deja como destino el menú principal. Si no puede recuperar el progreso, prepara `StorageError`. Después se muestra `Splash`; guarda cuál era la pantalla de destino para llegar a ella tras tres segundos reales o una tecla. La función devuelve el control inmediatamente al omitir la presentación, para que esa misma tecla no confirme otra acción.

**Abrir el menú no crea por sí solo una partida guardada.** Una partida nueva sí llama a `Progress.Reset()` y guarda el estado inicial antes de comenzar.

### 5.2 Modos de ejecución

`RunMode` tiene 23 estados. Todos salvo `Playing` detienen el mundo y bloquean controles del personaje.

| Familia | Estados |
|---|---|
| Entrada | `Splash`, `MainMenu`, `PlayMenu`, `Credits` |
| Partida | `Playing`, `Paused`, `Upgrades`, `Blessing` |
| Ayuda | `Controls`, `Onboarding`, `FeedbackSettings`, `Journal` |
| Historia | `Introduction`, `Memory`, `Narrative`, `Reunion`, `Victory` |
| Derrota | `Defeat` |
| Confirmaciones | `ConfirmReturn`, `ConfirmNewGame`, `ConfirmMainMenu`, `ConfirmQuit` |
| Error | `StorageError` |

`SetMode()` cambia el estado, asigna `Time.timeScale`, activa/desactiva los controles, exige soltar el ataque y actualiza el contexto de audio. `IsFrontEnd` permite que el HUD oculte información de combate en menús y otras pantallas de entrada.

La UI llama a métodos concretos de la sesión; estos comprueban si la acción es válida en el modo actual. Por ejemplo, no se compra daño desde un combate ni se rompe el sello desde una pantalla de opciones. Es una defensa adicional a desactivar botones.

### 5.3 Comenzar y continuar

`OpenPlayMenu()` abre la selección desde el menú principal. `ContinueFromMenu()` exige que exista progreso, vuelve a leerlo y llama a `PreparePlay()`. Siempre empieza en el Valhalla; no restaura la habitación que estaba a medias.

`RequestNewGame()` pide confirmación si ya existe guardado. `StartFreshGame()` guarda un progreso vacío antes de reiniciar. Si la escritura falla, se mantiene la partida previa y se permite reintentar. Los ajustes de audio están en otro archivo y no se borran.

`PreparePlay()` ofrece el prólogo si no se había confirmado; después, la guía inicial si no se había leído. Ambas lecturas se guardan al confirmar. No basta con haber abierto su pantalla para marcarlas como vistas.

### 5.4 Iniciar un descenso y cambiar de habitación

`BeginDescent()` borra bendiciones, prepara el generador aleatorio de ofertas, reinicia las habitaciones del intento anterior, genera el plan y entra en la primera sala. Las semillas de distribución y bendiciones se pueden fijar desde pruebas; en juego normal se eligen con `UnityEngine.Random`.

`ChangeRoom()` sigue este orden conceptual:

1. Limpia números, pulsos y sonidos residuales de la sala anterior.
2. Desactiva su raíz y activa la de destino.
3. Recoloca al jugador dentro del portal recíproco, **2,45 unidades hacia el interior**.
4. Reinicia movimiento, esquiva, ataque y ecos pendientes del jugador.
5. Sincroniza las posiciones con Physics2D y llama a `RoomController.Enter()`.
6. Muestra la indicación contextual y vuelve a `Playing`.

El margen de entrada evita reaparecer sobre el umbral y volver inmediatamente por la misma puerta. Cambiar de sala no cura al jugador. La habitación anterior conserva su estado mientras dura el intento.

### 5.5 Derrota, abandono y regreso

La muerte activa `Defeat`, elimina bendiciones y detiene la acción. Al confirmar el regreso, `ReturnToBase()` reinicia salas, restaura salud permanente completa, reaplica el daño permanente y vuelve al Valhalla. Los colliders del jugador vuelven a habilitarse mediante `Health.RestoreFull()`.

Abandonar un descenso requiere confirmación. Cancelar conserva plan, sala, salud, enemigos y bendiciones. Confirmar descarta el intento y conserva lo ya guardado. Volver al menú desde el Valhalla no necesita la misma confirmación de abandono de combate.

Perder el foco o suspender la aplicación llama a la pausa si se estaba jugando. Recuperar el foco no reanuda automáticamente. Si había un diálogo abierto, no lo sustituye por otra pantalla.

### 5.6 Métodos que conviene saber localizar

| Métodos | Responsabilidad |
|---|---|
| `NearestInteraction`, `InteractNearest` | Seleccionar el punto interactivo disponible más cercano dentro de 1,8 unidades |
| `UseDoor`, `ChangeRoom` | Validar puerta, destino y distancia; trasladar al jugador |
| `ClearedEncounters`, `LocationLabel`, `RouteOverview` | Presentar progreso regional y recorrido en pausa |
| `CollectMemories`, `CollectHealing` | Validar recogida, guardar moneda o curar |
| `OpenUpgrades`, `BuyVitality`, `BuyDamage` | Abrir tienda y aplicar una compra persistida |
| `OpenBlessing`, `ChooseBlessing`, `ClearBlessings` | Mantener elecciones y efectos temporales |
| `OpenMemory`, `AcknowledgeMemory` | Leer y registrar un fragmento opcional |
| `OpenNarrative`, `AcknowledgeNarrative` | Confirmar la inscripción obligatoria |
| `BreakSeal`, `ShowVictory` | Registrar desenlace, mostrar reencuentro y final |
| `RequestQuit`, `ConfirmQuit` | Confirmar cierre una vez; salir del ejecutable o detener Play en editor |

<a id="capitulo-6"></a>

## 6. Habitaciones, mapa y generación variable

### 6.1 Tres conceptos que no hay que confundir

**Identidad lógica:** la sala 1 es el primer encuentro, la 4 el Custodio, la 12 el refugio del Umbral. Determina recompensas, papel en el ritmo y requisitos.

**Diseño físico:** un `RoomLayout` decide dónde hay obstáculos, pinchos y puntos de aparición. La sala lógica 3 puede recibir diferentes diseños entre intentos.

**Conexiones:** `RunPlan.Links` decide qué portal de una sala lleva a qué otra. Puede haber una secuencia lineal o una bifurcación. Los portales no se deducen por proximidad física: todas las habitaciones se alternan en el mismo espacio.

### 6.2 Las dieciséis identidades de habitación

| ID | Papel real | Enemigos previstos | Moneda | Recursos especiales |
|---:|---|---|---:|---|
| 0 | Valhalla | Ninguno | No entrega | Altar permanente; salida para comenzar |
| 1 | Introducción al errante | Un errante | 15 | Primera bendición tras vencer |
| 2 | Introducción al vigía | Un vigía | 15 | Aviso contextual del disparo |
| 3 | Encuentro mixto del Umbral | Errante + vigía | 20 | Diseño variable |
| 4 | Arena del Custodio | Custodio | 50 | Curación, segunda bendición, fragmento `Promise` |
| 5 | Introducción al acorazado | Un acorazado | 25 | Diseño de Profundidades sin pinchos |
| 6 | Encuentro de Profundidades | Errante + vigía | 25 | Dos pinchos según diseño |
| 7 | Encuentro de Profundidades | Acorazado + vigía | 25 | Dos pinchos según diseño |
| 8 | Inscripción del vínculo | Ninguno | 0 | Lectura obligatoria antes del jefe final |
| 9 | Arena final | Guardián del Vínculo | 75 | Sello disponible al vencer |
| 10 | Encuentro variable del Umbral | Dos errantes o errante + vigía | 20 | Diseño variable |
| 11 | Cierre de combates del Umbral | Dos errantes + vigía | 20 | Acceso al Custodio condicionado a cinco encuentros |
| 12 | Refugio del Umbral | Ninguno | 0 | Curación y fragmento `Hearth` |
| 13 | Encuentro de Profundidades | Acorazado + errante o vigía | 25 | Dos pinchos según diseño |
| 14 | Cierre de combates de Profundidades | Acorazado + vigía + errante | 25 | Acceso a inscripción condicionado a cinco encuentros |
| 15 | Refugio de Profundidades | Ninguno | 0 | Curación, tercera bendición y fragmento `Choice` |

Los ID no son el orden en que se atraviesa todo. Los grupos regionales se fijan en `RunPlan.UmbralCombats = {1,2,3,10,11}` y `DepthsCombats = {5,6,7,13,14}`.

En el archivo de escena quedan nombres históricos como «Sala 6/3» e incluso nombres de Profundidades para objetos que ahora cumplen una función en Umbral. `RoomController.Configure()` cambia el nombre mostrado durante el intento según el layout. Para explicar el recorrido, usar esta tabla y el HUD en ejecución, no interpretar literalmente esos nombres antiguos del Hierarchy.

### 6.3 `RunPlan.cs`: generar el plan sin construir objetos Unity

`RunPlan` es una clase de datos y lógica que usa `System.Random(seed)`. Generar con la misma semilla reproduce las decisiones del plan dentro del mismo entorno. Facilita pruebas reproducibles.

`Assign()` crea una bolsa con seis índices por región, extrae cinco sin reemplazo y los asigna a sus cinco combates. Así no se repite diseño dentro de una región durante ese intento y siempre queda uno sin usar. No inventa nuevas formas de habitación desde cero: combina piezas diseñadas previamente.

También fija las composiciones introductorias y finales, y permite dos variantes en los encuentros 10 y 13. La variedad cambia las amenazas, pero conserva cuántos enemigos tiene cada tramo.

`Connect()` añade dos enlaces: de origen a destino y de destino a origen por el lado opuesto. Las direcciones son `West`, `East`, `North` y `South`. Esto evita puertas de ida sin portal de vuelta.

`Middle()` puede intercambiar el orden de dos encuentros y producir:

- Una secuencia lineal, con probabilidad de una entre tres en esa decisión.
- Una bifurcación que se reúne después, usando una salida horizontal y otra vertical.

La rama permite elegir el orden, pero **no saltarse los combates necesarios para el jefe**. Los requisitos regionales se comprueban aparte.

```mermaid
flowchart TD
    A["Inicio del tramo"] --> B["Encuentro de una rama"]
    A --> C["Encuentro de la otra rama"]
    B --> D["Sala de reunión"]
    C --> D
    D --> E["Acceso con requisitos"]
```

Esquema ilustrativo de una bifurcación, no captura de una semilla concreta. En Umbral el tramo intermedio empieza tras el refugio 12 y se reúne en el combate 11; en Profundidades empieza en 5 y se reúne en el refugio 15. Tras este segundo refugio quedan 13 y 14, para que la tercera bendición se use antes del jefe.

### 6.4 `RunGenerator.cs`: aplicar el plan al mundo

`Build(session, seed)` crea el `RunPlan`, recorre sus asignaciones y llama a `Configure()` de cada sala de combate con el layout y los prefabs que correspondan. Su lista `layouts` debe tener los doce assets en el orden esperado: seis de Umbral y seis de Profundidades.

Después desconecta los portales existentes con destino −1 y conecta solo los indicados en el plan. Los portales sin enlace quedan cerrados. Al enlazar hacia sala 4 añade como requisitos los cinco combates de Umbral; hacia sala 8, los cinco de Profundidades. Finalmente refresca puertas.

El generador no cambia la narrativa ni decide si se ha comprado una mejora. Su tarea es materializar la configuración espacial y las conexiones del intento.

### 6.5 `RoomLayout.cs`: datos editables

`RoomLayout : ScriptableObject` guarda `title`, `region`, `obstacles`, `traps` y `spawnPoints`. Cada `RoomObstacle` es una estructura serializable con posición y tamaño de rectángulo.

| Asset | Región | Idea de distribución |
|---|---|---|
| `Layout00` · Patio partido | Umbral | Dos obstáculos altos en diagonales opuestas |
| `Layout01` · Columnata | Umbral | Cuatro columnas, arriba y abajo |
| `Layout02` · Muros quebrados | Umbral | Dos muros horizontales cortos y opuestos |
| `Layout03` · Dos bastiones | Umbral | Dos bloques grandes en diagonales opuestas |
| `Layout04` · Patio de esquinas | Umbral | Dos piezas horizontales y dos apoyos pequeños |
| `Layout05` · Paso abierto | Umbral | Dos piezas estrechas y altas desplazadas |
| `Layout06` · Bastiones de Hel | Profundidades | Dos bloques diagonales y dos zonas de pinchos |
| `Layout07` · Columnas heladas | Profundidades | Cuatro columnas pequeñas y dos trampas |
| `Layout08` · Corredores rotos | Profundidades | Dos segmentos de muro y trampas en extremos opuestos |
| `Layout09` · Piedras escalonadas | Profundidades | Dos obstáculos escalonados y dos trampas |
| `Layout10` · Cruce de pinchos | Profundidades | Cuatro bloques con pinchos en bandas superior e inferior |
| `Layout11` · Pasos enfrentados | Profundidades | Dos bloques altos opuestos y trampas en esquinas libres |

Cada asset tiene tres puntos de aparición. Los diseños pares usan (5; 2,8), (5; −2,8), (4, 0); los impares invierten los dos primeros y usan (−4, 0) como tercero. Si el encuentro tiene un solo enemigo, `Configure()` usa directamente **(4, 0)**. Los dos puntos de trampa de cada diseño de Profundidades se describen con exactitud en el apéndice técnico.

**17 diseños funcionales más Valhalla** significa: doce diseños de combate disponibles + dos refugios + dos arenas + una sala narrativa. No hay 18 archivos `.unity`. En una partida se usan diez de los doce layouts de combate: diez combates + dos refugios + dos jefes + inscripción = quince salas regionales; sumando Valhalla, dieciséis.

### 6.6 `RoomController.cs`: estado local y construcción

`Configure()` aplica color regional al suelo, actualiza el nombre mostrado, guarda la composición y crea una raíz **Distribución del intento**. Dentro coloca rectángulos con `BoxCollider2D`, puntos de aparición y, cuando corresponde, pinchos. Los pinchos usan una placa de 2,2 × 1,2 y tres pequeñas marcas romboidales; no necesitan un prefab propio.

`Enter()` instancia enemigos solo en la primera visita del intento. Cada enemigo recibe objetivo y referencia a la sala, y la sala escucha su muerte. Si no hay enemigos, el espacio queda despejado desde esa entrada. También enlaza recogibles y trampas a la sesión/jugador y crea la marca narrativa si es una sala con fragmento.

Los campos `IsCleared`, `RewardClaimed`, `HealingClaimed`, `BlessingClaimed`, `NarrativeAcknowledged` y `WasEntered` evitan repetir contenido. Al volver, los enemigos muertos no reviven y los objetos consumidos no aparecen otra vez.

`CheckCompleted()` comprueba si queda algún enemigo vivo. Solo cuando muere el último marca la sala como superada, limpia proyectiles enemigos, refresca recursos y emite `Completed`. Las puertas no se abren porque el jugador se acerque ni por acabar un temporizador.

`ResetForAttempt()` elimina enemigos y geometría generada, limpia ofertas y banderas. El siguiente descenso vuelve a configurar esa identidad de sala. La marca de historia puede reutilizarse; no se necesita acumular una nueva copia cada intento.

### 6.7 Ritmo de combate compartido

La sala reserva **0,8 s desde su activación antes de permitir el primer aviso de ataque**. Los enemigos pueden moverse durante ese margen: no es invulnerabilidad del jugador ni congelación de toda la IA.

`TryBeginAttackWarning()` exige **0,35 s entre comienzos de aviso**. No es un sistema de turnos: un segundo enemigo puede preparar mientras el primero aún lo hace, y pueden coincidir amenazas. Se escalonan sus inicios para que se puedan leer.

La pausa congela estos relojes. Reactivar una sala reinicia el margen y la preparación de enemigos; no hace aparecer un ataque con su aviso ya caducado.

<a id="capitulo-7"></a>

## 7. Puertas, cámara y navegación entre habitaciones

### 7.1 Geometría de la sala

El suelo ocupa **18 × 10 unidades**, centrado en (0, 0). Las paredes laterales están en X = ±9,25; las horizontales en Y = ±5,25. Se dividen para dejar huecos de puerta. Detrás del portal hay un límite de seguridad para evitar salir del escenario antes de procesar la transición.

Valhalla tiene una única salida al este. El resto dispone de cuatro portales físicos candidatos, pero el plan solo habilita los conectados. Un portal sin conexión funciona como pared. Las salas no requieren cuatro vecinos.

### 7.2 `RoomDoor.cs`

Hereda de `InteractionPoint`. Guarda dueño, lado, destino, barrera y panel visual. Además recibe el destino lógico y las salas requisito mediante `Connect()`.

Una puerta abre si la sala permite salir, tiene destino válido y no quedan requisitos. En la sala narrativa todas sus puertas permanecen bloqueadas hasta confirmar la inscripción. La señal muestra si faltan combates, si hay que leer, si la sala está en combate o a dónde conduce la salida.

`SetOpen()` desactiva el `BoxCollider2D` de barrera y cambia la placa: pasa de panel alto a umbral bajo. Así hay una diferencia de forma además del color. Las puertas abiertas son verdosas; cerradas, rojizas; los puertos sin enlace usan el tono del muro.

Se puede usar E cerca del portal o cruzarlo. `HasCrossed()` calcula si el jugador está dentro del ancho útil (menos de 1,25 unidades respecto al eje lateral) y ha llegado al umbral (proyección hacia fuera ≥ −0,3). La sesión valida también que sea una puerta de la habitación actual y que esté a distancia de interacción.

### 7.3 Cámara fija y adaptación de proporciones

La cámara es ortográfica: no usa perspectiva, y el tamaño aparente no depende de distancia Z como en una cámara 3D. `RunSession.Update()` asigna:

```csharp
orthographicSize = Mathf.Max(7.8f, 10.4f / aspect);
```

`orthographicSize` es la mitad de la altura visible. Mantener al menos 7,8 y compensar pantallas estrechas permite encuadrar sala y márgenes de interfaz. No es una cámara que siga al personaje ni hay Cinemachine en la lógica propia.

### 7.4 Dos navegaciones distintas

`RunPlan` conecta **habitaciones**. `RoomNavigation` ayuda a un enemigo a rodear obstáculos **dentro de una habitación**. Son problemas diferentes.

`RoomNavigation` construye una rejilla de **29 × 15 = 435 celdas**, separación 0,6 y esquina inferior izquierda (−8,4; −4,2). Consulta círculos de radio 0,43 para marcar celdas bloqueadas por geometría sólida. Ignora triggers y actores con `Health`.

`FindPath(from, to)` busca la celda abierta más cercana a cada extremo y utiliza **BFS, búsqueda en anchura**, con una cola y cuatro vecinos por celda. Guarda predecesores y reconstruye el camino en orden. No es A*, no usa heurística, NavMesh ni un sistema de aprendizaje automático. En esta rejilla pequeña y con coste uniforme, BFS es una solución sencilla.

El enemigo primero intenta ir directamente si su barrido circular no detecta paredes. Solo solicita camino si existe obstáculo, y lo recalcula como máximo cada 0,4 s. Avanza por puntos hasta quedar a menos de 0,15 de cada uno.

La rejilla está acoplada al tamaño del prototipo. Si se cambia la sala, hay que revisar límites, celdas, radio de seguridad y puntos de aparición. Los actores no forman parte del mapa fijo: las colisiones inmediatas las resuelve `ActorMotor`.

<a id="capitulo-8"></a>

## 8. Björn: movimiento, orientación y esquiva

### 8.1 Componentes de `Bjorn.prefab`

| Componente | Función |
|---|---|
| `Transform` | Posición, rotación y escala |
| `SpriteRenderer` | Círculo dorado provisional, orden de dibujo 5 |
| `Rigidbody2D` | Cuerpo cinemático, sin gravedad aplicada y con rotación bloqueada |
| `CircleCollider2D` | Volumen de colisión, radio 0,38 |
| `Health` | Facción Player, 100 de salud inicial y 0,45 s de protección tras daño |
| `ActorMotor` | Desplazamiento con barrido de la forma y deslizamiento sobre paredes |
| `MeleeAttack` | Hacha: alcance, arco, daño y tiempos |
| `PlayerController` | Lectura de teclado/ratón y coordinación entre moverse, golpear y esquivar |
| `ActorFeedback` | Indicador de orientación, barra de salud, colores y notificación audiovisual |

El `Rigidbody2D` cinemático permite controlar el movimiento explícitamente. No se impulsa al jugador con fuerzas físicas. Aunque la gravedad global 2D del proyecto sea −9,81, los actores se configuran para no caer; la acción ocurre en el plano XY.

### 8.2 `PlayerController.cs`: interpretar la intención

`Update()` lee directamente `Keyboard.current` y `Mouse.current` del nuevo Input System. WASD construye un vector con componentes −1, 0 o 1. Después se normaliza: una diagonal como (1,1) pasa a longitud 1, evitando que moverse en diagonal sea aproximadamente un 41 % más rápido.

El cursor se transforma de coordenadas de pantalla a mundo con `ScreenToWorldPoint`. La diferencia entre cursor y jugador define `aim`, normalizada. El personaje puede moverse hacia un lado y atacar hacia otro. No necesita rotar todo su GameObject para apuntar: los sistemas usan el vector de dirección.

Mantener clic izquierdo intenta atacar repetidamente; `MeleeAttack.IsReady` decide cuándo acepta otro golpe. No hay que hacer clic por cada ataque. Una solicitud de esquiva del frame tiene prioridad para que no se inicie un ataque simultáneo que la bloquee.

`FixedUpdate()` ejecuta el desplazamiento. Con ataque activo se multiplica velocidad por 0,55. Al terminar su fase activa, se puede volver a mover a velocidad normal aunque el arma siga en recuperación para el siguiente golpe.

### 8.3 Parámetros del jugador y qué significan

| Campo | Valor | Interpretación |
|---|---:|---|
| `speed` | 4,5 | Unidades de desplazamiento normal por segundo |
| `dodgeSpeed` | 12 | Velocidad durante la esquiva |
| `dodgeDuration` | 0,24 s | Duración del desplazamiento de esquiva |
| `invulnerableDuration` | 0,15 s | Protección inicial de esa esquiva |
| `dodgeRecovery` | 0,65 s | Espera al terminar antes de aceptar otra |
| `attackMoveMultiplier` | 0,55 | Movimiento al 55 % mientras el golpe está activo |

Una esquiva completa sin obstáculos desplaza aproximadamente **12 × 0,24 = 2,88 unidades**. Durante unos 0,15 s iniciales evita daño; los últimos 0,09 s ya no son invulnerables. La discretización de física puede hacer que una transición se observe en el siguiente paso de 0,02 s.

Sin Paso del cuervo, el tiempo aproximado entre comienzos de esquiva es 0,24 + 0,65 = **0,89 s**. Con Paso es 0,24 + 0,39 = **0,63 s**. La interfaz `DodgeCooldown` incluye el tiempo restante de movimiento más la recuperación cuando corresponda.

La dirección se fija al iniciar: usa movimiento si se está pulsando WASD y, si se está quieto, el apuntado. No va girando tras el cursor durante el desplazamiento. No se acepta esquiva si ya hay una, queda recuperación o el ataque está en fase activa.

### 8.4 `ActorMotor.cs`: por qué no atraviesa paredes

Mover rápidamente un objeto asignando su destino puede saltarse un muro fino entre dos posiciones. `ActorMotor.Move()` realiza un **barrido del collider**, `shape.Cast`, a lo largo del desplazamiento antes de aceptarlo. Busca el impacto sólido más cercano y deja una separación de seguridad `Skin = 0,025`.

Para movimiento normal considera paredes y actores vivos. Para una esquiva se llama con `passThroughActors = true`: ignora los actores, pero sigue detectando paredes. Esto no equivale a desactivar todas las colisiones.

Cuando choca oblicuamente, elimina la componente de desplazamiento que apunta contra la normal del muro y realiza un segundo barrido con la componente tangencial. Así desliza por la pared en vez de detenerse por completo. Las cargas enemigas desactivan este segundo deslizamiento para mantener una trayectoria recta.

Si una esquiva termina solapada con otro actor, una excepción permite separarse de él. Sin esa condición podría producirse un bloqueo al intentar salir de un solapamiento.

**Explicación oral:** «El motor comprueba el trayecto del collider antes de moverlo; la esquiva ignora cuerpos de actores, pero conserva la prueba contra geometría. Después proyecta el movimiento restante sobre la pared para deslizar».

### 8.5 Evitar ataques por un clic de interfaz

`SuppressAttackUntilRelease()` exige soltar el botón antes de reanudar ataques. `RunSession.SetMode()` y `ResetMotion()` lo usan al cerrar un menú o cambiar de sala. Así el clic que elige una bendición no se convierte en un golpe al recuperar el control.

`ResetMotion(position)` limpia movimiento, esquiva, recuperación y ataques, actualiza tanto `Transform` como `Rigidbody2D` y deja velocidad lineal a cero. Actualizar ambos es importante porque las interacciones pueden consultarse antes del siguiente paso de física.

<a id="capitulo-9"></a>

## 9. Salud y cálculo del ataque de hacha

### 9.1 `Health.cs`: única fuente del estado de salud

Guarda facción, máximo permanente/base, bonus temporal, salud actual y plazo de protección. `Maximum` suma base y bonus temporal; `Current` nunca debería superar ese máximo ni bajar de cero mediante los métodos proporcionados.

`TakeDamage(amount)` rechaza cantidades no positivas, objetivos muertos y objetivos protegidos. Si protege una esquiva emite `DodgeAvoided`, pero no reduce salud. Si acepta el daño, resta hasta cero, fija la protección posterior y publica eventos. Al morir deshabilita colliders y publica `Died` una sola vez.

El daño notificado es el realmente perdido. Si quedan 10 puntos y llega un golpe de 40, el número mostrado es −10. No se reporta −40 como pérdida efectiva.

`Heal(amount)` solo cura vivos con salud incompleta y cantidad positiva. Devuelve lo realmente restaurado, conserva la protección tras impacto y no revive. `RestoreFull(maximumHealth)` es un reinicio explícito: cambia el máximo base, elimina bonus temporal, llena salud, limpia protección e invulnerabilidad y reactiva colliders.

`SetTemporaryMaximumBonus(30)` aumenta el máximo y suma únicamente los 30 nuevos a la salud actual. Reaplicarlo sin cambio no cura otros 30. Al quitar el bonus recorta la salud si excede el máximo normal; no resta automáticamente 30 a cualquier salud actual. Por ejemplo, 70/130 pasa a 70/100, y 120/130 pasa a 100/100.

### 9.2 `MeleeAttack.cs`: parámetros del hacha de Björn

| Campo | Valor real del prefab | Efecto |
|---|---:|---|
| `damage` | 25 | Daño base antes de mejoras y Filo |
| `reach` | 1,65 | Radio para buscar objetivos |
| `arc` | 110° | Apertura total: 55° a cada lado del apuntado |
| `duration` | 0,18 s | Tiempo que el golpe se considera activo y se muestra |
| `recovery` | 0,25 s | Espera adicional antes de otro golpe |

Un ciclo del arma es aproximadamente **0,43 s**. El daño se resuelve **una vez al aceptar `TryAttack()`**, no en cada frame durante esos 0,18 s y no al pasar una animación por un collider. El sector visible comunica el alcance del ataque; no es el sistema que aplica daño por contacto.

### 9.3 Cómo decide a quién golpea

`Resolve(origin, direction, radius, angle, amount, source, applyFrost)`:

1. Consulta colliders en un círculo con `Physics2D.OverlapCircleAll`.
2. Busca `Health` en el objeto o sus padres.
3. Descarta emisor y aliados; una facción Enemy no daña Enemy.
4. Usa `HashSet<Health>` para no golpear varias veces a un actor con varios colliders.
5. Calcula el ángulo entre apuntado y vector al objetivo. Exige que esté dentro de la mitad de la apertura.
6. Comprueba línea de visión con `LinecastAll`; cualquier sólido sin `Health` bloquea el golpe.
7. Llama a `TakeDamage`; solo si se acepta aplica Escarcha cuando corresponda.

El filtro angular se calcula hacia la posición del actor, mientras la consulta inicial detecta sus colliders. No es una simulación detallada del filo físico de un hacha. Permite acertar a varios enemigos si cumplen todos los filtros.

### 9.4 Daño base, permanente y temporal

La propiedad es:

```text
Damage = damage + PermanentBonusDamage + BonusDamage
```

- Base de Björn: 25.
- Permanente: 5 por nivel de hacha, hasta +25.
- Temporal de Filo: +15 si se tiene.

Ejemplo: nivel 1 de daño y Filo → **25 + 5 + 15 = 45**. Al morir desaparece Filo y quedan 30. No se pierde la compra porque el bonus permanente y el temporal estén separados.

Enemigos y Björn comparten `MeleeAttack`, pero sus prefabs guardan daños, alcances y arcos distintos.

### 9.5 El eco no es otro ataque completo del jugador

Cuando está activado Eco, `TryAttack()` guarda una estructura `PendingEcho` con origen, dirección, radio, ángulo, daño y Escarcha de ese momento. Programa su resolución para 0,55 s después.

El eco ejecuta `Resolve()` con esa instantánea, no vuelve a llamar a `TryAttack()`. Por eso no genera otro eco, no sigue la posición del jugador y puede alcanzar a un enemigo que entre después en el área original. También puede fallar si el enemigo se aparta o aparece una pared que impida visión.

`ceil(Damage × 0,5)` da 13 para daño 25, 20 para 40, 23 para 45 y 33 para 65. Se redondea hacia arriba. La pausa congela el retraso; morir, desactivar, reiniciar ataque o cambiar de sala cancela pendientes. El eco tiene su propio trazo visual y sonido.

<a id="capitulo-10"></a>

## 10. IA de enemigos y guardianes

### 10.1 Una misma clase, cinco configuraciones

`EnemyController.cs` distingue tipos con `EnemyKind`: Warrior, SpectralWatcher, ThresholdCustodian, ArmoredGuardian y BindingGuardian. `IsBoss` solo es verdadero para Custodio y Guardián del Vínculo. El acorazado es un enemigo básico, aunque lleve «guardián» en el nombre.

La IA es una **máquina de estados finita** programada. No utiliza machine learning ni decisiones aprendidas.

```mermaid
stateDiagram-v2
    [*] --> Pursuit
    Pursuit --> Preparation: Alcance, visión y permiso de sala
    Preparation --> Execution: Termina el aviso
    Execution --> Recovery: Termina el peligro
    Recovery --> Pursuit: Termina la recuperación
    Pursuit --> Defeated: Salud cero
    Preparation --> Defeated: Salud cero
    Execution --> Defeated: Salud cero
    Recovery --> Defeated: Salud cero
```

| Estado | Qué hace |
|---|---|
| `Pursuit` | Orienta hacia el jugador, se mueve o busca posición |
| `Preparation` | Fija dirección, muestra aviso y espera; no causa daño por el aviso |
| `Execution` | Ejecuta golpe, carga u oleada |
| `Recovery` | Espera antes del siguiente patrón; los jefes permanecen expuestos |
| `Defeated` | Detiene comportamiento y oculta avisos |

`Prepare()` fija `lockedDirection = Facing`: esquivar después del aviso puede sacar al jugador de la trayectoria. La dirección no persigue al cursor/jugador durante la preparación ya comprometida.

### 10.2 Valores reales de los cinco prefabs

| Enemigo | Salud | Daño principal | Velocidad | Aviso | Recuperación de IA |
|---|---:|---:|---:|---|---|
| Guerrero errante | 75 | 30 | 2,3 | Frontal 0,65 s | 0,8 s |
| Vigía espectral | 60 | Proyectil 25 | 2 | Disparo 0,75 s | 0,9 s |
| Guardián acorazado | 125 | Carga 35 | 2,2 | Carga 1 s | 1,3 s |
| Custodio del Umbral | 300 | 40 | 2,2 | Frontal 0,8 s; carga 0,9 s | Frontal 1,2 s; carga 1,6 s |
| Guardián del Vínculo | 400 | Frontal 40; oleada 35 | 2 | Frontal 1 s; oleada 1,2 s | Frontal 1,5 s; oleada 1,9 s |

Todos tienen **0,05 s de protección tras impacto** frente a los 0,45 del jugador. Evita duplicaciones inmediatas y permite que golpes normales y ecos, separados por tiempo, causen daño de forma independiente.

`RecoveryDuration` añade 0,4 s a la recuperación de un jefe cuando el patrón no es frontal. Esa cifra se suma a la base serializada. El acorazado no recibe ese +0,4 porque no es jefe.

### 10.3 Guerrero errante

Persigue al jugador, rodea obstáculos si hace falta y prepara al quedar dentro del alcance y con visión. Su hacha tiene alcance 1,45 y arco 90°. Tras el aviso ejecuta `MeleeAttack.TryAttack(lockedDirection)` y espera a terminar la fase activa para recuperarse.

El cuerpo no causa daño al tocarlo. El jugador debe reconocer el sector, salir o esquivar y aprovechar la recuperación.

### 10.4 Vigía espectral

`WatcherPursuit()` intenta mantener una distancia útil. Si no ve al jugador o está a más de 7 unidades, navega para acercarse o buscar línea de tiro. Si está muy cerca, puede retroceder durante un intervalo de reposicionamiento inicial. También se aleja en recuperación si el jugador está a menos de 3,5 unidades.

Anuncia una línea azul en la dirección fijada. Después instancia `ProyectilEspectral.prefab`, lo lanza y entra directamente en recuperación. El disparo **no teledirige** ni cambia la dirección tras lanzarse.

Aunque tenga un `MeleeAttack` por los componentes compartidos, su patrón efectivo es disparar, no combinar un golpe de hacha y un proyectil en la misma ejecución.

### 10.5 Acorazado y resolución de una carga

El acorazado señala una franja recta y luego carga. Valores específicos: velocidad de carga **8**, recorrido máximo **5** y aviso **1 s**.

`StepCharge()` usa `ActorMotor.Move()` ignorando actores pero sin deslizarse lateralmente. Barrer el cuerpo permite detectar al jugador a lo largo del trayecto. La carga intenta infligir daño una sola vez: `chargeHit` se marca incluso si la esquiva evitó ese intento. No puede quedarse solapada quitando vida continuamente.

Termina al agotar distancia o al quedar bloqueada por geometría. El aviso rectangular usa el radio del cuerpo, por lo que comunica el ancho de la amenaza. Escarcha reduce velocidad de desplazamiento/carga de este básico, pero no cambia la distancia total configurada ni los relojes de preparación y recuperación.

### 10.6 Custodio del Umbral

Alterna frontal y carga de forma determinista: empieza frontal, luego carga y vuelve a frontal. El frontal tiene alcance 2,1 y arco 90°. La carga usa velocidad 10, distancia 6 y aviso 0,9 s.

Su escala es 1,4. Con collider de radio base 0,38, el radio efectivo es aproximadamente **0,532**. `BodyRadius` aplica la escala al calcular avisos y consultas de carga.

La recuperación tras carga dura 1,6 s y permanece estacionario. El HUD indica «¡contraataca!». **No recibe un multiplicador de daño por estar en recuperación**: la oportunidad viene de que no está ejecutando otra amenaza. Hay una prueba que permite dos golpes de Björn durante esa ventana.

### 10.7 Guardián del Vínculo y hueco de oleada

Alterna frontal y oleada. Su frontal tiene alcance 2,3 y arco 140°. La oleada considera nueve direcciones entre −80° y +80°, separadas por 20°. Omite la central del hueco y sus dos vecinas: por ello salen **seis proyectiles**, no nueve.

El centro del hueco recorre una secuencia: centro, lado a −40°, lado a +40°, y vuelve a empezar. Se calcula mediante `GapCenter`, usando el número de oleadas. El aviso del hueco se dibuja en verde con un sector de 44°. Es una señal visual; el espacio seguro real depende de los proyectiles y sus radios.

Los proyectiles de oleada viajan a 4 unidades/s, viven hasta 2,5 s y hacen 35 de daño. El jefe permanece en `Execution` hasta que todos los proyectiles de su lista estén gastados o desaparezcan. Solo entonces empieza sus 1,9 s de recuperación. Evita iniciar otro patrón mientras su oleada siga siendo peligrosa.

### 10.8 Escarcha y reactivación

`ApplyFrost()` rechaza jefes y muertos; en básicos fija `slowedUntil = Time.time + 2`. El multiplicador queda en 0,6. Un nuevo impacto válido renueva duración, sin sumar otro 40 % de reducción.

Al desactivar un enemigo se limpia Escarcha, se eliminan sus proyectiles y se ocultan avisos. Al activarlo vivo vuelve a persecución para dar una preparación nueva. Dentro del mismo intento no se restaura su salud por volver a entrar.

<a id="capitulo-11"></a>

## 11. Proyectiles y pinchos

### 11.1 `EnemyProjectile.cs`

No depende de esperar a `OnCollisionEnter2D`. Cada paso calcula distancia = velocidad × tiempo válido restante y consulta `CircleCastAll` con radio 0,12. Elige el impacto válido más cercano, ignorando triggers, emisor, aliados y actores muertos.

| Prefab | Velocidad | Vida máxima | Daño | Apariencia |
|---|---:|---:|---:|---|
| `ProyectilEspectral` | 7 | 3 s | 25 | Círculo pequeño cian |
| `OleadaDelVinculo` | 4 | 2,5 s | 35 | Círculo pequeño rosado |

Al dar con una pared emite señal de choque y desaparece. Al tocar un enemigo de facción opuesta intenta daño y desaparece incluso si lo evitó una esquiva. No rebota ni atraviesa al jugador para golpear varias veces. `Despawn()` es idempotente: marca gastado, desactiva y programa destrucción una sola vez.

La lista del controlador permite limpiar disparos al abandonar o completar una habitación. El barrido evita atravesar muros finos entre pasos; la velocidad no obliga a que el proyectil coincida exactamente con una pared en una posición final.

### 11.2 `SpikeTrap.cs`: máquina de estados temporal

| Estado | Duración | Señal | ¿Daña? |
|---|---:|---|---|
| Reposo (`Rest`) | 2 s | Placa gris azulada con marcas | No |
| Aviso (`Warning`) | 1 s | Placa ámbar y sonido de aviso | No |
| Activo (`Active`) | 0,7 s | Rojo y sonido de activación | Un intento de 20 al jugador |
| Desarmado (`Disarmed`) | Hasta reiniciar intento | Tono oscuro | No |

Ciclo completo: **3,7 s**. `Step()` admite como máximo una transición por paso, aunque llegue un delta muy grande: un parón de ejecución no debe saltarse el aviso visible y producir directamente daño.

En actividad consulta `OverlapBoxAll` sobre el tamaño visual, no un evento de trigger. Solo daña al `Health` del jugador enlazado. `hitThisCycle` impide varios intentos en una activación, incluso si el primero se evitó mediante invulnerabilidad.

Al volver a una habitación pendiente empieza de nuevo en reposo. Al terminar el combate se desarma. La pausa congela el ciclo. En la introducción del acorazado no se generan trampas aunque el layout de Profundidades tenga coordenadas: `RunGenerator` pasa `hazards = false` para el ID 5.

La lectura de peligro de esta versión depende bastante del color de la placa y del sonido; las marcas permanecen como identificador. No conviene atribuirle una animación de púas ni un aviso por forma variable que todavía no existe.

<a id="capitulo-12"></a>

## 12. Interacciones, moneda y curación

### 12.1 `InteractionPoint.cs` y sus especializaciones

Es una clase abstracta con radio común **1,8**, un texto `Prompt`, disponibilidad `IsAvailable` y operación `Interact(session)`. La sesión busca la disponible más cercana entre los componentes hijos activos de la habitación.

| Clase | Condición principal | Qué delega |
|---|---|---|
| `UpgradeAltar` | Sesión jugando en Valhalla | Abrir compras permanentes |
| `BlessingAltar` | Sala superada y bendición sin consumir | Abrir oferta de bendiciones |
| `MemoryFragment` | Sala superada | Leer/releer fragmento de historia |
| `NarrativeShrine` | Inscripción aún no confirmada en el intento | Abrir lectura obligatoria |
| `BindingSeal` | Sala final superada y sin jefe vivo | Solicitar desenlace |
| `RoomDoor` | Tiene conexión; se puede mostrar explicación aunque siga cerrada | Solicitar cambio de sala |

Una interacción disponible no significa que toda llamada deba aceptarse. `RunSession` vuelve a comprobar modo, dueño, distancia y demás requisitos. Así una referencia a un altar de otra sala no permite usarlo desde lejos.

### 12.2 Moneda: `MemoryPickup.cs`

Los recuerdos dorados son moneda permanente, distinta de los fragmentos narrativos. Se generan como un cuadrado rotado 45° en el centro de la sala y se activan al vencer. No hay un prefab separado de moneda: la escena guarda ese objeto y su dueño.

`MemoryPickup.Update()` comprueba cercanía inferior a 0,85; `CollectMemories()` valida además sala actual, sala superada, jugador vivo, recompensa positiva, no reclamada y distancia no superior a 0,9. El pequeño margen entre ambos umbrales deja una validación central compatible con la detección automática.

Primero se guarda la suma con `Progress.Credit()`. Solo si funciona se marca `RewardClaimed` y se oculta el objeto. Un fallo deja el recurso y muestra error. El recogible limita reintentos a una vez por segundo real para evitar insistir cada frame ante un problema de escritura.

### 12.3 Economía del recorrido

| Fuente | Suma |
|---|---:|
| Cinco encuentros de Umbral | 15 + 15 + 20 + 20 + 20 = 90 |
| Custodio | 50 |
| Cinco encuentros de Profundidades | 5 × 25 = 125 |
| Guardián del Vínculo | 75 |
| **Total si se recoge todo** | **340** |

Vencer no ingresa automáticamente moneda: hay que recogerla. Morir conserva lo recogido, no los objetos que se dejaron. Algunas pruebas recorren salas y matan enemigos sin recoger sus recompensas; que una de ellas termine con menos de 340 no cambia el total disponible.

### 12.4 Curación: `HealingPickup.cs`

Hay tres instancias de `Curacion.prefab`: refugio del Umbral, arena del Custodio y refugio de Profundidades. Cada una cura **hasta 35**, se recoge por contacto y tiene una cruz verde hecha con rectángulos, diferente del rombo de moneda.

`HealingPickup` solo detecta proximidad y delega. La sesión exige sala superada, objeto no consumido, jugador vivo y salud incompleta. Con 90/100 restaura 10, consume esa curación y no guarda los 25 restantes. Con 100/100 no la consume; permanece para volver si se necesita durante el intento.

La posición es (−3; −2,5). No revive, no necesita E y no modifica moneda ni mejoras. Su estado de consumo dura el intento; una nueva generación la repone.

<a id="capitulo-13"></a>

## 13. Bendiciones: ofertas, aplicación y sinergias

### 13.1 Catálogo y puntos de elección

`BlessingCatalog.cs` define `BlessingKind`, nombres, descripciones y generación de ofertas. `BlessingAltar` guarda la oferta de un altar concreto. `RunSession` mantiene un `HashSet<BlessingKind>` con las adquiridas y aplica sus efectos a los componentes.

Hay **tres elecciones por descenso**: después de sala 1, después del Custodio y en refugio 15. Hay cinco bendiciones posibles. Se elige una por altar, por lo que se pueden reunir como máximo tres en el recorrido actual.

Cada oferta contiene tres opciones distintas no adquiridas. `Draw()` conserva las opciones previas válidas y completa huecos desde una bolsa aleatoria. Cerrar y reabrir no vuelve a sortear todo. Si se dejó un altar pendiente y se obtuvo una de sus opciones en otro, al regresar solo se reemplaza la que ya se posee.

### 13.2 Tabla de efectos exactos

| Bendición | Dónde se aplica | Regla y ejemplo |
|---|---|---|
| Filo del guerrero | `MeleeAttack.SetBonusDamage` | +15 aditivo; base 25 pasa a 40 |
| Escarcha de Hel | `MeleeAttack.AppliesFrost` y `EnemyController.ApplyFrost` | Impacto aceptado ralentiza básicos al 60 % durante 2 s; jefes inmunes |
| Paso del cuervo | `PlayerController.SetQuickStep` | Recuperación de esquiva ×0,6: 0,65 → 0,39 s |
| Vigor del caído | `Health.SetTemporaryMaximumBonus` | +30 de máximo y +30 de salud actual, una vez; 40/100 → 70/130 |
| Eco del hacha | `MeleeAttack.EchoEnabled` | Una repetición tras 0,55 s en posición original, mitad de daño redondeada arriba |

Paso no aumenta distancia, velocidad, duración ni invulnerabilidad de esquiva. Vigor no añade niveles permanentes ni resucita. Escarcha no se aplica si el golpe quedó bloqueado por una pared o fue rechazado por protección.

### 13.3 Ejemplos de combinación

- **Filo + Eco:** un golpe base de 40 puede hacer 40 + 20 si el objetivo sigue dentro del área cuando llega el eco.
- **Daño permanente 1 + Filo + Eco:** 45 + 23 = 68 posibles puntos, en dos impactos separados.
- **Escarcha + Eco:** el primer golpe puede ralentizar para que el enemigo permanezca; el eco también puede aplicar/renovar Escarcha si causa daño.
- **Vitalidad permanente 2 + Vigor:** máximo normal 140, temporal 170. Terminar el intento elimina solo el +30 temporal.

No hay un motor genérico de combinaciones por nodos: las sinergias resultan de aplicar varios modificadores compatibles a las mismas reglas de daño, salud y movimiento.

### 13.4 Por qué no se repiten ni se conservan

`ChooseBlessing()` exige que el estado sea Blessing, que exista altar pendiente de la sala actual, que la opción esté en la oferta, que no se posea y que la sala permita reclamar la elección. Solo después registra el efecto y consume el altar.

`ClearBlessings()` limpia el conjunto y restablece bonus temporal de daño, Escarcha, Eco, Paso y salud temporal. Se utiliza al morir, abandonar, regresar y romper el sello. Recargar la escena no recupera bendiciones porque no forman parte del JSON de progreso.

<a id="capitulo-14"></a>

## 14. Mejoras permanentes y guardado

### 14.1 Dos ramas independientes

`ProgressService`, definido en `ProgressStore.cs`, mantiene las reglas de compra.

| Nivel adquirido | Salud máxima | Coste de ese nivel | Daño normal del hacha | Coste de ese nivel de daño |
|---:|---:|---:|---:|---:|
| 0 | 100 | — | 25 | — |
| 1 | 120 | 30 | 30 | 40 |
| 2 | 140 | 60 | 35 | 80 |
| 3 | 160 | 90 | 40 | 120 |
| 4 | 180 | 120 | 45 | 160 |
| 5 | 200 | 150 | 50 | 200 |
| **Coste total** | | **450** | | **600** |

Ambas completas cuestan **1.050** recuerdos. Un descenso de 340 permite una inversión importante, pero no completar una rama de una vez. Dos niveles de salud y tres de daño cuestan 30 + 60 + 40 + 80 + 120 = **330**.

La tienda muestra saldo, nivel, valor actual, siguiente y coste. Desactiva compras sin fondos o al máximo. La sesión exige estar en el Valhalla y en modo Upgrades. Una compra válida cierra la pantalla, lo que también impide repetir la misma confirmación como otra compra.

Comprar salud restaura al máximo nuevo. Comprar daño aplica el bonus permanente. No se concede progreso por morir automáticamente: la muerte solo conserva lo que ya se consiguió.

### 14.2 Tres clases en `ProgressStore.cs`

| Clase | Responsabilidad |
|---|---|
| `ProgressData` | Estructura serializable de datos; crea progreso nuevo y permite copiarlo |
| `ProgressStore` | Leer, validar y escribir JSON en disco con temporal y copia de respaldo |
| `ProgressService` | Reglas de moneda, costes, niveles y descubrimientos sobre esos datos |

Separar servicio y almacenamiento permite probar una compra sin abrir la interfaz ni tener un enemigo en escena.

### 14.3 Qué se guarda y qué no

`progress-v1.json` se escribe bajo `Application.persistentDataPath`, fuera del repositorio. Se mantiene el nombre de empresa/producto actual para no cambiar inadvertidamente la ubicación de partidas. En Linux su ubicación habitual depende de esos valores; el dato autoritativo en ejecución es `Application.persistentDataPath`.

```json
{
  "version": 1,
  "memories": 60,
  "vitalityLevel": 1,
  "damageLevel": 1,
  "introductionSeen": true,
  "guidanceSeen": true,
  "storyFragments": 3,
  "bindingDiscovered": false,
  "gameCompleted": false
}
```

Es un ejemplo explicativo, no la partida real. `storyFragments: 3` es una máscara de bits, no «tres fragmentos»: significa Hearth y Promise. Hearth vale 1, Promise 2 y Choice 4. Los tres encontrados suman **7**.

| Persistente | Temporal, no se serializa |
|---|---|
| Moneda recogida y no gastada | Semilla y conexiones del descenso |
| Niveles de salud y daño | Sala actual, enemigos y vida que les queda |
| Prólogo y guía confirmados | Salud actual de Björn en combate |
| Tres fragmentos descubiertos | Bendiciones y ofertas de altares |
| Vínculo descubierto y final registrado | Objetos consumidos/pendientes y pinchos del intento |

Continuar significa recuperar la progresión y empezar en Valhalla, no restaurar una captura completa de la partida.

### 14.4 Operaciones sin conceder recompensas si falla el disco

Cada compra o descubrimiento usa el patrón:

1. Copiar los datos actuales a `next`.
2. Modificar la copia.
3. Escribir `next` en disco.
4. Solo al completarse, sustituir los datos activos por `next`.

Si la escritura lanza error, la copia no se convierte en el estado actual. La sesión tampoco aplica el daño comprado ni elimina la moneda del suelo. Así se evita mostrar «compra realizada» cuando no se pudo guardar.

`Save()` escribe UTF-8 sin BOM en `.tmp`, vacía buffers, y reemplaza el archivo principal conservando `.bak`. Si no había principal mueve el temporal. Limpia temporales en `finally` cuando puede. La copia de respaldo normalmente representa la **versión anterior**, no otra copia idéntica de la última transacción.

### 14.5 Validación y recuperación

`Load()` intenta principal y después `.bak`. Valida versión 1, moneda entre 0 y 1.000.000, niveles de 0 a 5 y máscara de historia de 0 a 7. Los campos nuevos ausentes toman valores por defecto: permite que un guardado antiguo sin nivel de daño o guía conserve los demás datos.

Si ambos archivos fallan, los conserva y lanza un error de lectura. La UI muestra `StorageError` con reintento, opciones y salida. No se sobrescriben automáticamente con una partida vacía.

La recuperación puede retroceder una operación si la única copia válida es `.bak`. No hay sincronización en nube ni guardado cifrado. Es un sistema local pensado para preservar coherencia y permitir recuperación básica.

<a id="capitulo-15"></a>

## 15. Historia, fragmentos y final

### 15.1 `StoryCatalog.cs`: todos los textos en un lugar

Es una clase estática con `Introduction`, `Binding`, `Reunion` y los títulos/textos de tres fragmentos. Centralizar la redacción evita repartir diálogos entre objetos y facilita revisarlos sin cambiar la lógica de puertas o guardado.

| Texto | Dónde aparece | Función |
|---|---|---|
| Prólogo | Entrada a la partida si no se confirmó antes | Presenta muerte de Björn, ausencia de Sigrid y descenso |
| Hearth · Un lugar al que volver | Refugio del Umbral, ID 12 | Aprender a descansar sin tener que ganarlo con hazañas |
| Promise · Sin promesas de gloria | Arena del Custodio, ID 4, tras vencer | Sigrid no condiciona el afecto al reconocimiento en batalla |
| Choice · Elegir juntos | Refugio de Profundidades, ID 15 | Acompañar no equivale a decidir por la otra persona |
| Inscripción del vínculo | Sala 8, obligatoria | Explica retorno, sello y renuncia; bloquea acceso final hasta confirmar |
| Reencuentro | Tras romper el sello, ID 9 | Expresa decisión compartida y permanencia en Hel |

Los fragmentos opcionales no dan moneda ni son requisitos para el jefe. Los enemigos sí deben morir para que se habilite la lectura en una arena. La inscripción es distinta: forma parte del avance obligatorio.

### 15.2 `MemoryFragment.cs`

`RoomController.Enter()` crea la marca narrativa, si corresponde, en **(−4; −2,5)**: un cuadrado azul claro rotado 45°, sin collider sólido. No es un prefab independiente. `Bind()` recibe dueño, identificador y sesión. La señal cambia de «Fragmento de historia» a «Releer» cuando consta descubierto.

Confirmar el texto guarda el descubrimiento antes de cerrar el lector. Si falla el disco, el panel continúa abierto y no se marca como descubierto. Releer un descubrimiento no necesita registrarlo otra vez, no duplica moneda y mantiene accesible el objeto.

### 15.3 La inscripción se confirma en cada intento

`Progress.BindingDiscovered` es permanente y permite que el diario conserve la inscripción. `RoomController.NarrativeAcknowledged` es temporal: indica que se ha confirmado en **este descenso**.

Por eso un jugador que ya la conoce debe volver a confirmar el punto narrativo en un intento nuevo. Su conocimiento persistente no abre automáticamente la puerta del intento. La separación mantiene el orden jugable antes del jefe sin borrar la historia leída.

### 15.4 Secuencia exacta del desenlace

1. Se completan los cinco encuentros de Profundidades.
2. Se entra en sala 8 y se confirma la inscripción; sus puertas se habilitan.
3. Se vence al Guardián del Vínculo en sala 9.
4. La sala activa el sello; matar al jefe no termina automáticamente la historia.
5. El jugador se acerca al sello y pulsa E.
6. `BreakSeal()` comprueba modo, dueño, cercanía, sala superada, vínculo descubierto y jugador vivo.
7. Guarda `gameCompleted` antes de conceder el desenlace.
8. Marca `HasRenounced`, limpia bendiciones y ataques, oculta el sello y bloquea daño/controles para mostrar `Reunion`.
9. Al continuar muestra `Victory`, desde donde se puede volver al menú o repetir fuera del epílogo.

Si falla el guardado de final, el sello sigue disponible. Las comprobaciones de estado y `HasRenounced` impiden iniciar dos veces el mismo desenlace. No hay combate tras romperlo.

El reencuentro actual es **texto en un panel**, sin un NPC de Sigrid animado ni una cinemática. No hay `Sigrid.prefab` ni `SigridController`. Su presencia narrativa se concreta en textos y conceptos del GDD.

### 15.5 Diario y ayuda

`JournalText` reúne prólogo, fragmentos descubiertos, inscripción y final cuando se han registrado. Los fragmentos pendientes aparecen como «sin descubrir», sin mostrar títulos/textos. Se abre desde pausa y vuelve a pausa: cerrar el diario no reanuda el combate.

`PlayerGuide.cs` contiene dos constantes: `FirstSteps`, una guía inicial de preparación, combate y exploración, y `Controls`, consulta completa disponible desde Opciones. Son textos de ayuda; la clase no detecta teclas ni compra mejoras.

<a id="capitulo-16"></a>

## 16. Interfaz: cómo se construye y por qué sigue funcionando en pausa

### 16.1 UI Toolkit en el juego principal

`RunHud.cs` usa **UI Toolkit**, con `UIDocument`, `VisualElement`, `Label`, `Button`, `ProgressBar`, `Slider`, `Toggle` y `ScrollView`. El árbol se construye desde C#; no hay archivos UXML propios que definan estos menús ni un Canvas de uGUI para el HUD principal.

`RunPanelSettings.asset` fija referencia **1280 × 720**, escalado con tamaño de pantalla y mezcla de ajuste ancho/alto a 0,5. `RunTheme.tss` importa el tema predeterminado de Unity; los colores, posiciones, fuentes y tamaños específicos se asignan en el propio C#.

### 16.2 Árbol visual y elementos

| Elemento | Información o tarea |
|---|---|
| Cabecera superior izquierda | Nombre de sala, encuentros regionales superados, salud, moneda, daño y bendiciones |
| Caja de esquiva | Disponible, en curso o tiempo restante |
| Panel de jefe | Nombre, salud y fase; visible solo mientras hay jefe vivo y no se está en entrada |
| Pie de controles | Recordatorio de teclado y ratón |
| Mensaje | Indicaciones de sala, resultado de recogida o error |
| Aviso de interacción | Texto del punto disponible más cercano |
| 16 etiquetas de impacto | Números de daño/curación proyectados desde el mundo |
| Capa modal y diálogo | Menús, compras, bendiciones, lecturas, confirmaciones y errores |

`OnEnable()` limpia y crea el árbol. `Update()` refresca los datos variables. Cuando cambia `session.Mode`, `RebuildDialog()` sustituye el contenido del modal por el de ese estado. No se reconstruyen todos los botones en cada frame si no cambió el modo.

La mayor parte de elementos informativos usa `PickingMode.Ignore` para no interceptar el ratón. Botones y contenido interactivo sí reciben entrada. Los botones invocan métodos de la sesión; no contienen por su cuenta la lógica de economía.

### 16.3 Navegación completa de pantallas

| Pantalla | Entradas y salidas principales |
|---|---|
| Presentación | Automática tras 3 s o cualquier tecla; pasa a menú o error de lectura |
| Principal | Jugar, Opciones, Créditos, Salir |
| Jugar | Nueva partida, Continuar, Volver; Continuar desactivado sin guardado |
| Confirmar nueva partida | Confirmar sustitución o cancelar hacia Jugar |
| Prólogo | Confirmar con E/botón o volver al menú |
| Guía inicial | Confirmar con E/botón o volver al menú |
| Pausa | Reanudar, recorrido, diario, opciones, regreso al Valhalla y menú |
| Mejoras | Comprar salud, comprar daño o volver |
| Bendiciones | Elegir una de la oferta o cerrar sin consumir |
| Opciones | Música, efectos, impactos, probar sonido, controles y volver |
| Controles | Consultar reglas y regresar a su origen |
| Créditos | Los cuatro integrantes; volver con botón/Esc |
| Lecturas | Texto desplazable y confirmación con E/botón |
| Derrota | Regresar al Valhalla o al menú |
| Reencuentro | Leer y continuar al final |
| Final | Menú o repetición fuera de la historia |
| Error de progreso | Reintentar lectura, opciones y salir |

Esc no tiene siempre el mismo efecto: desde juego abre pausa; desde opciones vuelve a su origen; desde diario vuelve a pausa; desde pausa reanuda. No permite saltarse una lectura obligatoria. En el menú principal no cierra el juego.

La sesión conserva `optionsOrigin`, `controlsOrigin`, `confirmationOrigin` y `quitOrigin` para regresar al lugar adecuado sin reanudar accidentalmente un combate.

### 16.4 Foco, botones y ventanas pequeñas

`RebuildDialog()` enfoca primero Cancelar en las confirmaciones de nueva partida, menú y salida. En la selección con progreso, enfoca Continuar. En otros casos busca la primera acción habilitada. Estos nombres de botón estables también permiten probar la UI real.

El modal entero está dentro de un `ScrollView`: máximo 92 % del ancho y 94 % de la altura. Los botones tienen mínimo 48 de alto y no se comprimen para caber. Las pruebas fuerzan un espacio lógico de 960 × 540 y desplazan hasta las últimas acciones.

Eso comprueba accesibilidad del contenido del modal bajo esas condiciones, no certifica que cada panel fijo del HUD se vea perfecto en todas las proporciones. Además el ajuste actual del Player tiene `resizableWindow = 0`: que la UI soporte espacios pequeños no significa que el ejecutable permita redimensionar libremente su ventana con esa configuración.

### 16.5 Números flotantes y tiempos

`UpdateImpactNumbers()` toma una posición de mundo y usa `WorldToViewportPoint`. La convierte a coordenadas del árbol UI, invirtiendo el eje Y porque el origen visual del panel está arriba. Durante 0,65 s eleva y desvanece el número. Las etiquetas se reutilizan: hay 16 creadas, no un nuevo objeto por cada punto de daño.

El HUD principal sigue actualizándose porque los botones y `Update` no dependen de avances de física. La escala temporal detiene al mundo, mientras UI Toolkit puede recibir input. La presentación usa tiempo sin escalar por esa misma razón.

### 16.6 Interfaz del laboratorio

`CombatPrototype` utiliza `OnGUI`, el sistema inmediato antiguo, con estilos y rectángulos calculados por resolución. No hay que confundirlo con UI Toolkit. Es suficiente para el laboratorio, pero el juego principal usa el árbol de elementos y sus callbacks.

<a id="capitulo-17"></a>

## 17. Recursos visuales: qué existe y cómo se produce

### 17.1 Dos texturas básicas

`PrototypeSceneBuilder.MakeSprite()` generó `Square.png` y `Circle.png` desde matrices de píxeles de **64 × 64**. El cuadrado es blanco; el círculo usa transparencia fuera de un radio aproximado de 31 píxeles alrededor del centro. Se importan como sprites a **64 píxeles por unidad** y sin mipmaps.

Un sprite blanco permite teñir cada instancia con `SpriteRenderer.color`. El mismo cuadrado escalado sirve de suelo, pared, altar, placa de puerta, recuerdo y trampa. Rotarlo 45° produce un rombo. El círculo representa a Björn, errante, vigía y proyectiles; los enemigos acorazado y jefes usan cuadrados. La forma y escala ayudan a distinguir papeles provisionales.

No existe una textura distinta para cada muro ni un spritesheet dibujado del hacha. Tampoco es un escenario hecho con tiles de Tilemap: los rectángulos son GameObjects con SpriteRenderer y, cuando deben bloquear, BoxCollider2D.

### 17.2 Material y orden de dibujo

`Unlit.mat` utiliza el shader de sprite sin iluminación de URP 2D, `Universal Render Pipeline/2D/Sprite-Unlit-Default`. El material mantiene colores legibles sin depender de colocar luces sobre cada actor. `PrototypeVisuals` crea otro material compartido de líneas con ese mismo shader y marca que no se guarde como asset de escena.

El suelo usa orden −10; actores, 5; proyectiles, 15; líneas, 20. Algunos marcadores usan 1 o 2. El proyecto conserva la sorting layer Default, y diferencia el dibujo principalmente por `sortingOrder`.

**Un collider no se ve y un sprite no bloquea por existir.** Los muros tienen ambos componentes. Los marcadores de historia no tienen collider sólido. Esta separación permite colocar una señal en el suelo sin detener al jugador.

### 17.3 `PrototypeVisuals.cs`: líneas y sectores

`NewLine()` crea un GameObject hijo con `LineRenderer`, material compartido, color, ancho y coordenadas de mundo. `DrawSector()` dibuja origen, arco y regreso al origen; aproxima el arco con 24 segmentos.

Las líneas se usan para dirección del personaje, salud, hacha, eco, avisos de ataques y pulsos. No son mallas animadas del arma. Al usar posiciones de mundo pueden mostrar un área fija, como el Eco, aunque el actor se haya movido.

### 17.4 `ActorFeedback.cs`: información sobre cada actor

Crea una línea de orientación y otra de salud. La primera muestra dirección de apuntado/persecución; la segunda ajusta su longitud a Current/Maximum.

Escucha eventos de `Health`. Un golpe aceptado pide daño audiovisual y fija un destello de **0,12 s**. Una curación pide señal con la cantidad real. Una esquiva que evita un impacto solicita Avoid. `LateUpdate()` decide color: muerto gris, destello blanco opcional, invulnerable azul claro, ralentizado cian o color original.

Se conserva el color original del prefab. La clase no decide cuánto daño hace un enemigo ni cambia su comportamiento; presenta el resultado que recibe.

### 17.5 Los nueve prefabs, uno por uno

| Prefab | Qué contiene y cuándo se usa |
|---|---|
| `Bjorn.prefab` | Jugador completo; instancia persistente en escena principal y laboratorio |
| `GuerreroErrante.prefab` | Actor enemigo circular rojizo con salud 75 y melee de 30; base reutilizada al crear otras plantillas |
| `VigiaEspectral.prefab` | Actor circular azulado, tipo SpectralWatcher, con referencia a proyectil cian |
| `GuardianAcorazado.prefab` | Actor cuadrado marrón, tipo ArmoredGuardian, con valores específicos de carga |
| `CustodioDelUmbral.prefab` | Cuadrado violeta a escala 1,4, tipo ThresholdCustodian, salud 300 |
| `GuardianDelVinculo.prefab` | Cuadrado rosado a escala 1,4, tipo BindingGuardian, salud 400 y proyectil de oleada |
| `ProyectilEspectral.prefab` | Sprite circular pequeño y `EnemyProjectile`; el barrido del script resuelve su impacto |
| `OleadaDelVinculo.prefab` | Variante de valores y color del proyectil para el jefe final |
| `Curacion.prefab` | Raíz con `HealingPickup`, placa y dos rectángulos formando cruz verde |

Los otros enemigos se construyeron clonando temporalmente el errante en el editor y cambiando datos antes de guardar cada prefab. Son archivos de plantilla completos; no hay que dar por hecho que sean Prefab Variants enlazados con herencia solo porque su creación parta de una copia.

Puertas, altares de bendición, memoria de moneda, sello, marcas narrativas y pinchos no tienen todos un prefab separado: unos están guardados en la escena y otros se crean por código.

### 17.6 Ilustraciones del GDD y procedencia

`doc/FUENTES_IMAGENES.md` distingue capturas de referentes y conceptos generados con IA. Las capturas de Hades, Isaac y Hellblade son para análisis académico; no se incorporan al juego ni se presentan como obras del equipo. Los conceptos se registran como provisionales y conservan prompts.

| Familia | Archivos y qué comunican |
|---|---|
| Referentes | `hades.jpg`, `isaac.jpg`, `hellblade.jpg`: combate, estructura por salas y tono narrativo |
| Presentación | `presentacion-concepto.jpg`: Björn ante el descenso, escala y contraste cálido/frío |
| Protagonistas | `protagonistas-concepto.jpg` y `.png`: propuesta visual de Björn y Sigrid |
| Básicos | `enemigo-guerrero.jpg`, `enemigo-vigia.jpg`, `enemigo-acorazado.jpg`: siluetas para cuerpo a cuerpo, distancia y carga |
| Jefes | `jefe-custodio.jpg`, `jefe-vinculo.jpg`: sentinela corpulento y guardián espectral |
| Bendiciones | `bendicion-filo.jpg`, `bendicion-escarcha.jpg`, `bendicion-cuervo.jpg`, `bendicion-vigor.jpg`, `bendicion-eco.jpg`: filo, hielo, pluma, corazón de piedra y repetición |
| Zonas | `nivel-valhalla.jpg`, `nivel-umbral.jpg`, `nivel-profundidades.jpg`: paletas y materiales de cada región |
| Recursos | `recurso-hacha.jpg`, `recurso-recuerdo.jpg`, `recurso-curacion.jpg`, `recurso-altar.jpg`: equipamiento, moneda, curación y compra |
| Activadores | `recurso-puerta.jpg`, `recurso-pinchos.jpg`, `recurso-narrativo.jpg`, `recurso-sello.jpg`: acceso, peligro, lectura y desenlace |

Los conceptos de entorno son vistas oblicuas útiles para estudiar volúmenes; no cambian la cámara cenital fija de la implementación. El frasco conceptual de curación y la cruz verde jugable son recursos distintos. La piedra circular del sello conceptual y el rombo dorado del prototipo también.

Para convertir un concepto en arte de producción todavía habría que decidir estilo final, preparar sprites con transparencia y tamaño coherente, configurar importación/pivote, crear animaciones si se requieren y vincular estados visuales al comportamiento existente. La ilustración completa no sustituye esos pasos.

<a id="capitulo-18"></a>

## 18. Sonido y efectos: sistema audiovisual completo

### 18.1 Origen: `GenerateFeedbackAudio.py`

El script Python produce audio original por síntesis, sin cargar grabaciones externas. Usa módulos estándar: `math`, `random`, `hashlib`, `struct`, `uuid`, `wave` y `pathlib`.

Cada efecto combina ondas sinusoidales, ruido y una envolvente de amplitud. La envolvente controla ataque y caída para evitar comienzos/finales bruscos y dar identidad. Un golpe usa un transitorio corto; una recompensa combina notas; una advertencia puede aumentar intensidad o frecuencia antes de ejecutarse.

La semilla de ruido deriva del SHA-256 del nombre del efecto: permite regenerar el mismo contenido sonoro sin depender de un hash de Python variable entre procesos. El generador elimina la media y normaliza el pico a aproximadamente 0,65 en efectos y 0,45 en música antes de codificar.

Los archivos son WAV **mono, PCM de 16 bits a 44.100 Hz**. Las dos músicas duran **16 s**. Los tonos musicales se ajustan a ciclos compatibles con el bucle, y en la versión de jefe se añaden pulso y percusión sintética.

El script conserva los GUID de `.meta` existentes; si falta uno crea un GUID. También escribe el `FeedbackBank.asset` enlazando sus clips. Debe ejecutarse desde la raíz de Unity, porque sus rutas son relativas a `Assets/_Game`.

### 18.2 Banco de audio: orden significativo

`FeedbackBank.cs` define el enum `FeedbackCue` y un ScriptableObject con array de efectos y referencias a música ambiental/jefe. `Clip(cue)` usa la posición numérica del enum como índice.

**El orden del enum, la lista CUES del generador y el array del banco deben mantenerse alineados.** Añadir un sonido en medio sin actualizar los otros dos podría reproducir un clip equivocado.

`GameFeedback.Awake()` usa `Resources.Load<FeedbackBank>("FeedbackBank")`, por eso el asset reside en `_Game/Resources`. Se carga por nombre sin extensión; no hace falta arrastrarlo a cada enemigo.

### 18.3 Los 29 efectos y dos músicas

| Archivo | Duración | Evento o intención |
|---|---:|---|
| `Swing.wav` | 0,18 s | Hacha del jugador |
| `EnemySwing.wav` | 0,22 s | Ataque melee enemigo |
| `Echo.wav` | 0,34 s | Resolución del eco |
| `Dodge.wav` | 0,22 s | Esquiva aceptada |
| `Avoid.wav` | 0,16 s | Impacto evitado por esquiva |
| `EnemyHit.wav` | 0,14 s | Daño no letal a enemigo |
| `PlayerHurt.wav` | 0,25 s | Daño no letal a Björn |
| `EnemyDeath.wav` | 0,38 s | Derrota de básico |
| `PlayerDeath.wav` | 1,10 s | Derrota del jugador |
| `BossDeath.wav` | 0,95 s | Derrota de jefe |
| `Heal.wav` | 0,65 s | Salud restaurada |
| `Collect.wav` | 0,25 s | Moneda recogida y guardada |
| `Blessing.wav` | 0,95 s | Bendición concedida |
| `Purchase.wav` | 0,50 s | Compra guardada |
| `Door.wav` | 0,42 s | Cambio de habitación |
| `RoomClear.wav` | 0,90 s | Sala superada |
| `WarningMelee.wav` | 0,24 s | Comienza preparación frontal |
| `WarningShot.wav` | 0,50 s | Comienza preparación de disparo |
| `WarningCharge.wav` | 0,72 s | Comienza preparación de carga |
| `WarningWave.wav` | 1 s | Comienza preparación de oleada |
| `Shot.wav` | 0,20 s | Se lanza el proyectil |
| `Charge.wav` | 0,48 s | Comienza la carga |
| `Wave.wav` | 0,65 s | Se lanza la oleada |
| `TrapWarning.wav` | 0,34 s | Los pinchos entran en aviso |
| `TrapActive.wav` | 0,24 s | Los pinchos se activan |
| `WallHit.wav` | 0,12 s | Proyectil choca con geometría |
| `Story.wav` | 0,70 s | Se conserva un fragmento nuevo |
| `Ending.wav` | 1,60 s | Se rompe el sello y empieza reencuentro |
| `Ui.wav` | 0,12 s | Confirmación/prueba de interfaz y relectura |
| `MusicAmbient.wav` | 16 s | Bucle ambiental |
| `MusicBoss.wav` | 16 s | Bucle de guardianes |

La duración del clip de advertencia no es necesariamente la duración completa del aviso de IA. Son datos distintos: el sonido puede terminar mientras continúa el área visible.

### 18.4 Importación: `FeedbackAssetBuilder.cs`

`ConfigureAudio()` configura los clips a través de `AudioImporter`. Música: streaming, Vorbis, calidad 0,75, carga en segundo plano y sin precarga completa. Efectos: descompresión al cargar, PCM y precarga. Los efectos cortos están disponibles para responder de inmediato; la música se puede leer progresivamente.

Los WAV fuente son mono, aunque `forceToMono = false`: no necesita convertir algo que ya tiene un canal. El flag de importación relacionado con 3D no convierte por sí mismo los sonidos en espaciales: las fuentes del sistema usan `spatialBlend = 0`.

### 18.5 `GameFeedback.cs`: presentación separada de reglas

`Ensure(host)` recupera o añade el componente. Mantiene una instancia estática activa para que otros sistemas puedan llamar `GameFeedback.Emit()` sin buscarla en cada evento. No es un objeto persistente entre cargas mediante `DontDestroyOnLoad`; se crea con la escena y limpia su referencia al destruirse.

Crea **15 AudioSource**: dos músicas, una de interfaz y doce voces para efectos de mundo. Todas son 2D, sin Doppler. Las posiciones recibidas sirven para efectos visuales; no se aplica audio posicional por distancia.

Para evitar saturación:

- Hay doce voces de mundo. Si se ocupan todas, se busca la de menor prioridad y más antigua, y solo se sustituye si el nuevo evento tiene prioridad suficiente.
- Muerte tiene prioridad 5; daño a jugador y avisos fuertes, 4; otros avisos, 3; eventos comunes, 2; golpes/choques repetitivos, 1.
- Los niveles de las voces activas se reparten por peso relativo de prioridad.
- Se limita la repetición del mismo evento a intervalos de 0,07 s, o 0,035 para EnemyHit.

Ese filtro pertenece al audiovisual, no cancela daño ni ataques. Un límite de sonido nunca debe decidir si un enemigo perdió vida.

### 18.6 Música, pausa y eventos de interfaz

Las músicas están reproduciéndose en bucle y el sistema hace una transición gradual de volumen entre ambiente y jefe. `SetContext()` recibe modo y presencia de jefe vivo. `Update()` usa tiempo real para que la mezcla siga ajustándose en un menú pausado.

En pausa se pausan las voces del mundo y se rechazan nuevos efectos de mundo. Una fuente separada permite confirmaciones, compra, lectura, bendición, muerte del jugador o final. La música se atenúa; en derrota/error se lleva a silencio. Al morir un jefe cambia el contexto y regresa ambiente.

No hay un AudioMixer propio ni un diseño de buses complejo en los archivos del proyecto: los volúmenes y prioridades se calculan en C#.

### 18.7 Efectos visuales opcionales

El sistema reutiliza **16 anillos** hechos con LineRenderer y mantiene como máximo 16 números flotantes. Los pulsos duran normalmente 0,3 s, con radio hasta 0,65; muerte de jefe usa 0,65 s y radio 1,5. Sus tiempos dependen del mundo y se congelan en pausa.

Desactivar impactos elimina destellos, anillos y cifras. Los avisos de ataques de `EnemyController`, sus huecos y los estados de pinchos no se eliminan: son información de peligro necesaria para jugar. Bajar efectos a cero tampoco quita esos avisos visuales.

### 18.8 Opciones persistentes separadas

`audio-settings-v1.json` guarda versión, música, efectos e impactos. Valores iniciales: **música 0,45**, **efectos 0,7**, impactos activados. Son preferencias de usuario, no niveles de la partida.

`ApplySettings()` valida volúmenes entre 0 y 1, los aplica al momento y retrasa el guardado unos 0,4 s para no escribir por cada pequeño movimiento del slider. `SaveSettings()` usa temporal y respaldo; si falla, conserva los cambios durante esa sesión y muestra error sin bloquear el juego. A diferencia del progreso, la lectura de opciones no intenta recuperar la copia `.bak`: ante datos ilegibles usa valores iniciales.

<a id="capitulo-19"></a>

## 19. Configuración del proyecto y herramientas del editor

### 19.1 Ajustes con efecto relevante

| Archivo/campo | Estado observado | Por qué importa |
|---|---|---|
| `ProjectVersion.txt` | 6000.4.8f1 | Revisión concreta del editor |
| `ProjectSettings.asset` · producto | `El_Ultimo_descenso`, versión 1.0 | Identidad del ejecutable y ruta de datos |
| Empresa | `DefaultCompany` | Forma parte de la ubicación habitual de preferencias |
| Tamaño de pantalla por defecto | 1920 × 1080 | Preferencia inicial, distinta de referencia UI 1280 × 720 |
| `activeInputHandler` | 1 | Nuevo Input System |
| `runInBackground` | 0 | No se solicita continuar ejecución normal en segundo plano |
| `resizableWindow` | 0 | Redimensionado libre no habilitado en este ajuste |
| `TimeManager` | Paso fijo 0,02 | Reloj de física a 50 Hz de juego |
| `Physics2DSettings` | Gravedad global Y −9,81 | No se aplica al desplazamiento cenital de los actores cinemáticos |
| `TagManager` | Sin tags propios ni layers jugables personalizadas | Se filtra por componentes/facción, no por tags de jugador/enemigo |
| Sorting layers | Default | Los órdenes numéricos distinguen suelo, actores y avisos |
| `QualitySettings` | Los niveles referencian el asset URP | El pipeline puede venir del nivel de calidad |

`GraphicsSettings.m_CustomRenderPipeline` está vacío en el archivo actual, pero las calidades apuntan al pipeline. No hay que concluir que URP no está configurado solo por mirar ese campo aislado.

### 19.2 URP y perfiles heredados de plantilla

`UniversalRP.asset` referencia `Renderer2D.asset`; también hay `UniversalRenderPipelineGlobalSettings.asset`, `URPProjectSettings.asset` y `DefaultVolumeProfile.asset`. Configuran la infraestructura gráfica y valores de volúmenes del proyecto.

La lógica propia dibuja sprites y líneas con material unlit. No hay un shader de juego `.shader` escrito aquí ni una implementación propia de iluminación dinámica, niebla volumétrica o posprocesado narrativo. Los conceptos de niebla del GDD no demuestran que esos efectos estén integrados.

Los ajustes de Shader Graph, VFX, NavMesh, red, multijugador, XR y otros sistemas existen como configuración del motor. Tener un archivo `NetworkManager.asset` o un paquete Multiplayer Center no implica que se haya implementado juego en línea.

### 19.3 El asset `InputSystem_Actions.inputactions`

Contiene mapas Player y UI. Player declara Move, Look, Attack, Interact, Crouch, Jump, Previous, Next y Sprint; UI contiene navegación, confirmación, cancelación, puntero y clicks. Trae esquemas para teclado/ratón, mando, táctil, joystick y XR.

**El jugador real no usa un `PlayerInput` que vincule todas esas acciones.** `PlayerController` y `RunSession` consultan teclas/dispositivos directamente. Por tanto, Jump no implica saltos, Sprint no implica carrera y el esquema Gamepad no acredita control del personaje con mando. El asset también está referenciado como acciones de entrada del proyecto en Build Settings, útil para el contexto de UI; hay que distinguirlo de la lectura directa de las mecánicas.

### 19.4 `PrototypeSceneBuilder.cs`

Además de crear laboratorio, sprites y primeros prefabs, ofrece:

- `Open()` desde **El Último Descenso → Abrir sala de pruebas**.
- `CapturePreview()`, que renderiza una imagen a 1280 × 720 y la escribe en una ruta temporal.
- `BuildLinux()`, que compila solo el laboratorio en modo Development a una carpeta temporal.
- `VerifyAndBuild()`, que encadena captura y compilación; su nombre no significa que ejecute toda la batería de pruebas.

### 19.5 `RunSceneBuilder.cs`

Incluye **El Último Descenso → Abrir juego**. `Open()` abre la escena ya guardada; si falta, intenta crearla. Las funciones de actualización son herramientas de editor invocables desde código, no todas aparecen como opciones de menú.

`InterfaceSettings()` crea ajustes y tema si faltan; `ConfigureInterface()` enlaza el documento UI de una escena existente. `CreateEnemyAssets()` crea proyectiles y variantes de enemigo cuando no existen. `MakeRoom`, `Door`, `Portal`, `Wall` y `Visual` construyen geometría y componentes. La función `Set()` utiliza `SerializedObject` para escribir propiedades privadas serializadas sin convertirlas en públicas.

`RunSceneBuilder.BuildLinux()` es una compilación antigua de desarrollo con juego principal y laboratorio a ruta temporal. No es la misma salida que la de presentación.

### 19.6 `PresentationBuilder.cs`

Menú: **El Último Descenso → Compilar presentación → Linux / Windows**. Se exige salir de Play y que el editor tenga soporte para el destino.

Construye una carpeta `Builds/Presentation/<plataforma>/<fecha UTC>/`, compila solo la escena principal sin Development, copia `PRUEBA_DE_JUEGO.md` y crea `VERSION.txt` con plataforma, editor, versión, fecha y escena. Linux produce `ElUltimoDescenso.x86_64`; Windows, `ElUltimoDescenso.exe`.

Hay que distribuir la carpeta completa con sus datos, no solo el ejecutable. El README registra una compilación y arranque Linux de ocho segundos sin errores detectados, y soporte Windows no disponible en el editor usado para esa validación. Eso es un resultado anterior documentado, no una comprobación nueva del estado de hoy. La presencia de `BuildWindows()` expresa capacidad de la herramienta cuando haya módulo compatible, no demuestra un paquete Windows ya validado.

<a id="capitulo-20"></a>

## 20. Pruebas: qué verifican y cómo explicarlas

### 20.1 Qué significa una prueba PlayMode

Las pruebas usan NUnit y Unity Test Framework. `[Test]` sirve para comprobaciones que no necesitan esperar frames; `[UnityTest]` devuelve una corrutina `IEnumerator` y puede esperar física, tiempo o carga de escena. `[TestCase]` ejecuta un método con varios valores.

Estar en `Tests/PlayMode` no significa que todo sea una partida simulada mediante pulsaciones. Hay pruebas de funciones puras, disco, componentes aislados, escenas completas y botones reales. Algunas crean dispositivos de entrada virtuales y envían estados a Input System.

Las preparaciones fijan semillas y redirigen progreso a directorios temporales. `UnityTearDown`/`TearDown` restaura dispositivos y tiempo, descarga escenas y elimina archivos de prueba. Las funciones `internal` permiten dirigir operaciones para verificar una regla concreta.

### 20.2 Inventario de pruebas por archivo

| Archivo | Casos declarados | Qué permite afirmar sobre su cobertura |
|---|---:|---|
| `AdvancedBlessingTests.cs` | 12 | Ofertas reproducibles/excluyentes, Vigor, Eco, combinaciones, cancelación y ofertas aplazadas |
| `BlessingTests.cs` | 8 | Escarcha, Paso, UI de elección, combinaciones y limpieza al morir/abandonar/finalizar |
| `CombatTests.cs` | 7 | Arco, equipos, paredes, daño único, movimiento, esquiva parcial y navegación |
| `EndingTests.cs` | 5 | Inscripción obligatoria, hueco real, secuencia del sello, fallo de escritura y derrota previa |
| `EnemyBehaviorTests.cs` | 12 | Proyectiles rápidos, aliados, dirección fija, cargas, patrones, recuperación y pinchos |
| `FeedbackTests.cs` | 9 | Banco, cantidades reales, sonidos de eventos, mezcla, pausa, ajustes y límites de efectos |
| `GenerationTests.cs` | 8 | Cien semillas, diseños, conectividad, requisitos, llegadas, revisitas y recorrido completo |
| `HealingTests.cs` | 6 | Tope de salud, no revivir, contacto, consumo, revisitas y colocación |
| `MenuTests.cs` | 12 | Navegación con botones/Esc, continuación, confirmaciones, créditos, pausa por foco y scroll |
| `PacingTests.cs` | 1 | Margen de llegada y avisos espaciados que siguen pudiendo solaparse |
| `PermanentDamageTests.cs` | 3 | Compra desde UI, bonus con Filo/Eco y fallo/reintento de disco |
| `ProgressTests.cs` | 18 | Compras, niveles, compatibilidad, respaldo, validación y operaciones sin cambios parciales |
| `RunCycleTests.cs` | 7 | Ciclo integrado, recogidas, revisitas, derrota, abandono, recarga y botones en pausa |
| `SpikeTrapTests.cs` | 4 | Fases, daño único, esquiva, reentrada y no saltarse el aviso |
| `SplashTests.cs` | 4 | Título, tres segundos reales, omisión sin acción doble y progreso dañado |
| `StoryTests.cs` | 4 | Prólogo, fragmentos, persistencia, lector ante fallos y diario |
| **Total** | **120** | Casos declarados, incluidos parámetros de TestCase |

`ProgressTests.cs` tiene dos métodos parametrizados que aportan dos casos cada uno. Por eso contar nombres de funciones no da exactamente el número de casos.

### 20.3 Dos utilidades que también son C#

`BlessingSeeds.cs` busca semillas que produzcan las ofertas que necesita un escenario. No fuerza una bendición saltándose la lógica: pregunta al generador real hasta encontrar una semilla adecuada. Permite repetir pruebas de Filo, Escarcha o Paso con las reglas de oferta normales.

`RunTestNavigation.cs` entra por el flujo real de menús, encuentra un camino BFS entre salas del plan, usa sus portales y completa requisitos intermedios. Su función `Clear()` derrota enemigos mediante daño muy alto para centrarse en navegación y estado.

**Límite crucial:** esos recorridos prueban que el final es accesible bajo las reglas y conexiones, pero no equivalen a que una persona haya vencido todos los encuentros jugando normalmente. Tampoco miden cuánto tarda ni si el combate resulta divertido.

### 20.4 Evidencia disponible y verificación de hoy

El README más reciente registra **120 PlayMode superadas**, compilación Linux y prueba de arranque de ocho segundos sin errores detectados. Los 120 casos declarados del código coinciden con esa cifra. Esta guía ha verificado estáticamente su presencia y contenido; **no vuelve a certificar su ejecución**.

Las cifras 74, 77, 84, 112, 114, 118 y 119 del mismo README corresponden a etapas anteriores. No son siete baterías independientes que haya que sumar. La cifra actual documentada es la más reciente: 120.

`Presentation/PRUEBA_DE_JUEGO.md` propone al menos tres personas, incluida una ajena al proyecto, y sesiones de 30–45 minutos como reserva inicial. Pide registrar tiempos reales, muertes, bendiciones, inversiones, legibilidad, controles, narrativa y frustraciones. No contiene resultados humanos cumplimentados.

La aceptación final requiere probar el paquete en el equipo de destino, revisar audio/visual, completar recorridos y resolver incidencias. Compilar o arrancar sin gráficos no acredita esa aceptación.

### 20.5 Dónde mirar en Unity

Para revisar las pruebas desde el editor, abrir la ventana de Test Runner y seleccionar PlayMode; localizar el ensamblado `ElUltimoDescenso.Tests`. Ejecutar la batería es una operación distinta de abrir el juego o llamar a `VerifyAndBuild`. Antes de presentar resultados nuevos habría que guardar la salida con revisión y fecha probadas.

<a id="capitulo-21"></a>

## 21. Tabla práctica de ajustes: dónde tocar y qué cambia

Los cambios siguientes son explicaciones para estudiar y trabajar después; no se han aplicado durante la elaboración de esta guía. Al editar, distinguir **dato serializado**, **constante de código** y **dato construido por herramienta**.

| Quiero ajustar… | Dónde está realmente | Consecuencia y qué revisar |
|---|---|---|
| Velocidad de Björn | `Bjorn.prefab` → PlayerController → speed | Cambia tiempos de posicionamiento y distancia recorrida por segundo |
| Distancia de esquiva | dodgeSpeed × dodgeDuration en ese componente | Revisar paredes, llegadas y equilibrio con avisos |
| Protección de esquiva | invulnerableDuration | Cambia ventana segura; no tiene que cubrir toda la duración |
| Espera entre esquivas | dodgeRecovery; Paso aplica ×0,6 | Afecta frecuencia, no distancia de cada esquiva |
| Lentitud al golpear | attackMoveMultiplier | Modifica movimiento durante la fase activa del hacha |
| Daño/alcance/arco del hacha | Bjorn.prefab → MeleeAttack | Cambia objetivos posibles y número de golpes necesarios |
| Cadencia del hacha | MeleeAttack.duration + recovery | Cambia frecuencia y tiempo bloqueado para esquiva |
| Salud inicial/reiniciada | Health del prefab y `ProgressService.MaximumHealth` | La sesión restaura usando el servicio: editar solo el prefab no garantiza cambiar la base de campaña |
| Vida de enemigos | Health de cada prefab | Debe compararse con daño base, Filo y compras |
| Daño melee o carga enemigo | MeleeAttack.damage de su prefab | La carga lee el mismo Damage; vigía/oleada usan daño del proyectil |
| Daño a distancia | EnemyProjectile.damage del prefab correspondiente | No basta con editar el MeleeAttack del vigía |
| Aviso frontal/disparo | EnemyController.preparation | La dirección se fija al empezar; revisar tiempo de reacción |
| Aviso de carga | chargePreparation | Distinto del aviso frontal |
| Aviso de oleada | 1,2 en `EnemyController.Prepare()` | Es un literal de código, no el campo preparation del prefab |
| Velocidad/distancia de carga | chargeSpeed y chargeDistance | Revisar ancho de barrido, paredes y Escarcha |
| Recuperación de jefe | recovery del controlador y +0,4 de RecoveryDuration | La duración especial es suma, no otro campo independiente |
| Distancia de tiro | firingRange | Afecta decisión del vigía y largo de aviso |
| Velocidad/vida de proyectil | EnemyProjectile.speed/lifetime | Cambia duración del peligro; en oleada también cuándo el jefe empieza a recuperarse |
| Margen inicial de sala | EntryBreathingRoom = 0,8 en RoomController | Solo retrasa el primer aviso, no el movimiento |
| Espaciado de avisos | AttackWarningSpacing = 0,35 | Cambia presión grupal sin convertirla en turnos |
| Fases/daño de pinchos | Campos de SpikeTrap | Se generan por código: editar una instancia en Play no persiste para el siguiente intento |
| Distribución de obstáculos | Layout00–11 en Inspector | Revisar rutas, puntos de llegada, recompensas y tamaño de rejilla |
| Enemigos por encuentro | `RunPlan.Create()` | Se mantiene separado del diseño espacial |
| Probabilidad de bifurcación | `RunPlan.Middle()` | Revisar conectividad, lados y requisitos regionales |
| Cantidad de diseños | Lista de RunGenerator y supuestos de RunPlan | Añadir un asset solo no amplía automáticamente la bolsa de seis por región |
| Tamaño de sala | Builders, escena, cámara y RoomNavigation | Cambio transversal; no basta escalar el suelo |
| Margen tras portal | 2,45 en RunSession.ChangeRoom | Revisar no rebote y no aparición sobre muros/pinchos |
| Alcance de E | InteractionPoint.Radius = 1,8 | Afecta todos los interactivos y validaciones de sesión |
| Moneda por sala | RoomController.memoryReward en la escena | Revisar total del intento y costes de compras |
| Curación | Curacion.prefab → amount = 35 | Afecta las tres instancias salvo override |
| Efectos de bendiciones | RunSession, PlayerController, Health, MeleeAttack y EnemyController | Actualizar también la descripción del catálogo si cambian reglas |
| Costes/niveles permanentes | ProgressService en ProgressStore.cs | Revisar UI, compatibilidad de guardados y pruebas |
| Textos de historia | StoryCatalog.cs | No hace falta mover puertas ni tocar física |
| Guía/controles | PlayerGuide.cs | Mantener coherencia con teclas leídas directamente |
| Distribución del HUD | RunHud.cs | El layout principal se construye por código |
| Escalado UI | RunPanelSettings.asset | Distinguir resolución lógica de tamaño real de ventana |
| Duración de presentación | RunSession.SplashDuration = 3 | Usa segundos reales, no tiempo escalado |
| Volumen de música/efectos | Opciones durante juego | Se guarda por usuario; los predeterminados no sustituyen preferencias existentes |
| Timbre de sonidos | GenerateFeedbackAudio.py y regeneración | Conservar GUID y orden de banco/enum |
| Formato de importación | FeedbackAssetBuilder e importadores | Regenerar audio no sustituye necesariamente todos los ajustes del importer |
| Plataformas y salida | PresentationBuilder | Requiere módulos de destino y probar paquete completo |

### 21.1 Tres errores típicos al ajustar

**Cambiar una cifra en el builder y esperar verla en el prefab existente.** Muchos prefabs se crean solo si no existen. Inspeccionar el recurso guardado o actualizarlo de forma explícita.

**Editar durante Play y esperar persistencia.** Las instancias y geometría del intento son temporales. Las ediciones deben hacerse en assets/escena o en sus fuentes de generación fuera del modo de juego.

**Cambiar reglas sin cambiar textos.** `BlessingCatalog`, `PlayerGuide`, HUD, README y GDD pueden describir cifras antiguas. La implementación debe tener prioridad al diagnosticar, pero hay que mantener documentación y UI coherentes al entregar.

<a id="capitulo-22"></a>

## 22. Cómo reconstruir la arquitectura desde cero

No es una receta de cada clic del editor, sino el orden de dependencias que permite reproducir este juego entendiendo qué aporta cada parte.

### 22.1 Base técnica y primer combate

Crear un proyecto 2D con URP, Input System y Test Framework, compartiendo revisión exacta y control de versiones. Preparar un sprite cuadrado, otro circular y material unlit. Construir una habitación delimitada con SpriteRenderer y BoxCollider2D, cámara ortográfica y un listener.

Crear el actor con Rigidbody2D cinemático, collider circular y `Health`. Añadir `ActorMotor` para resolver trayectos sólidos. Añadir `MeleeAttack` para consultas de alcance, ángulo, facción y visión. Por último conectar `PlayerController` a esos componentes. En este punto se puede probar movimiento, hacha y esquiva sin economía.

Hacer el enemigo con los mismos componentes base y un controlador de estados. Separar persecución, aviso, ejecución y recuperación antes de multiplicar tipos. Añadir navegación solo cuando los obstáculos hagan insuficiente perseguir en línea recta. Guardar ambos como prefabs para reutilizarlos.

### 22.2 Pasar del laboratorio a un ciclo

Introducir `RoomController` como dueño de enemigos, puertas y recompensas. Hacer que el evento de muerte del último enemigo abra salidas una sola vez. Mantener estado de visitada/superada y consumo de recursos para permitir regresar sin duplicación.

Crear `RunSession` para coordinar muerte, base y cambio de sala; mantener jugador/cámara y activar una habitación cada vez. Añadir interacciones con una interfaz común y validar dueño, distancia y modo. Esto deja una base para sumar altares, textos y sello sin copiar la búsqueda de interacción.

### 22.3 Añadir variación controlada

Separar identidad lógica de diseño físico. Guardar distribuciones en ScriptableObjects. Generar un `RunPlan` reproducible con una semilla, enlaces recíprocos y orden narrativo garantizado. Después usar un componente para construir ese plan en las habitaciones.

Comprobar rutas y entradas en todos los diseños antes de ampliar el contenido. Introducir requisitos regionales para que una bifurcación permita elegir orden sin saltarse encuentros.

### 22.4 Progresión y narrativa

Separar progreso permanente de estado de intento. Crear servicio de compras y almacenamiento antes de dar recompensas desde UI. Guardar una copia modificada y aplicar el resultado al juego solo si la escritura tiene éxito.

Añadir bendiciones como modificadores temporales compatibles. Mantener una función que los elimine todos al finalizar el intento. Para narrativa, centralizar textos y descubrimientos; distinguir lo opcional del requisito de avance y el final voluntario.

### 22.5 Interfaz, feedback y entrega

La UI debe representar el estado de sesión y pedir acciones a sus métodos. Los modales paran el mundo y guardan su origen para volver correctamente. El feedback escucha eventos reales, sin convertir sonido/animación en fuente de reglas.

Por último añadir sonido, efectos limitados y opciones, automatizar creación/compilación repetitiva y preparar pruebas de reglas más sesiones humanas. El arte definitivo puede reemplazar a las figuras conservando los componentes que deciden combate, pero habrá que conectar las animaciones a las fases para que comuniquen lo mismo que la lógica.

<a id="capitulo-23"></a>

## 23. Cinco recorridos explicados de principio a fin

### 23.1 «Mantengo clic y alcanzo a un errante»

Input System informa botón pulsado → `PlayerController.Update` calcula apuntado y solicita `TryAttack` → el arma comprueba que está lista → fija tiempos → emite sonido Swing → `Resolve` busca objetivos → descarta aliados y fuera de arco → comprueba pared → `Health.TakeDamage(25)` deja al errante en 50/75 → publica eventos → `ActorFeedback` pide sonido/número y destello → el HUD/ejes visuales muestran los resultados. Si había Eco, queda programada otra consulta en el lugar original.

**El área dibujada y el sonido acompañan una decisión de daño ya resuelta.** No se espera a una colisión de un hacha animada.

### 23.2 «Muere el último enemigo de sala 1»

`Health` llega a cero y desactiva colliders → publica Died → `RoomController.CheckCompleted` comprueba toda su lista → marca IsCleared → limpia proyectiles, desarma trampas si hubiera y activa moneda/bendición → publica Completed → `RunSession` actualiza puertas, mensaje y contexto de audio → el jugador recoge moneda por proximidad y elige bendición con E. Vencer y cobrar son dos acciones distintas.

### 23.3 «Compro salud con 30 recuerdos»

Se interactúa con el altar del Valhalla → sesión pasa a Upgrades y pausa → HUD muestra nivel 0, 100→120 y coste 30 → al confirmar la sesión valida modo/base → servicio copia progreso, resta 30 y sube nivel → almacén escribe temporal y reemplaza → servicio acepta copia → sesión restaura 120/120 y vuelve a Playing → suena compra. Si falla el disco, todo queda sin gasto ni mejora y el panel permite reintentar.

### 23.4 «Muero con Filo y 45 recuerdos»

Un daño aceptado deja Björn a cero → sesión escucha Died → limpia bendiciones → activa Defeat y pausa → muestra que se conserva lo permanente → al regresar reinicia las salas y la salud de base más niveles → reaplica daño comprado → entra en Valhalla. Quedan 45 recuerdos y las compras; no queda Filo, la salud actual anterior ni el mapa del intento.

### 23.5 «Entro de nuevo en una sala superada»

La puerta lleva a la misma instancia lógica → se activa su raíz → `Enter` ve que ya fue visitada y no instancia enemigos → conserva IsCleared y banderas de consumo → las recompensas no recogidas siguen disponibles y las consumidas no vuelven → las puertas reflejan requisitos globales actualizados. No se genera otro layout hasta iniciar un intento nuevo.

<a id="capitulo-24"></a>

## 24. Diferencias entre GDD, implementación y trabajo pendiente

El GDD es un diseño inicial revisado en octubre. El código y README evolucionaron después. Estas diferencias son explicables y conviene conocerlas para no presentar una previsión como una funcionalidad terminada.

| Tema | GDD / propuesta | Implementación local revisada |
|---|---|---|
| Unity | 6.3 LTS | ProjectVersion registra 6000.4.8f1 |
| Menú | Nueva/Continuar en principal | Principal con Jugar, Opciones, Créditos y Salir; selección en submenú |
| Arte | Conceptos detallados de personajes y escenarios | Figuras geométricas; conceptos documentales fuera del runtime |
| Narrativa | Textos y diálogos pendientes de redactar | Catálogo completo de prólogo, fragmentos, inscripción y reencuentro |
| Reencuentro | Ilustraciones/retratos con texto como propuesta | Panel textual, sin animación de Sigrid |
| HUD | Boceto con iconos y posiciones orientativas | Información principalmente textual con árbol UI Toolkit |
| Transición | Se propone una transición breve | Cambio de raíces y recolocación; sin fundido visual implementado en ese flujo |
| Mando/reasignación | Pendiente de valorar | Mecánicas con teclado/ratón leídos directamente |
| Recompensa final | Se dice que no hay recompensa de combate posterior | El jefe deja 75 recuerdos antes del sello; no hay combate tras romperlo |
| Pruebas | Criterios previstos | 120 casos y resultados previos documentados; pruebas humanas pendientes |
| Entrega | Fecha final prevista 22/12/2026 | Candidato técnico, no aceptación final certificada |

El GDD asigna inicialmente a Carlos personaje/combate; Iris enemigos; Pablo niveles/progresión; Enrique interfaz/audiovisual. Lo presenta como reparto inicial ajustable y colaboración en diseño, pruebas y recursos. La pantalla actual de créditos muestra los cuatro nombres como equipo sin funciones exclusivas. La guía explica el conjunto, pero no permite atribuir autoría individual de cada cambio solo a partir de esos créditos o de mensajes de commit «main».

Al actualizar el GDD habría que reflejar editor real, menú actual, cifras elegidas, estado de textos y límites del acabado. Esta guía no modifica el GDD original ni supone que ya se hayan acordado nuevos compromisos de equipo.

<a id="capitulo-25"></a>

## 25. Preguntas probables del profesor y respuestas para practicar

### Concepto, estructura y recursos

**¿Qué diferencia vuestro juego de un combate de habitaciones genérico?**

El ciclo de muerte y mejora se vincula con la historia: Björn vuelve al Valhalla, pero para quedarse con Sigrid debe renunciar a ese retorno. La mecánica repetitiva y el desenlace cuentan la misma idea.

**¿Cuántos niveles hay? ¿Y cuántas escenas?**

Hay dos regiones de combate y Valhalla como base. El descenso usa quince habitaciones regionales más base, dentro de una sola escena principal. Hay otra escena de laboratorio; las otras dos son ejemplo/plantilla.

**¿Cómo habéis hecho las escenas?**

Con herramientas de editor que crean objetos, componentes, prefabs y referencias y guardan el resultado. En ejecución se generan las distribuciones del intento y los enemigos, sin reconstruir toda la escena desde cero por puerta.

**¿Todo el arte que vemos en el GDD está en el juego?**

No está integrado como arte jugable. Son conceptos provisionales identificados con su procedencia. El juego usa sprites geométricos y líneas para validar reglas y legibilidad.

**¿Habéis hecho animaciones?**

Hay cambios de color, trazos, números y pulsos programados, pero no clips de animación ni Animator de personajes definitivos en los archivos versionados.

**¿Por qué usar prefabs?**

Permiten reutilizar actores con sus componentes y valores coherentes. La sala instancia la plantilla del enemigo requerido y le asigna objetivo y dueño.

**¿Para qué sirven los ScriptableObjects?**

Separan datos reutilizables de la escena: guardan diseños de sala y referencias del banco sonoro. Permiten editar distribuciones sin cambiar el algoritmo.

### Generación y navegación

**¿Es generación procedural de habitaciones completamente nuevas?**

Es generación por selección y combinación: cinco de seis layouts por región, composiciones controladas, orden y conexiones compatibles. Las posiciones de cada layout se han diseñado previamente.

**¿Podría salir un mapa imposible?**

La construcción utiliza enlaces recíprocos y una estructura que conserva introducciones, jefes e inscripción. Hay pruebas de cien semillas y de accesibilidad de los doce layouts. Esas comprobaciones cubren los escenarios probados; al ampliar diseños hay que volver a validar.

**¿Las bifurcaciones permiten evitar enemigos?**

Permiten elegir orden, pero los accesos regionales exigen completar los cinco combates. Si falta una rama, el portal indica cuántos encuentros quedan.

**¿Qué algoritmo de caminos usáis?**

Dentro de sala, BFS sobre una rejilla pequeña de cuatro vecinos; el enemigo usa primero camino directo si está libre. No usamos A* ni NavMesh para esa lógica.

**¿Por qué no reaparecen enemigos al volver?**

Se conserva la instancia y el estado de la sala durante el intento. Solo se instancia al entrar por primera vez; el reinicio ocurre al generar un nuevo descenso.

### Combate

**¿Cómo detecta un golpe el hacha?**

Consulta circular, filtro de facción y ángulo, deduplicación por Health y línea de visión. Después pide daño al componente de salud. Puede golpear varios objetivos válidos.

**¿Por qué el ataque no atraviesa un pilar?**

La consulta de visión comprueba sólidos entre origen y objetivo y descarta el impacto aunque esté dentro del radio.

**¿Por qué no se duplica el daño con varios colliders?**

Se utiliza un HashSet de componentes Health ya evaluados en esa resolución, además de protección temporal de salud.

**¿La esquiva da invulnerabilidad todo el tiempo?**

Dura 0,24 s, pero protege aproximadamente los primeros 0,15. Luego hay recuperación de 0,65, o 0,39 con Paso. Pasa por actores, pero el motor sigue barriendo paredes.

**¿El jugador puede esquivar mientras ataca?**

No inicia una esquiva durante la fase activa del hacha, 0,18 s. Tampoco golpea durante una esquiva. La recuperación del arma y la fase activa son conceptos distintos.

**¿Los enemigos hacen daño por contacto?**

No por el cuerpo en movimiento normal. Lo causan sus golpes, proyectiles, cargas o pinchos según las reglas específicas.

**¿Qué inteligencia artificial tienen?**

Estados de persecución, preparación, ejecución, recuperación y derrota. Cada tipo decide un patrón; fija dirección al avisar y utiliza navegación si hay obstáculos.

**¿La ventana de contraataque aumenta el daño al jefe?**

No añade multiplicador. El jefe queda estacionario y sin lanzar otro ataque durante su recuperación; esa es la oportunidad.

**¿Cómo se puede evitar la oleada final?**

El jefe dibuja el hueco antes de lanzar seis proyectiles de un abanico con tres direcciones omitidas. Hay que reposicionarse hacia ese hueco; el jefe espera a que desaparezca la oleada antes de recuperar.

### Progresión, narrativa y audio

**¿Qué conserváis al morir?**

Moneda recogida, niveles de salud y daño y descubrimientos. Se pierde el estado del descenso y las bendiciones. La salud se restaura al regresar a base.

**¿Cómo evitáis perder dinero si falla una compra?**

Modificamos una copia de datos y la guardamos antes de aceptar la operación y aplicar atributos. Si falla el disco, no se sustituye el estado ni se concede la compra.

**¿Qué hace Continuar?**

Lee progreso permanente y empieza en Valhalla. No guarda un descenso a medias.

**¿Los recuerdos de historia son la moneda?**

Son sistemas distintos: moneda dorada por contacto y fragmentos azulados con E. Los fragmentos no se gastan ni conceden dinero.

**¿Cómo se combinan las bendiciones?**

Se aplican modificadores independientes. Filo suma daño, Eco calcula la mitad del total y Escarcha se aplica si un impacto causa daño. No se repite la misma bendición.

**¿Se puede ganar solo matando al jefe?**

La victoria de combate habilita el sello. El jugador debe acercarse y confirmar la renuncia. El reencuentro ocurre después y se guarda el final.

**¿De dónde sale el audio?**

De un generador propio Python que sintetiza 29 efectos y dos músicas de 16 s. Un banco los relaciona con eventos del juego; las fuentes tienen prioridades y límites.

**¿Silenciar o reducir efectos quita información necesaria?**

Se pueden silenciar sonidos y quitar impactos decorativos, pero los avisos visuales de ataques y pinchos siguen activos.

### Calidad y estado

**¿Cómo lo habéis probado?**

El repositorio declara 120 casos con pruebas de componentes, persistencia, entrada, interfaz y ciclo. El README registra su ejecución previa. Las pruebas de recorrido eliminan enemigos con ayudas; queda validar dificultad y experiencia con personas.

**¿Está terminado?**

El ciclo y los sistemas principales están implementados como prototipo funcional. Faltan arte/animaciones definitivos, revisión de la documentación y aceptación visual, sonora y jugable del paquete de presentación.

<a id="capitulo-26"></a>

## 26. Guion de explicación y repaso para esta noche

### 26.1 Explicación de aproximadamente dos minutos

«El Último Descenso es un roguelite cenital para un jugador. Björn abandona el Valhalla para reunirse con Sigrid en Hel. El retorno tras morir explica el ciclo de intentos, y el final consiste en renunciar voluntariamente a él.

Tenemos una escena principal con base y habitaciones que se activan de una en una. El recorrido combina cinco diseños de seis disponibles por región, con conexiones y encuentros variables, conservando la progresión y la inscripción antes del jefe final.

El jugador se mueve y apunta de forma independiente. El hacha usa consultas de radio, ángulo y visibilidad; la esquiva tiene invulnerabilidad parcial. Los enemigos comparten una máquina de estados y se diferencian por patrones y parámetros. Hay tres básicos y dos guardianes.

Las recompensas permiten elegir tres bendiciones temporales durante el descenso y comprar mejoras permanentes de salud y daño. El guardado separa ambos tipos de progreso y confirma escrituras antes de conceder compras o recursos.

La interfaz, el diario y el sonido están integrados. Los gráficos son provisionales y tenemos herramientas de construcción y pruebas automatizadas. El siguiente trabajo es sustituir el arte, observar partidas humanas y validar el ejecutable en el equipo de presentación».

### 26.2 Recorrido de estudio sugerido

1. **Orientarse:** concepto, distinción escena/habitación/layout/prefab y mapa de componentes.
2. **Jugar conscientemente:** observar un aviso, un golpe, una esquiva y un portal; asociarlos con sus clases.
3. **Inspeccionar:** abrir Bjorn, un enemigo, Layout00, RunSession, RunGenerator y UIDocument. Identificar datos frente a código.
4. **Explicar sin leer:** atacar, terminar sala, comprar, morir, continuar y romper sello.
5. **Practicar preguntas:** priorizar las respuestas del capítulo 25 que todavía cueste justificar.

Para la presentación, llevar una copia completa del ejecutable adecuado al sistema y probarla en ese ordenador. Usar Continuar si se quiere conservar progreso; Nueva partida lo sustituye tras confirmar. No cambiar cifras de equilibrio la víspera sin tiempo para comprobar sus efectos.

### 26.3 Ideas que deberían quedar memorizadas

- Una escena principal; dieciséis habitaciones por intento contando base; dos regiones de combate.
- Doce layouts de combate disponibles, diez elegidos por descenso; las conexiones no eliminan requisitos.
- 100 de salud y 25 de daño base; la salud/daño permanente tiene cinco niveles independientes.
- Esquiva 0,24 s, protección 0,15 y recuperación 0,65; Paso solo reduce la recuperación.
- Cinco enemigos configurados en una IA común; acorazado es básico, no jefe.
- Cinco bendiciones posibles y tres elecciones; moneda/historia no son lo mismo.
- 340 recuerdos disponibles si se recoge todo; 450 y 600 para completar salud/daño.
- El daño del hacha se decide por geometría y visión, no por una animación que choque.
- Se guarda progreso permanente, no el descenso en curso; se escribe antes de conceder.
- Arte geométrico provisional, audio sintetizado, final textual y aceptación humana pendiente.


<a id="apendices"></a>

## Apéndice A. Índice de los 55 archivos C# y sus tipos

Las carpetas de esta tabla son relativas a `Assets/_Game`. La última columna indica la longitud del archivo; un archivo puede definir clases auxiliares, estructuras o enums además de su tipo principal. La explicación de comportamiento está en los capítulos correspondientes.

| Archivo | Tipos declarados | Líneas del archivo |
|---|---|---:|
| `Editor/FeedbackAssetBuilder.cs` | `FeedbackAssetBuilder` | 25 |
| `Editor/PresentationBuilder.cs` | `PresentationBuilder` | 48 |
| `Editor/PrototypeSceneBuilder.cs` | `PrototypeSceneBuilder` | 150 |
| `Editor/RunSceneBuilder.cs` | `RunSceneBuilder` | 460 |
| `Scripts/AssemblyInfo.cs` |  | 2 |
| `Scripts/Characters/ActorMotor.cs` | `ActorMotor` | 59 |
| `Scripts/Characters/EnemyController.cs` | `EnemyKind`, `CustodianPattern`, `EnemyController`, `Phase` | 246 |
| `Scripts/Characters/PlayerController.cs` | `PlayerController` | 109 |
| `Scripts/Characters/RoomNavigation.cs` | `RoomNavigation` | 60 |
| `Scripts/Combat/EnemyProjectile.cs` | `EnemyProjectile` | 56 |
| `Scripts/Combat/Health.cs` | `Faction`, `Health` | 74 |
| `Scripts/Combat/MeleeAttack.cs` | `MeleeAttack`, `PendingEcho` | 128 |
| `Scripts/Feedback/FeedbackBank.cs` | `FeedbackCue`, `FeedbackBank` | 19 |
| `Scripts/Feedback/GameFeedback.cs` | `GameFeedback`, `Settings`, `Popup`, `Ring` | 247 |
| `Scripts/Generation/RoomLayout.cs` | `RoomObstacle`, `RoomLayout` | 20 |
| `Scripts/Generation/RunGenerator.cs` | `RunGenerator` | 40 |
| `Scripts/Generation/RunPlan.cs` | `DoorSide`, `RunPlan`, `Link` | 82 |
| `Scripts/Progression/BlessingCatalog.cs` | `BlessingKind`, `BlessingCatalog` | 55 |
| `Scripts/Progression/PlayerGuide.cs` | `PlayerGuide` | 8 |
| `Scripts/Progression/ProgressStore.cs` | `ProgressData`, `ProgressStore`, `ProgressService` | 158 |
| `Scripts/Progression/RunSession.cs` | `RunMode`, `RunSession` | 528 |
| `Scripts/Progression/StoryCatalog.cs` | `StoryFragmentId`, `StoryCatalog` | 36 |
| `Scripts/Prototype/ActorFeedback.cs` | `ActorFeedback` | 48 |
| `Scripts/Prototype/CombatPrototype.cs` | `CombatPrototype` | 56 |
| `Scripts/Prototype/PrototypeVisuals.cs` | `PrototypeVisuals` | 40 |
| `Scripts/Prototype/RunHud.cs` | `RunHud` | 356 |
| `Scripts/Rooms/BindingSeal.cs` | `BindingSeal` | 13 |
| `Scripts/Rooms/BlessingAltar.cs` | `BlessingAltar` | 24 |
| `Scripts/Rooms/HealingPickup.cs` | `HealingPickup` | 19 |
| `Scripts/Rooms/InteractionPoint.cs` | `InteractionPoint` | 12 |
| `Scripts/Rooms/MemoryFragment.cs` | `MemoryFragment` | 15 |
| `Scripts/Rooms/MemoryPickup.cs` | `MemoryPickup` | 22 |
| `Scripts/Rooms/NarrativeShrine.cs` | `NarrativeShrine` | 13 |
| `Scripts/Rooms/RoomController.cs` | `RoomController` | 195 |
| `Scripts/Rooms/RoomDoor.cs` | `RoomDoor` | 53 |
| `Scripts/Rooms/SpikeTrap.cs` | `SpikeTrap`, `Phase` | 63 |
| `Scripts/Rooms/UpgradeAltar.cs` | `UpgradeAltar` | 8 |
| `Tests/PlayMode/AdvancedBlessingTests.cs` | `BlessingOfferTests`, `EchoTests`, `AdvancedBlessingTests` | 252 |
| `Tests/PlayMode/BlessingSeeds.cs` | `BlessingSeeds` | 29 |
| `Tests/PlayMode/BlessingTests.cs` | `BlessingTests` | 200 |
| `Tests/PlayMode/CombatTests.cs` | `CombatTests` | 178 |
| `Tests/PlayMode/EndingTests.cs` | `EndingTests` | 163 |
| `Tests/PlayMode/EnemyBehaviorTests.cs` | `ProjectileTests`, `UmbralTests` | 253 |
| `Tests/PlayMode/FeedbackTests.cs` | `FeedbackTests` | 196 |
| `Tests/PlayMode/GenerationTests.cs` | `RunPlanTests`, `GenerationTests` | 208 |
| `Tests/PlayMode/HealingTests.cs` | `HealthHealingTests`, `HealingTests` | 141 |
| `Tests/PlayMode/MenuTests.cs` | `MenuTests` | 277 |
| `Tests/PlayMode/PacingTests.cs` | `PacingTests` | 75 |
| `Tests/PlayMode/PermanentDamageTests.cs` | `PermanentDamageTests` | 99 |
| `Tests/PlayMode/ProgressTests.cs` | `ProgressTests` | 172 |
| `Tests/PlayMode/RunCycleTests.cs` | `RunCycleTests` | 198 |
| `Tests/PlayMode/RunTestNavigation.cs` | `RunTestNavigation` | 74 |
| `Tests/PlayMode/SpikeTrapTests.cs` | `SpikeTrapTests` | 57 |
| `Tests/PlayMode/SplashTests.cs` | `SplashTests` | 97 |
| `Tests/PlayMode/StoryTests.cs` | `StoryTests` | 127 |

## Apéndice B. Datos físicos exactos de los doce diseños

Cada obstáculo se expresa como **centro (x, y); tamaño (ancho, alto)**, en unidades de mundo. No hace falta memorizar estas coordenadas: permiten reconstruir cada diseño y localizarlo en el Inspector. Todos conservan el marco de habitación común.

### Layout00: Patio partido

Región 1.

| Obstáculo | Centro (x; y) | Tamaño (ancho; alto) |
|---:|---|---|
| 1 | (-2,4; 2,2) | (1,2; 1,8) |
| 2 | (2,4; -2,2) | (1,2; 1,8) |

Puntos de aparición: (5; 2,8), (5; -2,8), (4; 0). Pinchos: ninguno.

### Layout01: Columnata

Región 1.

| Obstáculo | Centro (x; y) | Tamaño (ancho; alto) |
|---:|---|---|
| 1 | (-2,8; 2,5) | (1,1; 1,1) |
| 2 | (2,8; 2,5) | (1,1; 1,1) |
| 3 | (-2,8; -2,5) | (1,1; 1,1) |
| 4 | (2,8; -2,5) | (1,1; 1,1) |

Puntos de aparición: (5; -2,8), (5; 2,8), (-4; 0). Pinchos: ninguno.

### Layout02: Muros quebrados

Región 1.

| Obstáculo | Centro (x; y) | Tamaño (ancho; alto) |
|---:|---|---|
| 1 | (-3; 2) | (3; 0,6) |
| 2 | (3; -2) | (3; 0,6) |

Puntos de aparición: (5; 2,8), (5; -2,8), (4; 0). Pinchos: ninguno.

### Layout03: Dos bastiones

Región 1.

| Obstáculo | Centro (x; y) | Tamaño (ancho; alto) |
|---:|---|---|
| 1 | (-2,8; -2) | (1,6; 2,2) |
| 2 | (2,8; 2) | (1,6; 2,2) |

Puntos de aparición: (5; -2,8), (5; 2,8), (-4; 0). Pinchos: ninguno.

### Layout04: Patio de esquinas

Región 1.

| Obstáculo | Centro (x; y) | Tamaño (ancho; alto) |
|---:|---|---|
| 1 | (-3,3; 2,8) | (1,8; 0,9) |
| 2 | (3,3; -2,8) | (1,8; 0,9) |
| 3 | (-2; -1,8) | (0,7; 0,7) |
| 4 | (2; 1,8) | (0,7; 0,7) |

Puntos de aparición: (5; 2,8), (5; -2,8), (4; 0). Pinchos: ninguno.

### Layout05: Paso abierto

Región 1.

| Obstáculo | Centro (x; y) | Tamaño (ancho; alto) |
|---:|---|---|
| 1 | (-2; 2,8) | (0,8; 2,2) |
| 2 | (2; -2,8) | (0,8; 2,2) |

Puntos de aparición: (5; -2,8), (5; 2,8), (-4; 0). Pinchos: ninguno.

### Layout06: Bastiones de Hel

Región 2.

| Obstáculo | Centro (x; y) | Tamaño (ancho; alto) |
|---:|---|---|
| 1 | (-2,6; 1,8) | (1,2; 1,6) |
| 2 | (2,6; -1,8) | (1,2; 1,6) |

Puntos de aparición: (5; 2,8), (5; -2,8), (4; 0). Pinchos: (-4; -2,8), (2,6; 3,5).

### Layout07: Columnas heladas

Región 2.

| Obstáculo | Centro (x; y) | Tamaño (ancho; alto) |
|---:|---|---|
| 1 | (-2,8; 1,8) | (1; 1) |
| 2 | (2,8; 1,8) | (1; 1) |
| 3 | (-2,8; -1,8) | (1; 1) |
| 4 | (2,8; -1,8) | (1; 1) |

Puntos de aparición: (5; -2,8), (5; 2,8), (-4; 0). Pinchos: (-4; 3,4), (2; -3,5).

### Layout08: Corredores rotos

Región 2.

| Obstáculo | Centro (x; y) | Tamaño (ancho; alto) |
|---:|---|---|
| 1 | (-3; 2) | (2; 0,6) |
| 2 | (3; -2) | (2; 0,6) |

Puntos de aparición: (5; 2,8), (5; -2,8), (4; 0). Pinchos: (-3; -3,4), (3; 3,4).

### Layout09: Piedras escalonadas

Región 2.

| Obstáculo | Centro (x; y) | Tamaño (ancho; alto) |
|---:|---|---|
| 1 | (-2; 2,7) | (0,9; 1,4) |
| 2 | (2; -2,7) | (0,9; 1,4) |

Puntos de aparición: (5; -2,8), (5; 2,8), (-4; 0). Pinchos: (-4; 1,8), (4; -1,8).

### Layout10: Cruce de pinchos

Región 2.

| Obstáculo | Centro (x; y) | Tamaño (ancho; alto) |
|---:|---|---|
| 1 | (-3; 1,8) | (1,2; 1,2) |
| 2 | (3; 1,8) | (1,2; 1,2) |
| 3 | (-3; -1,8) | (1,2; 1,2) |
| 4 | (3; -1,8) | (1,2; 1,2) |

Puntos de aparición: (5; 2,8), (5; -2,8), (4; 0). Pinchos: (-1,8; 3,8), (1,8; -3,8).

### Layout11: Pasos enfrentados

Región 2.

| Obstáculo | Centro (x; y) | Tamaño (ancho; alto) |
|---:|---|---|
| 1 | (-2,5; -2,3) | (1,4; 2,2) |
| 2 | (2,5; 2,3) | (1,4; 2,2) |

Puntos de aparición: (5; -2,8), (5; 2,8), (-4; 0). Pinchos: (-4; 3,5), (4; -3,5).

## Apéndice C. Todos los archivos de configuración del proyecto

Se han leído los ajustes versionados además del código propio. Algunos son valores de plantilla del motor y no representan sistemas implementados por el equipo.

| Archivo en ProjectSettings | Papel |
|---|---|
| `AudioManager.asset` | Ajustes globales de audio del motor; la mezcla propia está en GameFeedback. |
| `ClusterInputManager.asset` | Configuración de entrada de clúster del motor; sin lógica propia de clúster. |
| `DynamicsManager.asset` | Física 3D del motor; el juego usa consultas Physics2D. |
| `EditorBuildSettings.asset` | Lista de escenas del editor y referencia a acciones de entrada. |
| `EditorSettings.asset` | Preferencias compartidas de edición/serialización. |
| `GraphicsSettings.asset` | Configuración gráfica global y recursos del pipeline. |
| `InputManager.asset` | Configuración de entrada heredada; mecánicas propias usan el nuevo Input System. |
| `MemorySettings.asset` | Ajustes de memoria del motor. |
| `MultiplayerManager.asset` | Configuración del motor; no acredita multijugador implementado. |
| `NavMeshAreas.asset` | Áreas NavMesh; navegación propia usa una rejilla BFS. |
| `NetworkManager.asset` | Configuración del motor; sin sistema de red jugable propio. |
| `PackageManagerSettings.asset` | Ajustes del gestor de paquetes. |
| `Physics2DSettings.asset` | Simulación y parámetros de física 2D. |
| `PresetManager.asset` | Gestión de presets del editor. |
| `ProjectSettings.asset` | Player Settings: identidad, versión, pantalla, entrada y plataformas. |
| `ProjectVersion.txt` | Revisión exacta del editor que guarda el proyecto. |
| `QualitySettings.asset` | Niveles de calidad y referencias URP. |
| `ShaderGraphSettings.asset` | Configuración de Shader Graph; sin gráficos de shader propios versionados. |
| `TagManager.asset` | Tags, layers y sorting layers; no se definen categorías jugables propias. |
| `TimeManager.asset` | Paso fijo y límites temporales de simulación. |
| `URPProjectSettings.asset` | Ajustes auxiliares del proyecto URP. |
| `UnityConnectSettings.asset` | Conexión/servicios del editor; sin mecánicas en línea propias. |
| `VFXManager.asset` | Ajustes de Visual Effect Graph; efectos del juego se hacen en C#. |
| `VersionControlSettings.asset` | Integración de control de versiones del editor. |
| `XRSettings.asset` | Configuración XR; el juego propio no implementa VR/XR. |

## Apéndice D. Inventario completo de archivos versionados

Esta lista permite localizar cualquier archivo del estado revisado. Los `.meta` se agrupan por su función común: hay **153**, todos leídos como metadatos de referencia/importación; su nombre corresponde al recurso o carpeta al que acompañan. El resto de archivos se enumera individualmente. Las cachés generadas por Unity, salidas de compilación y temporales de editor no son fuente del juego y no forman parte de este inventario versionado.

### `.`

- `.gitignore`

### `doc`

- `FUENTES_IMAGENES.md`
- `README.md`
- `main.tex`

### `doc/assets`

- `bendicion-cuervo.jpg`
- `bendicion-eco.jpg`
- `bendicion-escarcha.jpg`
- `bendicion-filo.jpg`
- `bendicion-vigor.jpg`
- `enemigo-acorazado.jpg`
- `enemigo-guerrero.jpg`
- `enemigo-vigia.jpg`
- `hades.jpg`
- `hellblade.jpg`
- `isaac.jpg`
- `jefe-custodio.jpg`
- `jefe-vinculo.jpg`
- `nivel-profundidades.jpg`
- `nivel-umbral.jpg`
- `nivel-valhalla.jpg`
- `presentacion-concepto.jpg`
- `protagonistas-concepto.jpg`
- `protagonistas-concepto.png`
- `recurso-altar.jpg`
- `recurso-curacion.jpg`
- `recurso-hacha.jpg`
- `recurso-narrativo.jpg`
- `recurso-pinchos.jpg`
- `recurso-puerta.jpg`
- `recurso-recuerdo.jpg`
- `recurso-sello.jpg`

### `project/El_Ultimo_descenso/Assets`

- `DefaultVolumeProfile.asset`
- `InputSystem_Actions.inputactions`
- `UniversalRenderPipelineGlobalSettings.asset`

### `project/El_Ultimo_descenso/Assets/Scenes`

- `SampleScene.unity`

### `project/El_Ultimo_descenso/Assets/Settings`

- `Lit2DSceneTemplate.scenetemplate`
- `Renderer2D.asset`
- `UniversalRP.asset`

### `project/El_Ultimo_descenso/Assets/Settings/Scenes`

- `URP2DSceneTemplate.unity`

### `project/El_Ultimo_descenso/Assets/_Game/Art/Prototype`

- `Circle.png`
- `RunPanelSettings.asset`
- `RunTheme.tss`
- `Square.png`
- `Unlit.mat`

### `project/El_Ultimo_descenso/Assets/_Game/Audio`

- `Avoid.wav`
- `Blessing.wav`
- `BossDeath.wav`
- `Charge.wav`
- `Collect.wav`
- `Dodge.wav`
- `Door.wav`
- `Echo.wav`
- `Ending.wav`
- `EnemyDeath.wav`
- `EnemyHit.wav`
- `EnemySwing.wav`
- `Heal.wav`
- `MusicAmbient.wav`
- `MusicBoss.wav`
- `PlayerDeath.wav`
- `PlayerHurt.wav`
- `Purchase.wav`
- `RoomClear.wav`
- `Shot.wav`
- `Story.wav`
- `Swing.wav`
- `TrapActive.wav`
- `TrapWarning.wav`
- `Ui.wav`
- `WallHit.wav`
- `WarningCharge.wav`
- `WarningMelee.wav`
- `WarningShot.wav`
- `WarningWave.wav`
- `Wave.wav`

### `project/El_Ultimo_descenso/Assets/_Game/Data/RoomLayouts`

- `Layout00.asset`
- `Layout01.asset`
- `Layout02.asset`
- `Layout03.asset`
- `Layout04.asset`
- `Layout05.asset`
- `Layout06.asset`
- `Layout07.asset`
- `Layout08.asset`
- `Layout09.asset`
- `Layout10.asset`
- `Layout11.asset`

### `project/El_Ultimo_descenso/Assets/_Game/Editor`

- `ElUltimoDescenso.Editor.asmdef`
- `FeedbackAssetBuilder.cs`
- `GenerateFeedbackAudio.py`
- `PresentationBuilder.cs`
- `PrototypeSceneBuilder.cs`
- `RunSceneBuilder.cs`

### `project/El_Ultimo_descenso/Assets/_Game/Prefabs`

- `Bjorn.prefab`
- `Curacion.prefab`
- `CustodioDelUmbral.prefab`
- `GuardianAcorazado.prefab`
- `GuardianDelVinculo.prefab`
- `GuerreroErrante.prefab`
- `OleadaDelVinculo.prefab`
- `ProyectilEspectral.prefab`
- `VigiaEspectral.prefab`

### `project/El_Ultimo_descenso/Assets/_Game/Presentation`

- `PRUEBA_DE_JUEGO.md`

### `project/El_Ultimo_descenso/Assets/_Game`

- `README.md`

### `project/El_Ultimo_descenso/Assets/_Game/Resources`

- `FeedbackBank.asset`

### `project/El_Ultimo_descenso/Assets/_Game/Scenes`

- `CombatPrototype.unity`
- `RunPrototype.unity`

### `project/El_Ultimo_descenso/Assets/_Game/Scripts`

- `AssemblyInfo.cs`
- `ElUltimoDescenso.Runtime.asmdef`

### `project/El_Ultimo_descenso/Assets/_Game/Scripts/Characters`

- `ActorMotor.cs`
- `EnemyController.cs`
- `PlayerController.cs`
- `RoomNavigation.cs`

### `project/El_Ultimo_descenso/Assets/_Game/Scripts/Combat`

- `EnemyProjectile.cs`
- `Health.cs`
- `MeleeAttack.cs`

### `project/El_Ultimo_descenso/Assets/_Game/Scripts/Feedback`

- `FeedbackBank.cs`
- `GameFeedback.cs`

### `project/El_Ultimo_descenso/Assets/_Game/Scripts/Generation`

- `RoomLayout.cs`
- `RunGenerator.cs`
- `RunPlan.cs`

### `project/El_Ultimo_descenso/Assets/_Game/Scripts/Progression`

- `BlessingCatalog.cs`
- `PlayerGuide.cs`
- `ProgressStore.cs`
- `RunSession.cs`
- `StoryCatalog.cs`

### `project/El_Ultimo_descenso/Assets/_Game/Scripts/Prototype`

- `ActorFeedback.cs`
- `CombatPrototype.cs`
- `PrototypeVisuals.cs`
- `RunHud.cs`

### `project/El_Ultimo_descenso/Assets/_Game/Scripts/Rooms`

- `BindingSeal.cs`
- `BlessingAltar.cs`
- `HealingPickup.cs`
- `InteractionPoint.cs`
- `MemoryFragment.cs`
- `MemoryPickup.cs`
- `NarrativeShrine.cs`
- `RoomController.cs`
- `RoomDoor.cs`
- `SpikeTrap.cs`
- `UpgradeAltar.cs`

### `project/El_Ultimo_descenso/Assets/_Game/Tests/PlayMode`

- `AdvancedBlessingTests.cs`
- `BlessingSeeds.cs`
- `BlessingTests.cs`
- `CombatTests.cs`
- `ElUltimoDescenso.Tests.asmdef`
- `EndingTests.cs`
- `EnemyBehaviorTests.cs`
- `FeedbackTests.cs`
- `GenerationTests.cs`
- `HealingTests.cs`
- `MenuTests.cs`
- `PacingTests.cs`
- `PermanentDamageTests.cs`
- `ProgressTests.cs`
- `RunCycleTests.cs`
- `RunTestNavigation.cs`
- `SpikeTrapTests.cs`
- `SplashTests.cs`
- `StoryTests.cs`

### `project/El_Ultimo_descenso/Packages`

- `manifest.json`
- `packages-lock.json`

### `project/El_Ultimo_descenso/ProjectSettings`

- `AudioManager.asset`
- `ClusterInputManager.asset`
- `DynamicsManager.asset`
- `EditorBuildSettings.asset`
- `EditorSettings.asset`
- `GraphicsSettings.asset`
- `InputManager.asset`
- `MemorySettings.asset`
- `MultiplayerManager.asset`
- `NavMeshAreas.asset`
- `NetworkManager.asset`
- `PackageManagerSettings.asset`
- `Physics2DSettings.asset`
- `PresetManager.asset`
- `ProjectSettings.asset`
- `ProjectVersion.txt`
- `QualitySettings.asset`
- `ShaderGraphSettings.asset`
- `TagManager.asset`
- `TimeManager.asset`
- `URPProjectSettings.asset`
- `UnityConnectSettings.asset`
- `VFXManager.asset`
- `VersionControlSettings.asset`
- `XRSettings.asset`

## Apéndice E. Qué se comprobó para elaborar esta guía

- Lectura del código de ejecución, editor, generador de audio y archivos de pruebas.
- Contraste de parámetros con los nueve prefabs y los valores guardados de la escena.
- Análisis de las cuatro escenas, sus componentes, referencias e instancias de prefab.
- Lectura de los doce layouts y de sus coordenadas de obstáculos, apariciones y trampas.
- Lectura de dependencias, ensamblados, metadatos y configuración del proyecto.
- Revisión de cabeceras de los 31 WAV y de la generación/importación del banco.
- Revisión visual conjunta de las imágenes documentales para distinguir conceptos, referencias y recursos jugables.
- Contraste de README, protocolo de aceptación, GDD y código actual.
- Conteo estático de los 120 casos declarados. No se ejecutó de nuevo la batería ni se realizó una nueva aceptación visual, auditiva o jugable.

Las explicaciones de intención se apoyan en comentarios, GDD y reglas observables en el código. No se atribuye autoría individual de cambios ni resultados humanos que el repositorio no documenta. Esta guía describe la revisión indicada al comienzo; si el juego cambia después, sus valores y tablas deberán actualizarse.
