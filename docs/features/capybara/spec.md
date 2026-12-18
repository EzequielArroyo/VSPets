# Capybara — especificación funcional

## Revisión vigente: White como cuarto color

**Estado:** especificación consolidada aprobada. El usuario respondió «Aprobado» a la solicitud de aprobación del contenido consolidado, incluida la participación de White en Random. Esta decisión aprueba los requerimientos y criterios de esta revisión; no acredita implementación ni verificación. La autorización para documentar se conserva de la solicitud original.

Esta revisión prevalece sobre la línea base histórica incluida más abajo para los puntos que modifica. Conserva los identificadores existentes; agrega SC-11 y AC-18 sin renumerarlos. Las aprobaciones y verificaciones históricas corresponden a la paleta de tres colores y no acreditan White. Los criterios cuyo alcance se amplía quedan aprobados por la decisión actual y su verificación actual es cumple, conforme al cierre registrado abajo.

### Objetivo y contexto

Permitir que los usuarios que agregan Capybara elijan White como cuarto color, junto con Brown, LightBrown y Gray, conservando la integración de la especie.

Discovery comprobó que [Capybara](../../../src/Pets/Capybara.cs) comparte la paleta entre `GetPossibleColors()` y `CreateRandom()`, y que el [selector](../../../src/Controls/PetSelectionDialog.xaml.cs) consume esa paleta. [PetColor.White](../../../src/Models/PetEnums.cs) ya existe con valor 1 y Capybara conserva el valor 15. El [renderizador](../../../src/Animation/ProceduralSpriteRenderer.cs) ya define base blanca, acento y contorno gris. Son evidencias estáticas del soporte existente, no validación visual de esta ampliación.

### Alcance y fuera de alcance

Incluye White en la selección explícita, vista previa, alta, estados y tamaños existentes, ocultar/mostrar y guardado/restauración bajo las condiciones actuales. La inclusión en Random queda aprobada en SC-11.

Se conservan Brown como predeterminado, los nombres, velocidad y comportamientos aprobados. No se incorpora Capybara a la elección aleatoria de especie al iniciar. Quedan fuera nuevos colores adicionales, patrones de pelaje, opciones, estados, cambios generales del renderizador para otras especies, cambios del contrato JSON, dependencias, refactorizaciones y correcciones preexistentes. No se amplían garantías ante datos inválidos, archivos corruptos, cierres abruptos o cierre con mascotas ocultas.

### Requerimientos funcionales y no funcionales

| ID | Tipo | Estado y fuente | Definición vigente para esta revisión |
|---|---|---|---|
| SC-02 | Funcional | **Confirmado**: solicitud actual para White; aprobación histórica para colores existentes, Brown predeterminado y nombres. | Admitir exactamente Brown, LightBrown, Gray y White como colores explícitos de Capybara. White es el cuarto color de la lista. Conservar Brown como predeterminado y los nombres aprobados. La elección aleatoria ampliada se define en SC-11. |
| SC-03 | Funcional | **Confirmado**: integración y condiciones de apariencia aprobadas en la línea base, aplicadas al color solicitado. | Mostrar White en la vista previa animada y en la mascota agregada, con la misma figura reconocible, estados y cuatro tamaños existentes. Mantener legibilidad de silueta y rasgos en los temas claro y oscuro de Visual Studio, incluido Tiny. No se define una nueva referencia artística ni valores RGB obligatorios. |
| SC-05 | Funcional | **Confirmado**: contrato histórico de interacciones, conservado para White. | Una Capybara White conserva su color al ocultarse y volver a mostrarse en la misma sesión; mantiene las interacciones existentes. |
| SC-06 | Funcional | **Confirmado**: contrato histórico de persistencia, conservado para White. | Con RememberPets activo y guardado correcto, restaurar una Capybara White con su especie, color, nombre y tamaño, incluso en colecciones mixtas. |
| SC-07 | No funcional | **Confirmado**: línea base y CLAUDE.md. | Preservar datos anteriores, valores numéricos de enums, contrato JSON, net48 y comportamiento de otras mascotas. No exigir reconocimiento de Capybara por versiones anteriores a la especie. |
| SC-08 | Límite funcional | **Confirmado**: exclusión explícita histórica y CLAUDE.md. | Mantener fuera de las candidatas de especie aleatoria al iniciar a Capybara; permitir restaurarla desde datos guardados. |
| SC-09 | Verificación | **Confirmado**: alcance histórico de validación, aplicable a la ampliación. | Incluir White en la validación automatizada de paleta, creación, renderizado y persistencia; acompañarla con revisión visual en Visual Studio. Cubrir pertenencia a la paleta aleatoria ampliada conforme a SC-11. Los resultados anteriores no verifican esta revisión. |
| SC-11 | Funcional | **Confirmado**: aprobación explícita actual del usuario («Aprobado»), incluida la participación de White en Random. | Incluir White entre los colores elegibles de Random para Capybara, junto con los tres actuales. No exigir observar todos los colores en una cantidad fija de intentos ni coincidencia entre vista previa aleatoria y mascota final. |

