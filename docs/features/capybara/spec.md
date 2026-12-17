# Capybara — especificación funcional

Estado: **especificación consolidada aprobada**. Persistido el 2026-12-17 a partir de Discovery y Specification. **Fecha de aprobación: 2026-12-17.** El desarrollador aprobó explícitamente la especificación consolidada, incluidas las decisiones funcionales propuestas, los criterios de aceptación pendientes y los límites de alcance documentados. Esta aprobación no acredita implementación ni verificación.

Se conservan los identificadores **SC-01 a SC-10** y **AC-01 a AC-17**, todos aprobados. Las clasificaciones anteriores Confirmado (origen) y Pendiente distinguían requisitos recibidos de propuestas; la aprobación explícita abarca ambos. La aprobación del contenido y su verificación son estados independientes: **todos los criterios de aceptación permanecen sin ejecutar y no verificados**.

Contexto técnico: [arquitectura actual](../../architecture.md). Instrucciones operativas: [AGENTS.md](../../../AGENTS.md). Este documento no contiene un plan de implementación.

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
| SC-09 | Verificación | Incorporar pruebas del contrato de especie, creación, persistencia y compatibilidad, acompañadas de revisión visual. Alcance detallado de validación aprobado, aún sin ejecutar. |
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

Todos están **aprobados el 2026-12-17**, pero **sin ejecutar y no verificados**. La aprobación establece qué se deberá cumplir; la verificación requerirá evidencia de ejecución. La correspondencia con SC y el contenido Given/When/Then se conservan sin cambios.

| ID | Aprobación | Verificación | Given / When / Then | Requerimientos |
|---|---|---|---|---|
| AC-01 | Aprobado | No verificado (sin ejecutar) | **Given** el selector abierto, **When** se consulta la lista de especies, **Then** aparece Capybara y puede seleccionarse. | SC-01 |
| AC-02 | Aprobado | No verificado (sin ejecutar) | **Given** Capybara seleccionada y un color admitido elegido, **When** se confirma el alta, **Then** se crea una Capybara con ese color. | SC-01, SC-02 |
| AC-03 | Aprobado | No verificado (sin ejecutar) | **Given** la opción Random, **When** se confirma el alta, **Then** el color pertenece a Brown, LightBrown o Gray; no se exige coincidencia con la vista previa. | SC-02, SC-03 |
| AC-04 | Aprobado | No verificado (sin ejecutar) | **Given** Capybara seleccionada, **When** transcurre el tiempo en el diálogo, **Then** la vista previa muestra su apariencia y avanza su animación. | SC-03 |
| AC-05 | Aprobado | No verificado (sin ejecutar) | **Given** una creación sin nombre explícito, **When** se construye la mascota, **Then** recibe un nombre no vacío de la lista aprobada, aunque otra mascota ya lo tenga. | SC-02 |
| AC-06 | Aprobado | No verificado (sin ejecutar) | **Given** una Capybara en cada tamaño existente, **When** se renderiza, **Then** la imagen corresponde al tamaño solicitado y no presenta recortes involuntarios de su figura. | SC-03 |
| AC-07 | Aprobado | No verificado (sin ejecutar) | **Given** una Capybara con velocidad natural Slow, **When** camina o corre, **Then** utiliza el factor de velocidad lenta junto con los ajustes comunes; durante la persecución conserva las reglas existentes. | SC-04 |
| AC-08 | Aprobado | No verificado (sin ejecutar) | **Given** una Capybara activa, **When** entra en cualquiera de los estados existentes, **Then** el modelo y la presentación responden sin introducir estados nuevos ni producir errores específicos de la especie. | SC-04 |
| AC-09 | Aprobado | No verificado (sin ejecutar) | **Given** una Capybara activa, **When** participa en arrastre, interacción con pelota, encuentros o reacciones a compilación, **Then** utiliza las mismas funcionalidades disponibles para las mascotas actuales. | SC-04, SC-05 |
| AC-10 | Aprobado | No verificado (sin ejecutar) | **Given** opciones generales de animación y comportamiento desactivadas, **When** se actualiza Capybara, **Then** respeta esas opciones igual que las otras especies. | SC-04 |
| AC-11 | Aprobado | No verificado (sin ejecutar) | **Given** RememberPets activo y una colección guardada correctamente con Capybara, **When** se restaura, **Then** se recuperan su especie, nombre, color y tamaño. | SC-06 |
| AC-12 | Aprobado | No verificado (sin ejecutar) | **Given** un archivo válido con mascotas anteriores, **When** lo carga la nueva versión, **Then** conserva la interpretación de sus especies, colores, nombres y tamaños. | SC-07 |
| AC-13 | Aprobado | No verificado (sin ejecutar) | **Given** varias mascotas, incluidas dos capybaras, **When** se elimina una de ellas, **Then** desaparece solo la instancia elegida; la operación de eliminar todas incluye ambas especies nuevas y anteriores. | SC-05 |
| AC-14 | Aprobado | No verificado (sin ejecutar) | **Given** una Capybara eliminada y un guardado posterior correcto, **When** se restaura la colección, **Then** esa instancia no reaparece. | SC-05, SC-06 |
| AC-15 | Aprobado | No verificado (sin ejecutar) | **Given** una generación aleatoria de especie al iniciar, **When** se elige la mascota inicial, **Then** Capybara no forma parte de las candidatas. Esto no impide restaurar una Capybara guardada. | SC-08 |
| AC-16 | Aprobado | No verificado (sin ejecutar) | **Given** el diálogo abierto con Capybara seleccionada, **When** se cancela, **Then** no aumenta la colección de mascotas activas. | SC-01, SC-05 |
| AC-17 | Aprobado | No verificado (sin ejecutar) | **Given** una Capybara activa, **When** se oculta y vuelve a mostrar en la misma sesión, **Then** conserva nombre, especie, color y tamaño. | SC-05 |

Los estados existentes considerados por AC-08 son Idle, Walking, Running, Sleeping, Happy, Exiting, Entering, Dragging y Chasing, según [PetState](../../../src/Models/PetState.cs). Los comportamientos comunes incluyen yawn, stretch, look_around, ear_twitch y tail_wag, según [BasePet](../../../src/Pets/BasePet.cs). Esta referencia describe el código actual; no agrega estados o mecánicas a la especificación.

### Alcance de verificación aprobado

Aprobado el 2026-12-17, sin ejecutar: automatizar identidad/fábrica, propiedades, paleta y pertenencia del color aleatorio, nombres automáticos y explícitos, velocidad natural, tamaños, serialización/deserialización, compatibilidad de datos anteriores y renderizado básico por estado/tamaño. La revisión visual evalúa parecido y legibilidad, sin asumir que una imagen generada sin excepciones sea visualmente correcta. Los benchmarks específicos no son obligatorios.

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
5. **Criterios de aceptación y validación:** AC-01 a AC-17 y el alcance detallado de validación están aprobados. Ningún criterio está ejecutado ni verificado y no se registran resultados de aceptación.

No quedan decisiones de aprobación pendientes para iniciar Planning. La implementación, las pruebas y la revisión visual permanecen por realizar; no se ha generado un plan de implementación.
