# Capybara — especificación funcional

Estado: **borrador pendiente de aprobación**. Persistido el 2026-12-17 a partir de Discovery y Specification. La solicitud de documentarlo no constituye aprobación de decisiones funcionales ni autorización para implementar.

Se conservan los identificadores **SC-01 a SC-10** y **AC-01 a AC-17** de la propuesta anterior. En los criterios, **Confirmado (origen)** conserva la clasificación anterior: deriva de un requerimiento recibido, pero no significa que la redacción del criterio haya sido aprobada formalmente ni que se haya ejecutado. **Pendiente** incorpora propuestas todavía no confirmadas. Todos los SC pertenecen al borrador consolidado; algunos combinan un requerimiento recibido con detalles propuestos.

Contexto técnico: [arquitectura actual](../../architecture.md). Instrucciones operativas: [AGENTS.md](../../../AGENTS.md). Este documento no contiene un plan de implementación.

## Objetivo e historia de usuario

**Objetivo recibido:** incorporar una especie Capybara integrada con las funcionalidades existentes de VSPets, preservando compatibilidad y alcance.

**Historia de usuario propuesta, pendiente de validación:** como usuario de VSPets, quiero seleccionar y agregar una capibara animada, elegir su color o usar uno aleatorio e interactuar con ella como con mis otras mascotas, para conservar una compañera reconocible entre sesiones cuando la persistencia esté habilitada.

## Alcance recibido

Son requerimientos expresos: aparición en el selector, colores manuales/aleatorios, vista previa animada, nombres automáticos, tamaños existentes, apariencia propia, velocidad natural lenta, estados/comportamientos/interacciones existentes, guardado/restauración, eliminación y pruebas automatizadas.

La integración completa no incluye todos los mecanismos por defecto: la generación aleatoria de especie al iniciar Visual Studio está excluida. Restaurar una Capybara previamente guardada es un caso distinto y está incluido en el objetivo de persistencia.

## Requerimientos funcionales y no funcionales consolidados

Los siguientes textos preservan las decisiones de la propuesta previa, **sin convertir sus detalles en decisiones aprobadas**.

| ID | Tipo | Especificación propuesta y estado |
|---|---|---|
| SC-01 | Funcional | Incorporar Capybara como especie diferenciada, disponible en las entradas existentes al selector. Mantener intactas las especies actuales. Objetivo recibido; detalle de integración propuesto. |
| SC-02 | Funcional | Admitir Brown, LightBrown y Gray, con selección explícita o aleatoria. Usar Brown como color predeterminado y la lista de nombres propuesta cuando no haya nombre explícito. Paleta, valor predeterminado y nombres pendientes. |
| SC-03 | Funcional | Mostrar vista previa animada y apariencia procedural reconocible por los rasgos propuestos. Soportar los cuatro tamaños existentes, sin nueva interfaz para elegirlos. Requerimiento general recibido; rasgos y delimitación de UI pendientes. |
| SC-04 | Funcional | Usar velocidad natural Slow y heredar estados, comportamientos, ajustes generales e interacciones. Conservar reglas comunes de persecución y demás parámetros compartidos. Lentitud natural recibida; interpretación exacta pendiente. |
| SC-05 | Funcional | Permitir varias instancias, renombrar, arrastrar, ocultar, volver a mostrar y eliminar individualmente o mediante eliminar todas. Eliminación/interacciones recibidas; detalle de casos pendiente. |
| SC-06 | Funcional | Con RememberPets activo, guardar/restaurar especie, nombre, color y tamaño. No conservar posición, frame, identidad de ejecución ni estado transitorio. No ampliar garantías ante errores o cierres abruptos. Persistencia recibida; delimitación pendiente. |
| SC-07 | No funcional | Preservar lectura de datos anteriores y comportamiento de otras mascotas, mantener .NET Framework 4.8 y evitar dependencias externas innecesarias. Obligaciones recibidas; dirección exacta de compatibilidad pendiente de confirmar. |
| SC-08 | Límite funcional | No incluir Capybara en candidatas de generación aleatoria al iniciar. Permitir su aparición por restauración de datos guardados. Exclusión explícita recibida. |
| SC-09 | Verificación | Incorporar pruebas del contrato de especie, creación, persistencia y compatibilidad, acompañadas de revisión visual. Automatización recibida; alcance detallado de validación propuesto. |
| SC-10 | Restricción | No introducir estados, mecánicas, refactorizaciones generales ni correcciones de errores anteriores. Propuesta adicional pendiente: mantener fuera de esta entrega la posible incidencia al cerrar con mascotas ocultas, salvo autorización de ampliación. |