SC-01, SC-04 y SC-10 permanecen **confirmados** por la aprobación histórica, sin cambios de significado. No se agregan objetivos cuantitativos de rendimiento ni una arquitectura nueva.

### Criterios de aceptación vigentes para la ampliación

Todos los criterios de esta tabla tienen **aprobación aprobado**, sustentada en la respuesta explícita del usuario «Aprobado» al contenido consolidado, y verificación actual según la matriz enlazada al final de esta revisión. La aprobación incluye los escenarios detallados y SC-11. SC-09 se comprueba mediante evidencia automatizada y visual asociada a los criterios pertinentes; leer las pruebas existentes no satisface esa condición.

| ID | Given / When / Then | Requerimientos | Aprobación | Verificación |
|---|---|---|---|---|
| AC-02 | **Given** Capybara y uno de sus cuatro colores explícitos seleccionado, **When** se confirma el alta desde cualquiera de las entradas existentes al selector, **Then** la mascota agregada conserva ese color, incluido White. | SC-01, SC-02, SC-09 | Aprobado | Cumple |
| AC-03 | **Given** Capybara con Random, **When** se elige el color de la vista previa o del alta, **Then** White es elegible junto con Brown, LightBrown y Gray y el resultado pertenece a esos cuatro; no se exige coincidencia entre ambas elecciones ni aparición de todos en un número fijo de intentos. | SC-02, SC-03, SC-09, SC-11 | Aprobado | Cumple |
| AC-04 | **Given** Capybara White seleccionada, **When** transcurre el tiempo en la vista previa, **Then** se muestra blanca y su animación avanza conservando la figura de Capybara. | SC-03, SC-09 | Aprobado | Cumple |
| AC-06 | **Given** Capybara White en cada tamaño existente y temas claro y oscuro, **When** se visualiza, **Then** conserva dimensiones y figura sin recortes involuntarios, con silueta y rasgos distinguibles, incluido Tiny. | SC-03, SC-09 | Aprobado | Cumple |
| AC-08 | **Given** Capybara White activa, **When** entra en cada estado existente, **Then** se representa con el color elegido y responde sin estados nuevos ni errores específicos del color. | SC-03, SC-04, SC-09 | Aprobado | Cumple |
| AC-11 | **Given** RememberPets activo y una colección mixta guardada correctamente con Capybara White, **When** se restaura, **Then** conserva White, especie, nombre y cada tamaño existente. Con RememberPets desactivado no se exige restauración. | SC-06, SC-09 | Aprobado | Cumple |
| AC-17 | **Given** una Capybara White activa, **When** se oculta y vuelve a mostrar en la misma sesión, **Then** conserva especie, White, nombre y tamaño. | SC-05 | Aprobado | Cumple |
| AC-18 | **Given** Capybara seleccionada, **When** se muestran los colores explícitos, **Then** aparecen Brown, LightBrown, Gray y White en ese orden, sin duplicados, además de Random. **Given** construcción con color predeterminado, **When** se crea Capybara, **Then** sigue siendo Brown. | SC-02, SC-09 | Aprobado | Cumple |

AC-01, AC-05, AC-07, AC-09, AC-10, AC-12 a AC-16 conservan su significado y aprobación histórica. Para evaluar una versión que incorpore White, su estado actual es **cumple** según la matriz y la confirmación manual registradas: en particular AC-12 cubre compatibilidad de datos anteriores (SC-07) y AC-15 mantiene la exclusión de especie aleatoria inicial (SC-08). La evidencia histórica queda preservada abajo, sin atribuirla a una nueva versión.