No se definieron objetivos cuantitativos de CPU, memoria o tiempos. No deben inventarse como condición de aceptación. Tampoco se exige una arquitectura diferente de la actual.

## Decisiones funcionales propuestas — todas pendientes de aprobación

| Tema | Propuesta conservada de Specification |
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

Todos están **sin ejecutar**. Los estados indican origen o dependencia de propuestas, no aprobación formal. La correspondencia con SC permite revisar el alcance sin renumerar criterios.

| ID | Estado heredado | Given / When / Then | Requerimientos |
|---|---|---|---|
| AC-01 | Confirmado (origen) | **Given** el selector abierto, **When** se consulta la lista de especies, **Then** aparece Capybara y puede seleccionarse. | SC-01 |
| AC-02 | Confirmado (origen) | **Given** Capybara seleccionada y un color admitido elegido, **When** se confirma el alta, **Then** se crea una Capybara con ese color. | SC-01, SC-02 |
| AC-03 | Pendiente | **Given** la opción Random, **When** se confirma el alta, **Then** el color pertenece a Brown, LightBrown o Gray; no se exige coincidencia con la vista previa. | SC-02, SC-03 |
| AC-04 | Confirmado (origen) | **Given** Capybara seleccionada, **When** transcurre el tiempo en el diálogo, **Then** la vista previa muestra su apariencia y avanza su animación. | SC-03 |
| AC-05 | Pendiente | **Given** una creación sin nombre explícito, **When** se construye la mascota, **Then** recibe un nombre no vacío de la lista aprobada, aunque otra mascota ya lo tenga. | SC-02 |
| AC-06 | Confirmado (origen) | **Given** una Capybara en cada tamaño existente, **When** se renderiza, **Then** la imagen corresponde al tamaño solicitado y no presenta recortes involuntarios de su figura. | SC-03 |
| AC-07 | Pendiente | **Given** una Capybara con velocidad natural Slow, **When** camina o corre, **Then** utiliza el factor de velocidad lenta junto con los ajustes comunes; durante la persecución conserva las reglas existentes. | SC-04 |
| AC-08 | Confirmado (origen) | **Given** una Capybara activa, **When** entra en cualquiera de los estados existentes, **Then** el modelo y la presentación responden sin introducir estados nuevos ni producir errores específicos de la especie. | SC-04 |
| AC-09 | Confirmado (origen) | **Given** una Capybara activa, **When** participa en arrastre, interacción con pelota, encuentros o reacciones a compilación, **Then** utiliza las mismas funcionalidades disponibles para las mascotas actuales. | SC-04, SC-05 |
| AC-10 | Pendiente | **Given** opciones generales de animación y comportamiento desactivadas, **When** se actualiza Capybara, **Then** respeta esas opciones igual que las otras especies. | SC-04 |
| AC-11 | Confirmado (origen) | **Given** RememberPets activo y una colección guardada correctamente con Capybara, **When** se restaura, **Then** se recuperan su especie, nombre, color y tamaño. | SC-06 |
| AC-12 | Confirmado (origen) | **Given** un archivo válido con mascotas anteriores, **When** lo carga la nueva versión, **Then** conserva la interpretación de sus especies, colores, nombres y tamaños. | SC-07 |
| AC-13 | Pendiente | **Given** varias mascotas, incluidas dos capybaras, **When** se elimina una de ellas, **Then** desaparece solo la instancia elegida; la operación de eliminar todas incluye ambas especies nuevas y anteriores. | SC-05 |
| AC-14 | Pendiente | **Given** una Capybara eliminada y un guardado posterior correcto, **When** se restaura la colección, **Then** esa instancia no reaparece. | SC-05, SC-06 |
| AC-15 | Confirmado (origen) | **Given** una generación aleatoria de especie al iniciar, **When** se elige la mascota inicial, **Then** Capybara no forma parte de las candidatas. Esto no impide restaurar una Capybara guardada. | SC-08 |
| AC-16 | Pendiente | **Given** el diálogo abierto con Capybara seleccionada, **When** se cancela, **Then** no aumenta la colección de mascotas activas. | SC-01, SC-05 |
| AC-17 | Pendiente | **Given** una Capybara activa, **When** se oculta y vuelve a mostrar en la misma sesión, **Then** conserva nombre, especie, color y tamaño. | SC-05 |