### Resolución de decisiones y límites de verificación

- SC-11 aprobado: Random puede producir White junto con Brown, LightBrown y Gray. No queda pendiente esta decisión funcional.
- Contenido consolidado y criterios revisados aprobados por la respuesta explícita del usuario «Aprobado». No quedan decisiones de aprobación pendientes para esta revisión; la verificación sigue pendiente.
- No se modificaron código ni pruebas; no se ejecutaron compilación, pruebas ni revisión visual. No hay evidencia de cumplimiento de White. Las pruebas actuales de Capybara enumeran tres colores y las de persistencia reproducen el recorrido en memoria.
- El workflow `.github/workflows/build.yaml` citado por documentación previa no está disponible en el checkout examinado; no se afirma haber comprobado su configuración actual.
- Los estados de cumplimiento de la línea base se conservan como registro histórico, sin revalidarlos. Esta revisión no autoriza Planning, implementación ni commits.

---

### Verificación actual registrada

La evaluación sobre HEAD `03f05051b70fd870fe66f47fd9760ef9fd2c4faa` más cambios locales White se complementó con la confirmación del usuario «TasK-12 satisfactoria.». **AC-01 a AC-18 cumplen** y conservan aprobación **aprobado**. La [matriz de cierre](plans/002-white-color.md#matriz-de-aceptación-de-la-versión-evaluada) relaciona los criterios con las 131 pruebas correctas, cobertura, revisión estática y validación manual informada por el usuario. Esta última no fue observada directamente por el agente ni se acompañó de capturas o resultados desglosados. TASK-12 queda completada y el alcance funcional cerrado. Las afirmaciones anteriores de ausencia de evidencia describen las etapas previas, no el estado final.

# Línea base histórica — paleta de tres colores

Lo que sigue conserva el documento anterior y sus identificadores y estados. Sus afirmaciones de aprobación, verificación y ausencia de pendientes se refieren exclusivamente a la línea base de tres colores; la revisión vigente de arriba determina el estado de la ampliación White.

Estado: **especificación consolidada aprobada**. Persistido el 2026-12-17 a partir de Discovery y Specification. **Fecha de aprobación: 2026-12-17.** El desarrollador aprobó explícitamente la especificación consolidada, incluidas las decisiones funcionales propuestas, los criterios de aceptación pendientes y los límites de alcance documentados. Esta aprobación no acredita implementación ni verificación.

Se conservan los identificadores **SC-01 a SC-10** y **AC-01 a AC-17**, todos aprobados. Las clasificaciones anteriores Confirmado (origen) y Pendiente distinguían requisitos recibidos de propuestas; la aprobación explícita abarca ambos. La aprobación del contenido y su verificación son estados independientes: **los 17 criterios están verificados según la evidencia de TASK-07 y TASK-08**.

Contexto técnico: [arquitectura actual](../../architecture.md). Instrucciones operativas: [CLAUDE.md](../../../CLAUDE.md). Este documento no contiene un plan de implementación.

## Objetivo e historia de usuario

**Objetivo recibido:** incorporar una especie Capybara integrada con las funcionalidades existentes de VSPets, preservando compatibilidad y alcance.

**Historia de usuario aprobada:** como usuario de VSPets, quiero seleccionar y agregar una capibara animada, elegir su color o usar uno aleatorio e interactuar con ella como con mis otras mascotas, para conservar una compañera reconocible entre sesiones cuando la persistencia esté habilitada.

## Alcance recibido

Son requerimientos expresos: aparición en el selector, colores manuales/aleatorios, vista previa animada, nombres automáticos, tamaños existentes, apariencia propia, velocidad natural lenta, estados/comportamientos/interacciones existentes, guardado/restauración, eliminación y pruebas automatizadas.

La integración completa no incluye todos los mecanismos por defecto: la generación aleatoria de especie al iniciar Visual Studio está excluida. Restaurar una Capybara previamente guardada es un caso distinto y está incluido en el objetivo de persistencia.

## Requerimientos funcionales y no funcionales consolidados

Los siguientes requerimientos y sus detalles están **aprobados el 2026-12-17**, sin cambios de alcance.

| ID | Tipo | Especificación aprobada |
|---|---|---|
| SC-01 | Funcional | Incorporar Capybara como especie diferenciada, disponible en las entradas existentes al selector. Mantener intactas las especies actuales. Objetivo y detalle de integración aprobados. |
| SC-02 | Funcional | Admitir Brown, LightBrown y Gray, con selección explícita o aleatoria. Usar Brown como color predeterminado y la lista de nombres aprobada cuando no haya nombre explícito. Paleta, valor predeterminado y nombres aprobados. |
| SC-03 | Funcional | Mostrar vista previa animada y apariencia procedural reconocible por los rasgos aprobados. Soportar los cuatro tamaños existentes, sin nueva interfaz para elegirlos. Rasgos y delimitación de UI aprobados. |
| SC-04 | Funcional | Usar velocidad natural Slow y heredar estados, comportamientos, ajustes generales e interacciones. Conservar reglas comunes de persecución y demás parámetros compartidos. Interpretación de lentitud natural aprobada. |
| SC-05 | Funcional | Permitir varias instancias, renombrar, arrastrar, ocultar, volver a mostrar y eliminar individualmente o mediante eliminar todas. Interacciones y detalle de casos aprobados. |
| SC-06 | Funcional | Con RememberPets activo, guardar/restaurar especie, nombre, color y tamaño. No conservar posición, frame, identidad de ejecución ni estado transitorio. No ampliar garantías ante errores o cierres abruptos. Delimitación de persistencia aprobada. |
| SC-07 | No funcional | Preservar lectura de datos anteriores y comportamiento de otras mascotas, mantener .NET Framework 4.8 y evitar dependencias externas innecesarias. Compatibilidad aprobada: la nueva versión lee datos anteriores; no se exige que versiones antiguas reconozcan Capybara. |
| SC-08 | Límite funcional | No incluir Capybara en candidatas de generación aleatoria al iniciar. Permitir su aparición por restauración de datos guardados. Exclusión explícita recibida. |
| SC-09 | Verificación | Incorporar pruebas del contrato de especie, creación, persistencia y compatibilidad, acompañadas de revisión visual. Alcance detallado de validación aprobado y ejecutado. |
| SC-10 | Restricción | No introducir estados, mecánicas, refactorizaciones generales ni correcciones de errores anteriores. Límite aprobado: mantener fuera de esta entrega la posible incidencia al cerrar con mascotas ocultas, salvo autorización de ampliación. |

No se definieron objetivos cuantitativos de CPU, memoria o tiempos. No deben inventarse como condición de aceptación. Tampoco se exige una arquitectura diferente de la actual.

## Decisiones funcionales — todas aprobadas el 2026-12-17

| Tema | Decisión aprobada |
|---|---|
| Nombre visible | Capybara. |
| Colores | Brown, LightBrown y Gray, reutilizando colores existentes. |
| Color predeterminado | Brown cuando la construcción necesita un valor predeterminado; no sustituye la elección Random del diálogo. |
| Color aleatorio | Elegir entre los tres admitidos; no exigir que todos aparezcan tras una cantidad fija de intentos. |
| Vista previa con Random | Conservar el comportamiento existente: el color final puede diferir de la vista previa. |
| Nombres | Coco, Mocha, Pebble, Willow, Rio, Hazel, Maple y Puddle. Permitir repeticiones. |
| Apariencia | Estilo procedural existente; cuerpo robusto y alargado, cabeza ancha, hocico romo, orejas pequeñas redondeadas, patas cortas y sin cola prominente. |
| Velocidad | NaturalSpeed Slow, respetando velocidad global, variaciones individuales y reglas de persecución. No exigir lentitud absoluta en todas las situaciones. |
| Personalidad | Heredar parámetros comunes salvo velocidad; sin respiración o transiciones exclusivas obligatorias. |
| Tamaños | Tiny, Small, Medium y Large; Small al crear y Large en vista previa. Sin agregar selector de tamaño. |
| Saludo y emoji | `Hello!` y `🐾`; el dibujo es la identidad visual principal. |
| Persistencia | Cuatro atributos actuales y condiciones del mecanismo existente; sin estado adicional propio. |
| Compatibilidad de versiones | La versión nueva lee correctamente datos anteriores. No exigir que versiones antiguas reconozcan la especie nueva. |

## Criterios de aceptación Given/When/Then

Los 17 criterios fueron **aprobados el 2026-12-17**. La verificación se registró por separado el 2026-12-17 con los resultados de Visual Studio aportados por el usuario y las comprobaciones de TASK-07. Ver [plan de Capybara](plans/001-initial-implementation.md), secciones 17 y 19.

| ID | Aprobación | Verificación | Given / When / Then | Requerimientos |
|---|---|---|---|---|
| AC-01 | Aprobado | Verificado | **Given** el selector abierto, **When** se consulta la lista de especies, **Then** aparece Capybara y puede seleccionarse. | SC-01 |
| AC-02 | Aprobado | Verificado | **Given** Capybara seleccionada y un color admitido elegido, **When** se confirma el alta, **Then** se crea una Capybara con ese color. | SC-01, SC-02 |
| AC-03 | Aprobado | Verificado | **Given** la opción Random, **When** se confirma el alta, **Then** el color pertenece a Brown, LightBrown o Gray; no se exige coincidencia con la vista previa. | SC-02, SC-03 |
| AC-04 | Aprobado | Verificado | **Given** Capybara seleccionada, **When** transcurre el tiempo en el diálogo, **Then** la vista previa muestra su apariencia y avanza su animación. | SC-03 |
| AC-05 | Aprobado | Verificado | **Given** una creación sin nombre explícito, **When** se construye la mascota, **Then** recibe un nombre no vacío de la lista aprobada, aunque otra mascota ya lo tenga. | SC-02 |
| AC-06 | Aprobado | Verificado | **Given** una Capybara en cada tamaño existente, **When** se renderiza, **Then** la imagen corresponde al tamaño solicitado y no presenta recortes involuntarios de su figura. | SC-03 |
| AC-07 | Aprobado | Verificado | **Given** una Capybara con velocidad natural Slow, **When** camina o corre, **Then** utiliza el factor de velocidad lenta junto con los ajustes comunes; durante la persecución conserva las reglas existentes. | SC-04 |
| AC-08 | Aprobado | Verificado | **Given** una Capybara activa, **When** entra en cualquiera de los estados existentes, **Then** el modelo y la presentación responden sin introducir estados nuevos ni producir errores específicos de la especie. | SC-04 |
| AC-09 | Aprobado | Verificado | **Given** una Capybara activa, **When** participa en arrastre, interacción con pelota, encuentros o reacciones a compilación, **Then** utiliza las mismas funcionalidades disponibles para las mascotas actuales. | SC-04, SC-05 |
| AC-10 | Aprobado | Verificado | **Given** opciones generales de animación y comportamiento desactivadas, **When** se actualiza Capybara, **Then** respeta esas opciones igual que las otras especies. | SC-04 |
| AC-11 | Aprobado | Verificado | **Given** RememberPets activo y una colección guardada correctamente con Capybara, **When** se restaura, **Then** se recuperan su especie, nombre, color y tamaño. | SC-06 |
| AC-12 | Aprobado | Verificado | **Given** un archivo válido con mascotas anteriores, **When** lo carga la nueva versión, **Then** conserva la interpretación de sus especies, colores, nombres y tamaños. | SC-07 |
| AC-13 | Aprobado | Verificado | **Given** varias mascotas, incluidas dos capybaras, **When** se elimina una de ellas, **Then** desaparece solo la instancia elegida; la operación de eliminar todas incluye ambas especies nuevas y anteriores. | SC-05 |
| AC-14 | Aprobado | Verificado | **Given** una Capybara eliminada y un guardado posterior correcto, **When** se restaura la colección, **Then** esa instancia no reaparece. | SC-05, SC-06 |
| AC-15 | Aprobado | Verificado | **Given** una generación aleatoria de especie al iniciar, **When** se elige la mascota inicial, **Then** Capybara no forma parte de las candidatas. Esto no impide restaurar una Capybara guardada. | SC-08 |
| AC-16 | Aprobado | Verificado | **Given** el diálogo abierto con Capybara seleccionada, **When** se cancela, **Then** no aumenta la colección de mascotas activas. | SC-01, SC-05 |
| AC-17 | Aprobado | Verificado | **Given** una Capybara activa, **When** se oculta y vuelve a mostrar en la misma sesión, **Then** conserva nombre, especie, color y tamaño. | SC-05 |

Los estados existentes considerados por AC-08 son Idle, Walking, Running, Sleeping, Happy, Exiting, Entering, Dragging y Chasing, según [PetState](../../../src/Models/PetState.cs). Los comportamientos comunes incluyen yawn, stretch, look_around, ear_twitch y tail_wag, según [BasePet](../../../src/Pets/BasePet.cs). Esta referencia describe el código actual; no agrega estados o mecánicas a la especificación.

### Alcance de verificación aprobado

Aprobado el 2026-12-17, ejecutado: automatizar identidad/fábrica, propiedades, paleta y pertenencia del color aleatorio, nombres automáticos y explícitos, velocidad natural, tamaños, serialización/deserialización, compatibilidad de datos anteriores y renderizado básico por estado/tamaño. La revisión visual evalúa parecido y legibilidad, sin asumir que una imagen generada sin excepciones sea visualmente correcta. Los benchmarks específicos no son obligatorios.

## Casos de uso complementarios y límites aprobados

Los escenarios y límites identificados durante revisión quedan incluidos en la aprobación de la especificación, sin ampliar el alcance:

- Acceder al selector desde el menú de Visual Studio y desde el menú contextual de una mascota; cambiar especie/color y cancelar sin agregar instancias activas.
- Crear varias capybaras con identidad independiente; renombrar y conservar el nombre al guardar.
- Ocultar y mostrar durante la misma sesión sin confundir ese recorrido con cerrar el IDE mientras están ocultas.
- Respetar opciones globales y no exigir restauración con RememberPets desactivado.
- Validar legibilidad de colores claros y tamaño mínimo; todavía no existe referencia visual aprobada.
- Conservar los límites documentados para archivos corruptos, valores inválidos, cierres abruptos y apertura de datos nuevos con versiones antiguas: no se exige un comportamiento nuevo para esos casos ni que versiones antiguas reconozcan Capybara. Cualquier ampliación requiere aprobación adicional.

## Restricciones y fuera de alcance

**Restricciones recibidas:** respetar arquitectura y convenciones actuales; mantener compatibilidad con mascotas/datos existentes y net48; no incorporar dependencias externas innecesarias; incluir pruebas automatizadas.

**Fuera de alcance explícito:** estados o mecánicas nuevas, refactorizaciones generales, corrección de errores preexistentes, cambios funcionales en otras mascotas y generación aleatoria de Capybara al iniciar Visual Studio.

**Mejoras opcionales no autorizadas:** patrones adicionales de pelaje, perfiles exclusivos de respiración/transición, nombres localizados o únicos, iconografía específica adicional, benchmarks propios y comparación automatizada de imágenes. Un selector de tamaños o un cambio general del comportamiento de Random ampliaría el alcance.

La especificación está preparada para iniciar Planning. Este registro de aprobación no autoriza todavía crear plan.md, implementar código, modificar pruebas, refactorizar ni realizar commits.

## Resolución de decisiones y estado de verificación

La aprobación explícita del 2026-12-17 resuelve las decisiones pendientes del borrador sin agregar requerimientos:

1. **Integración y generación inicial:** se aprueba la distinción entre restauración incluida y elección aleatoria de especie excluida, conforme a SC-08.
2. **Lentitud y persecución compartida:** se aprueban SC-04/AC-07 con velocidad natural Slow y mecánica de persecución existente, sin exigir lentitud absoluta.
3. **Persistencia y errores preexistentes:** se aprueban los límites de SC-06/SC-10 y la exclusión de corregir la posible incidencia al cerrar con mascotas ocultas. El posible guardado vacío sigue siendo una inferencia no reproducida; la aprobación no verifica ni corrige ese comportamiento. Véanse [HidePetsAsync](../../../src/Services/PetManager.cs) y [Dispose del paquete](../../../src/VSPetsPackage.cs).
4. **Decisiones funcionales y compatibilidad:** quedan aprobados nombres, paleta, saludo, emoji, parámetros heredados, apariencia, límites de persistencia y dirección de compatibilidad descritos en este documento.
5. **Criterios de aceptación y validación:** AC-01 a AC-17 y el alcance detallado de validación están aprobados. Los 17 criterios cuentan con evidencia de verificación en TASK-08.

La aceptación funcional cumple las condiciones de cierre del [plan](plans/001-initial-implementation.md), sección 19. No quedan criterios pendientes.