Los estados existentes considerados por AC-08 son Idle, Walking, Running, Sleeping, Happy, Exiting, Entering, Dragging y Chasing, según [PetState](../../../src/Models/PetState.cs). Los comportamientos comunes incluyen yawn, stretch, look_around, ear_twitch y tail_wag, según [BasePet](../../../src/Pets/BasePet.cs). Esta referencia describe el código actual; no agrega estados o mecánicas a la especificación.

### Alcance de verificación propuesto

Pendiente de aprobación: automatizar identidad/fábrica, propiedades, paleta y pertenencia del color aleatorio, nombres automáticos y explícitos, velocidad natural, tamaños, serialización/deserialización, compatibilidad de datos anteriores y renderizado básico por estado/tamaño. La revisión visual evalúa parecido y legibilidad, sin asumir que una imagen generada sin excepciones sea visualmente correcta. Los benchmarks específicos no son obligatorios.

## Casos de uso complementarios y límites por resolver

Son escenarios identificados durante revisión, no decisiones adicionales aprobadas:

- Acceder al selector desde el menú de Visual Studio y desde el menú contextual de una mascota; cambiar especie/color y cancelar sin agregar instancias activas.
- Crear varias capybaras con identidad independiente; renombrar y conservar el nombre al guardar.
- Ocultar y mostrar durante la misma sesión sin confundir ese recorrido con cerrar el IDE mientras están ocultas.
- Respetar opciones globales y no exigir restauración con RememberPets desactivado.
- Validar legibilidad de colores claros y tamaño mínimo; todavía no existe referencia visual aprobada.
- Precisar el tratamiento contractual de archivos corruptos, valores inválidos, cierres abruptos y apertura de datos nuevos con versiones antiguas. No se exige un comportamiento nuevo para esos casos sin aprobación.

## Restricciones y fuera de alcance

**Restricciones recibidas:** respetar arquitectura y convenciones actuales; mantener compatibilidad con mascotas/datos existentes y net48; no incorporar dependencias externas innecesarias; incluir pruebas automatizadas.

**Fuera de alcance explícito:** estados o mecánicas nuevas, refactorizaciones generales, corrección de errores preexistentes, cambios funcionales en otras mascotas y generación aleatoria de Capybara al iniciar Visual Studio.

**Mejoras opcionales no autorizadas:** patrones adicionales de pelaje, perfiles exclusivos de respiración/transición, nombres localizados o únicos, iconografía específica adicional, benchmarks propios y comparación automatizada de imágenes. Un selector de tamaños o un cambio general del comportamiento de Random ampliaría el alcance.

La etapa de documentación no autoriza código, refactorizaciones, commits ni la creación de plan.md.

## Inconsistencias y decisiones pendientes de aprobación

No se detectó contradicción directa entre los requisitos originales, pero persisten estas tensiones:

1. **Integración completa frente a exclusión de generación inicial:** distinguir restauración y elección aleatoria de especie. SC-08 conserva la exclusión recibida.
2. **Lentitud frente a persecución compartida:** SC-04/AC-07 proponen velocidad natural Slow sin alterar la mecánica existente; requiere aprobación.
3. **Persistencia frente a errores preexistentes:** Discovery dedujo un posible guardado vacío al cerrar con mascotas ocultas. No está reproducido. SC-10 propone excluir su corrección, sin convertir esa exclusión en aprobación ya otorgada. Véanse [HidePetsAsync](../../../src/Services/PetManager.cs) y [Dispose del paquete](../../../src/VSPetsPackage.cs).
4. **Alcance del borrador frente a requisitos recibidos:** nombres concretos, paleta, saludo, emoji, parámetros heredados, apariencia y límites de persistencia fueron propuestos por el análisis, no confirmados por el desarrollador.
5. **Estado de aceptación:** la etiqueta previa Confirmado se refería al origen del requerimiento. No hay registro de aprobación de la especificación consolidada ni resultados de aceptación.

Antes de considerar esta especificación aprobada, falta confirmar o ajustar la tabla de decisiones funcionales, los criterios marcados Pendiente, la delimitación de SC-06/SC-10, la compatibilidad entre versiones y el alcance detallado de validación. No se presume respuesta afirmativa por persistir estos documentos.
