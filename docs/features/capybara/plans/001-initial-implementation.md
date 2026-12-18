# Historial — implementación de Capybara con tres colores

**Estado del plan:** completado. Especificación: [spec.md](../spec.md). Plan posterior: [002 — White como cuarto color](002-white-color.md).

Se conserva a continuación el plan anterior y sus estados, referencias y resultados. Sus aprobaciones y cierres corresponden a la incorporación original de Capybara; no se trasladan a White ni autorizan ejecutar TASK-09 a TASK-12.

Estado: **aprobado**. Fecha de aprobación: **2026-12-17**. Incremento 1 cerrado tras revisión y verificación. Incremento 2 aprobado por el usuario. El 2026-12-17 el usuario aprobó el cierre del incremento 3 y la referencia explícita a Newtonsoft.Json 13.0.3 exclusivamente en VSPets.Test. Autorizó TASK-07 y la preparación de TASK-08. TASK-08 completada. Los 17 criterios están verificados (sección 19).
Fecha de elaboración: **2026-12-17**.
Fuente funcional: [especificación aprobada](../spec.md), aprobada el 2026-12-17.
Instrucciones: [CLAUDE.md](../../../../CLAUDE.md). Contexto: [arquitectura](../../../architecture.md).

TASK-00 terminó en la sección 11. La sección 12 registra Red. En Red todavía no se había verificado ningún AC. La sección 13 registra Green. La sección 14 registra la revisión y el cierre de TASK-04.

## 1. Entrada y ausencia de bloqueantes funcionales

Se comprobó por lectura que la especificación consolidada, SC-01 a SC-10, las decisiones funcionales y AC-01 a AC-17 están aprobados. Todos los AC permanecen sin ejecutar y no verificados. No se identificaron decisiones funcionales pendientes que impidan Planning.

La prohibición temporal de crear plan.md registrada en spec.md correspondía a la etapa de aprobación: la solicitud actual autoriza crear este plan sin modificar aquella especificación. No autoriza implementación.

El código consultado todavía no incorpora Capybara. La aprobación previa de spec.md ya figura como modificación local al iniciar esta tarea; se preserva íntegramente. Las conclusiones técnicas son estáticas, no resultados de compilación o ejecución. La disponibilidad local de MSBuild, SDK, componentes VSIX/net48 y una instancia de Visual Studio para pruebas sigue sin comprobarse: son prerrequisitos de ejecución, no bloqueantes de definición del plan.

## 2. Solución técnica propuesta

Agregar una especie mediante los puntos de extensión existentes, sin introducir una capa, registro de especies, framework ni dependencia nuevos:

1. Añadir `Capybara = 15` al final de `PetType`, después de Tiger. Mantener intactos Cat=0 a Tiger=14, PetColor y PetSize. El número 15 es una propuesta técnica basada en el catálogo actual; comprobar que siga libre al implementar.
2. Crear `Capybara : BasePet` con constructor `(PetColor color = PetColor.Brown, string name = null)`, identidad propia, `Hello!`, `🐾`, `NaturalSpeed = Slow`, los ocho nombres aprobados y paleta Brown/LightBrown/Gray. `CreateRandom()` elegirá únicamente entre esos tres colores. Heredar tamaño Small y parámetros comunes; no copiar las personalizaciones de Bear.
3. Incorporar el caso explícito en `PetManager.CreatePet()`: constructor para color explícito y `Capybara.CreateRandom()` para null. Mantener la lista de `AddRandomPetAsync()` exactamente como está: Cat, Dog, Fox, Bear, Axolotl.
4. Añadir un caso de dibujo y `DrawCapybara()` en el renderizador procedural. Usar coordenadas escaladas por `size / 32.0`, paletas, pinceles, contornos y desplazamientos de patas existentes. Dibujar orientado a la izquierda para conservar `FacesLeftByDefault` heredado. Reservar margen para contorno y desplazamientos en todos los frames; cuerpo alargado y robusto, cabeza ancha, hocico romo, orejas redondeadas pequeñas, patas cortas y sin cola prominente.
5. Reutilizar los nueve estados y tiempos de animación actuales. El dibujo debe responder a locomoción, descanso y expresiones mediante los mecanismos existentes; no requiere un estado o perfil de personalidad nuevo. El comportamiento compartido tail_wag no obliga a dibujar una cola prominente.
6. Reutilizar la enumeración del selector, icono, paleta y vista previa Walking/Large. La instancia de vista previa sigue siendo independiente del alta: con Random el color final puede diferir. No agregar selector de tamaño.
7. Reutilizar DTO, serializador y restauración por fábrica. Capybara añade un valor de especie, no un campo JSON ni una migración. El contrato sigue siendo Name, PetType, Color y Size. La nueva versión debe interpretar los números anteriores; no se exige compatibilidad de la nueva especie con versiones antiguas.

### Componentes y tratamiento previsto

Rutas relativas a la raíz del repositorio; los archivos nuevos indicados aquí solo se crearían durante la implementación aprobada.

| Componente | Tratamiento | Motivo |
|---|---|---|
| `src/Models/PetEnums.cs` | Modificar únicamente PetType | Identidad persistible sin desplazar valores anteriores. |
| `src/Pets/Capybara.cs` | Crear | Contrato de especie y selección de nombre/color. |
| `src/Services/PetManager.cs` | Modificar únicamente el caso de fábrica | Alta, vista previa y restauración usan esta fábrica. |
| `src/Animation/ProceduralSpriteRenderer.cs` | Añadir caso y dibujo específico | Evitar fallback genérico y dar apariencia propia. |
| `test/VSPets.Test/PetCreationTests.cs` | Ampliar casos explícitos de fábrica | La nueva especie no queda cubierta automáticamente. |
| `test/VSPets.Test/CapybaraTests.cs` | Crear | Propiedades y comportamiento heredado relevante. |
| `test/VSPets.Test/CapybaraPersistenceTests.cs` | Crear | Serialización real en memoria y compatibilidad numérica. |
| `test/VSPets.Test/CapybaraRenderingTests.cs` | Crear | Renderizado WPF por estado, frame, paleta y tamaño. |
| `BasePet`, `IPet`, `PetState`, `PetBehaviorSettings`, otras especies | Reutilizar sin cambios | Máquina de estados, velocidad, opciones, eventos y comportamientos compartidos. |
| `PetSelectionDialog`, `PetTypeItem`, `PetControl`, `PetHostCanvas`, comandos | Reutilizar sin cambios | Selector por enum, vista previa, interacción y menús existentes. |
| `General`, `PetPersistenceService`/`PetData`, `VSPetsPackage`, `StatusBarInjector` | Reutilizar sin cambios | Opciones, contrato JSON, ciclo de vida e integración existentes. |
| `src/VSPets.csproj`, proyectos de test/benchmark, manifiesto, VSCT y archivos generados | Sin cambios previstos | Inclusión SDK de archivos C#; conservar net48, paquetes y destinos. El benchmark ya enlaza el renderizador y enums. |
| `BasePetTests`, `BallTests`, `AssemblyInfo`, workflow | Reutilizar sin cambios | Regresión, ejecución no paralela y verificaciones de CI. |

Si un hallazgo exigiera modificar componentes fuera de esta lista de cambios, evaluar primero si es un defecto preexistente o una ampliación y comunicarlo; no introducir refactorizaciones para facilitar pruebas.

## 3. Tareas propuestas

### TASK-00 — Verificar la línea base antes de modificar código

- **Objetivo:** establecer evidencia reproducible del estado original y distinguir problemas preexistentes de regresiones de Capybara.
- **Archivos involucrados:** consultar Git, `VSPets.slnx`, proyectos, workflow y pruebas existentes; generar únicamente salidas habituales de restauración/compilación y evidencias bajo `TestResults/Baseline/<ejecucion>`. Registrar resumen en el seguimiento de este plan, sin modificar fuentes ni configuración.
- **Cambios previstos:** ninguno de producto o pruebas. Registrar rama, HEAD, `git status --short`, diferencias locales y archivos sin seguimiento antes y después. Preservar cambios ajenos, sin reset, stash, commit ni limpieza automática. Identificar exactamente el código evaluado: solución original significa anterior a las modificaciones de Capybara, no descartar cambios locales. Comprobar Windows, MSBuild y soporte .slnx, `dotnet --info`/SDK disponibles, targeting pack net48 y componentes VSIX; inventariar Visual Studio y disponibilidad de perfil aislado para la revisión posterior. Restaurar dependencias, compilar toda la solución original Release y ejecutar todas las pruebas existentes, en ese orden, usando la sección 7. No ejecutar tests con binarios obsoletos si falla la compilación.
- **Dependencias:** aprobación del plan y autorización para comenzar su ejecución. TASK-00 no se ejecuta durante este refinamiento.
- **Requerimientos y criterios:** soporte transversal de SC-07, SC-09 y SC-10; la línea base no verifica AC de Capybara.
- **Estrategia de verificación:** B-00: conservar identificación de fuentes, versiones y rutas de herramientas, comandos exactos, códigos de salida, logs de restore/build, TRX y Cobertura de la suite original. Registrar cantidades de pruebas aprobadas/fallidas/omitidas y cobertura inicial; comparar con umbrales existentes, sin añadir requisitos. Separar fallo de entorno, error observado antes de Capybara y comprobación no ejecutada. Una sospecha estática no cuenta como error reproducido.
- **Criterios de finalización:** evidencia inicial completa, restore/build/test satisfactorios y estado de fuentes preservado. Si una herramienta o etapa impide continuar, marcar Blocked, registrar causa e impacto y no comenzar cambios de código. Si aparecen errores o incumplimientos preexistentes, documentarlos sin corregirlos; continuar con una línea base fallida requiere autorización explícita y registro de la limitación. La falta de un entorno manual, si no impide build/tests, se registra como dependencia pendiente de TASK-08, no como una validación manual realizada.
- **Complejidad estimada:** media.
### TASK-01 — Incorporar catálogo y modelo Capybara

- **Objetivo:** representar la especie con el contrato aprobado y conservar compatibilidad numérica.
- **Archivos involucrados:** modificar `src/Models/PetEnums.cs`; crear `src/Pets/Capybara.cs`; consultar `BasePet.cs`, `Cat.cs` y `Bear.cs` sin modificarlos.
- **Cambios previstos:** añadir el miembro al final con valor 15; implementar constructor, tipo, saludo, emoji, Slow, paleta exacta y nombres Coco, Mocha, Pebble, Willow, Rio, Hazel, Maple y Puddle. Implementar creación aleatoria siguiendo el patrón actual; permitir nombres repetidos y conservar nombre explícito. No sobrescribir tamaño ni perfiles heredados.
- **Dependencias:** aprobación del plan y TASK-00 finalizada satisfactoriamente, o continuación explícitamente autorizada con sus limitaciones registradas.
- **Requerimientos y criterios:** SC-01, SC-02, SC-03, SC-04, SC-07, SC-10; AC-02, AC-03, AC-05, AC-06, AC-07, AC-12.
- **Estrategia de verificación:** revisión de enum y contrato, compilación y A-01 de TASK-04 al cerrar el incremento 1; A-03 de TASK-05 en el incremento 3 y consolidación en TASK-07. No esperar a TASK-07 para comprobar el modelo.
- **Criterios de finalización:** contrato implementado y revisión sin cambios a valores históricos, estados o personalidad; pruebas asociadas aprobadas en ejecución antes del cierre definitivo.
- **Complejidad estimada:** baja.

### TASK-02 — Integrar la fábrica conservando la generación inicial

- **Objetivo:** permitir creación, vista previa y restauración de Capybara mediante el recorrido existente.
- **Archivos involucrados:** modificar `src/Services/PetManager.cs` y `test/VSPets.Test/PetCreationTests.cs`; consultar selector, paquete y comandos.
- **Cambios previstos:** añadir el caso de fábrica con color explícito/null; sumar DataRow de Capybara y casos que comprueben tipo concreto, tipo lógico y color. No modificar `AddRandomPetAsync()`, altas, bajas, ocultación ni persecución.
- **Dependencias:** TASK-01.
- **Requerimientos y criterios:** SC-01, SC-02, SC-05, SC-06, SC-08, SC-10; AC-01, AC-02, AC-03, AC-11, AC-13, AC-14, AC-15, AC-16, AC-17.
- **Estrategia de verificación:** A-01 y revisión R-01 de la lista cerrada de candidatas en el incremento 1; integración manual M-01, M-04, M-05 y M-06 tras el dibujo. Una muestra aleatoria sin Capybara no demuestra exclusión: la evidencia determinante es la lista y su uso.
- **Criterios de finalización:** fábrica devuelve Capybara con los tres colores y null; se conserva regresión de especies anteriores; el diff no altera candidatas iniciales ni lógica compartida.
- **Complejidad estimada:** baja.

### TASK-03 — Dibujar y animar Capybara

- **Objetivo:** proporcionar apariencia propia en icono, vista previa y mascota activa.
- **Archivos involucrados:** modificar `src/Animation/ProceduralSpriteRenderer.cs`; consultar `PetControl.xaml.cs` y `PetState.cs`.
- **Cambios previstos:** caso explícito y método de dibujo; reutilizar paletas y contornos, `GetLegPositions`, cantidad/duración de frames y caché. Mantener todas las geometrías dentro del bitmap considerando extremos de animación. Representar los rasgos aprobados sin reutilizar el dibujo genérico o Bear como resultado final.
- **Dependencias:** TASK-01; integración de extremo a extremo requiere TASK-02.
- **Requerimientos y criterios:** SC-03, SC-04, SC-07, SC-10; AC-04, AC-06, AC-08, AC-09.
- **Estrategia de verificación:** A-04 de TASK-06 y compilación de ambos consumidores del renderer al cerrar el incremento 2; revisión visual M-02 en el incremento 4. Revisar orientación izquierda/derecha y los tres colores a 20/26/36/48 píxeles.
- **Criterios de finalización:** dibujo específico conectado y renderizado básico aprobado; apariencia y ausencia de recortes confirmadas en TASK-08. No declarar corrección visual únicamente por tests.
- **Complejidad estimada:** media.

### TASK-04 — Probar contrato y comportamiento de la especie

- **Objetivo:** cubrir comportamiento relevante sin duplicar ni generalizar toda la suite BasePet.
- **Archivos involucrados:** crear `test/VSPets.Test/CapybaraTests.cs`; consultar `BasePetTests.cs`, `PetBehaviorSettings.cs`, `AssemblyInfo.cs`; complementar pruebas de fábrica en `PetCreationTests.cs` si corresponde.
- **Cambios previstos:** A-01 para identidad, color por defecto, paleta exacta, colores explícitos y Random, nombres de la lista, nombre explícito/renombrado, Guid independiente, saludo/emoji y tamaños. A-02 para Slow, movimiento, estados, frames, arrastre, reacciones a compilación y banderas comunes desactivadas. Restaurar banderas en finally y liberar modelos/eventos cuando corresponda.
- **Dependencias:** TASK-01 y TASK-02.
- **Requerimientos y criterios:** SC-01, SC-02, SC-03, SC-04, SC-05, SC-09; AC-02, AC-03, AC-05, AC-06, AC-07, AC-08, AC-09, AC-10, AC-13 (identidades, no eliminación UI).
- **Estrategia de verificación:** ejecutar A-01/A-02 al cerrar el incremento 1; usar avance temporal explícito y posiciones alejadas de bordes. Comprobar NaturalSpeed Slow y desplazamientos dentro de los límites derivados del factor existente 0.6 y variación individual 0.8–1.2, para el ajuste global efectivo. No exigir distancias idénticas entre animales ni que una muestra produzca todos los nombres/colores. La configuración global desde VS y persecución quedan cubiertas también por M-03.
- **Criterios de finalización:** pruebas deterministas salvo selección cuya pertenencia se valida; no dependen de frecuencia de resultados aleatorios, reloj real ni cambios privados por reflexión; suite pasa sin contaminar estado global.
- **Complejidad estimada:** media.

### TASK-05 — Probar persistencia y compatibilidad del contrato

- **Objetivo:** demostrar serialización/deserialización y preservación del significado de datos anteriores.
- **Archivos involucrados:** crear `test/VSPets.Test/CapybaraPersistenceTests.cs`; consultar `PetPersistenceService.cs`, `PetEnums.cs`, fábrica y restauración en `VSPetsPackage.cs`, sin modificarlos.
- **Cambios previstos:** A-03 con JsonConvert y PetData en memoria. Round-trip de colección mixta, nombres explícitos/renombrados, los tres colores y cuatro tamaños. Comprobar campos y valores numéricos; reconstruir por fábrica y reaplicar nombre/tamaño como el flujo existente. Usar fixtures JSON literales anteriores al cambio con números fijos para Cat=0 hasta Tiger=14, colores existentes y tamaños 20/26/36/48. No generar esos valores esperados a partir de los enums nuevos.
- **Dependencias:** TASK-01 y TASK-02.
- **Requerimientos y criterios:** SC-06, SC-07, SC-09, SC-10; AC-11, AC-12, AC-14 (complementado por ciclo real manual).
- **Estrategia de verificación:** ejecutar A-03 al cerrar el incremento 3; contrastar valores históricos y los cuatro atributos; confirmar que no aparecen identidad de ejecución, posición, frame o estado en el JSON. Usar la dependencia Newtonsoft.Json ya consumida por el proyecto; confirmar resolución al restaurar sin actualizar paquetes. No invocar el servicio contra el archivo personal desde tests unitarios.
- **Criterios de finalización:** fixtures antiguos y round-trip nuevo pasan sin alterar contrato o valores previos. Diferenciar expresamente esta evidencia del guardado/cierre/restauración real, reservado a M-05.
- **Complejidad estimada:** media.

### TASK-06 — Probar el renderizado básico

- **Objetivo:** detectar errores de integración del dibujo, dimensiones y animación.
- **Archivos involucrados:** crear `test/VSPets.Test/CapybaraRenderingTests.cs`; consultar renderizador y proyecto MSTest.
- **Cambios previstos:** A-04 recorre tres colores, cuatro tamaños, nueve estados y cada frame válido según `GetFrameCount`. Comprobar bitmap no nulo, dimensiones correctas, congelado y contenido no transparente. Comprobar variación entre frames de locomoción para detectar una animación visualmente estática accidental. No introducir snapshots de referencia ni comparación automatizada de parecido.
- **Dependencias:** TASK-03.
- **Requerimientos y criterios:** SC-03, SC-04, SC-09; AC-04, AC-06, AC-08.
- **Estrategia de verificación:** ejecutar A-04 al cerrar el incremento 2, con WPF en STA usando un hilo dedicado de prueba, propagar excepciones al hilo de MSTest y establecer espera acotada; conservar DoNotParallelize. Limpiar caché entre grupos cuando haga falta para evitar dependencia del orden. Usar APIs existentes sin cambiar el renderer para exponer internals.
- **Criterios de finalización:** matriz completa sin fallos, imágenes con contenido y locomoción con frames distintos; semejanza, orientación y recortes siguen pendientes hasta M-02.
- **Complejidad estimada:** media.

### TASK-07 — Compilar y ejecutar verificaciones automatizadas

- **Objetivo:** consolidar la validación de solución completa, regresiones y umbrales configurados tras las verificaciones de los incrementos anteriores.
- **Archivos involucrados:** leer `VSPets.slnx`, proyectos y `.github/workflows/build.yaml`; generar salidas habituales de compilación y `TestResults`, sin cambios previstos a configuración.
- **Cambios previstos:** ninguno de producto; ejecutar restauración, compilación Release y pruebas A-01 a A-04 junto con toda la suite existente. Revisar R-01: diff, enums, lista inicial, contrato, dependencias, manifiesto y ausencia de cambios laterales.
- **Dependencias:** TASK-01 a TASK-06.
- **Requerimientos y criterios:** SC-07, SC-08, SC-09, SC-10 y soporte de todos los AC; no sustituye aceptación manual.
- **Estrategia de verificación:** comandos de la sección 7; revisar TRX y Cobertura; comprobar 20 % de líneas y 13 % de ramas mediante el criterio del workflow. Compilar benchmarks por sus fuentes enlazadas sin ejecutarlos.
- **Criterios de finalización:** restore/build/test correctos, advertencias tratadas como errores y umbrales satisfechos; evidencias registradas. Si falla el entorno, registrar bloqueo y tarea incompleta, sin cambiar framework o paquetes por conveniencia.
- **Complejidad estimada:** media.

### TASK-08 — Validar integración y apariencia en Visual Studio

- **Objetivo:** verificar los recorridos de usuario que no quedan demostrados por pruebas unitarias.
- **Archivos involucrados:** VSIX resultante y archivo de datos de un perfil de prueba aislado; consultar selector, controles, opciones y paquete. Sin cambios previstos a esos componentes.
- **Cambios previstos:** ejecutar M-01 a M-06 y registrar por AC el resultado observado, entorno y evidencia; ajustar únicamente el dibujo de Capybara si la revisión revela defectos propios, repitiendo verificaciones afectadas. Una corrección en código obliga a recompilar y volver a ejecutar pruebas pertinentes.
- **Dependencias:** TASK-07.
- **Requerimientos y criterios:** SC-01 a SC-10; AC-01 a AC-17, con énfasis en presentación, ciclo de vida y persistencia real.
- **Estrategia de verificación:** checklist manual de la sección 7, con mascotas existentes como control y evidencia visual. No editar spec.md para cambiar estados sin autorización específica.
- **Criterios de finalización:** cada AC tiene evidencia suficiente o una limitación explícita; cualquier AC bloqueado permanece sin verificar y evita declarar aceptación completa. Cierre con mascotas ocultas sigue fuera del alcance de corrección. No publicar ni hacer commit.
- **Complejidad estimada:** media.

## 4. Orden, incrementos y seguimiento

Orden de ejecución: **TASK-00 → TASK-01 → TASK-02 → TASK-04 → TASK-03 → TASK-06 → TASK-05 → TASK-07 → TASK-08**. Se conservan los identificadores; el orden numérico no determina el orden de ejecución.

### Incrementos y verificaciones de salida

| Incremento | Tareas en orden | Estado intermedio esperado | Verificación obligatoria al cierre |
|---|---|---|---|
| 0 | TASK-00 | Código original, sin implementación de Capybara. | B-00: Git y herramientas registrados; restore, build de toda la solución y suite existente; conservar resultados iniciales y errores preexistentes. Sin baseline utilizable, bloquear cambios hasta resolver el impedimento o recibir autorización explícita para continuar con limitaciones. |
| 1 | TASK-01, TASK-02, TASK-04 | Catálogo, modelo y fábrica integrados; aún falta dibujo específico. | Restaurar si corresponde, compilar toda la solución y ejecutar A-01/A-02 más la suite existente; revisar valores del enum, caso de fábrica y lista inicial. Comparar fallos con B-00. La UI puede mostrar el fallback genérico: no aceptar apariencia, preview o renderizado de Capybara por ese resultado. |
| 2 | TASK-03, TASK-06 | Modelo, fábrica y renderizador conectados; faltan pruebas nuevas de contrato JSON y revisión manual completa. | Compilar solución y consumidores enlazados del renderer; ejecutar A-04 más A-01/A-02 y regresión existente. Revisar caso de dibujo, dimensiones y frames. Un bitmap válido no verifica parecido, ausencia de recortes ni integración visual; M-02 sigue pendiente. |
| 3 | TASK-05 | Integración de código y pruebas automatizadas previstas completa; ciclo real de VS aún pendiente. | Restaurar si corresponde, compilar y ejecutar A-03 más A-01/A-02/A-04 y suite existente. Comparar fixtures históricos y round-trip sin cambiar contrato. El test en memoria no acredita guardado/restauración real ni eliminación persistida en VS. |
| 4 | TASK-07, TASK-08 | Verificación final automatizada y manual de la integración. | Consolidar build/tests/cobertura y R-01; ejecutar M-01 a M-06. Registrar evidencia por AC y configuraciones no probadas. Fallos o bloqueos impiden declarar aceptación completa. |

Cada incremento conserva logs, comandos, códigos de salida y resultados propios en un directorio de ejecución diferente. Para incrementos 1 a 3 se ejecuta la suite completa disponible, que incluye las pruebas nuevas indicadas y la regresión existente; no se difieren todas las pruebas a TASK-07. Restaurar siempre en el incremento 0 y cuando falten assets o cambien entradas de restauración; compilar después de cambios y antes de usar --no-build. TASK-07 consolida evidencia y comprueba umbrales finales, sin ser la primera ejecución de pruebas.

Durante TASK-01, antes de TASK-02, el enum puede aparecer en el selector mientras la fábrica aún devuelve Cat por fallback. Durante el incremento 1, antes de TASK-03, la fábrica ya devuelve Capybara pero el renderer puede dibujar una mascota genérica. Estos estados son transitorios y no constituyen integración completa ni evidencia de aceptación visual; no desplegar la extensión como funcionalidad terminada. Las pruebas tempranas deben comprobar tipo concreto y propiedades del modelo, sin depender de que el fallback produzca una imagen.

### Dependencias y reglas de avance

TASK-00 precede a toda modificación de código o pruebas. Se mantienen las dependencias técnicas: TASK-02 depende de TASK-01; TASK-03 de TASK-01, y la integración completa requiere TASK-02; TASK-04 y TASK-05 dependen de TASK-01/02; TASK-06 de TASK-03; TASK-07 de todas las tareas de código/pruebas; TASK-08 de TASK-07. Además, el orden de incrementos es una dependencia de ejecución: no avanzar al siguiente sin registrar su verificación de salida satisfactoria o una excepción explícitamente autorizada.

Las dependencias técnicas requieren entregables disponibles y verificaciones pertinentes del incremento, no necesariamente cierre de todas las evidencias futuras de una tarea. TASK-01 puede permanecer Ready for Verification hasta A-03 y TASK-03 hasta M-02, sin impedir las tareas que producen esas evidencias. Registrar qué parte pasó y cuál queda pendiente; esto evita una dependencia circular entre implementación y verificación. Una tarea solo pasa a Completed cuando satisface todos sus criterios de finalización.

Un fallo nuevo atribuible a Capybara se resuelve dentro del alcance autorizado y se repiten las comprobaciones afectadas antes de avanzar. Un error preexistente no se corrige sin autorización: registrar evidencia anterior/posterior e impacto, y marcar Blocked si impide verificar o continuar. Si no puede determinarse su origen, registrar esa incertidumbre, sin atribuirlo automáticamente a la línea base. No ignorar fallos, omitir tests ni cambiar umbrales para conseguir una salida satisfactoria.

### Estados de seguimiento

| Estado | Significado y evidencia requerida |
|---|---|
| Pending | Trabajo no iniciado. No implica resultado esperado cumplido. |
| In Progress | Trabajo iniciado; registrar actividad y cambios o comandos ejecutados. |
| Ready for Verification | Entregable preparado, con alguna verificación requerida aún pendiente; indicar cuáles. |
| Completed | Todos los criterios de finalización satisfechos con evidencia identificable. No implica que todos los AC relacionados estén verificados si también dependen de otras tareas. |
| Blocked | Impedimento concreto para avanzar o verificar; registrar causa, impacto, evidencia y acción/autorización necesaria. |

Flujo habitual: Pending → In Progress → Ready for Verification → Completed. Un impedimento lleva a Blocked; una vez resuelto se vuelve a In Progress o Ready for Verification según corresponda, conservando el historial. Si cambia un entregable ya verificado, reabrir las tareas y evidencias afectadas. El estado de aprobación del plan es independiente de estos estados.

### Tabla de seguimiento

Al 2026-12-17 las nueve tareas están completadas. Las secciones de ejecución conservan los estados históricos de cada etapa.

| Tarea | Incremento | Estado | Evidencias de verificación | Verificaciones pendientes | Bloqueos y acción requerida |
|---|---|---|---|---|---|
| TASK-00 | 0 | Completed | B-00, sección 11. Restore y build correctos, 84 pruebas aprobadas y cobertura superior a ambos mínimos. | Ninguna para B-00. | NU1301 resuelto para esta ejecución con permiso puntual. |
| TASK-01 | 1 | Completed | A-01/A-02 y compatibilidad numérica A-03 satisfactorias. | Ninguna del modelo. | Ninguno. |
| TASK-02 | 1 | Completed | Tipo concreto, DataRow, R-01 y validación de creación, administración, restauración e inicio (M-01, M-04 a M-06, sección 19). | Ninguna. | Ninguno. |
| TASK-04 | 1 | Completed | Sección 14, A-01/A-02 y regresión 103/103. | Ninguna del modelo en este incremento. | Ninguno. |
| TASK-03 | 2 | Completed | A-04 y mosaico (sección 15). Vista previa, cuatro tamaños sin recortes y nueve estados en Visual Studio (AC-04, AC-06 y AC-08). | Ninguna para los AC. | Ninguno. |
| TASK-06 | 2 | Completed | Matriz A-04 completa, 336 frames y suite 106/106. | Ninguna de A-04. | Ninguno. |
| TASK-05 | 3 | Completed | A-03 en memoria 22/22 y regresión 128/128 (sección 16). | Ninguna. M-05 registrado en TASK-08. | Ninguno. |
| TASK-07 | 4 | Completed | Sección 17. Build, 128/128, cobertura y R-01. | Ninguna automatizada. | Ninguno. |
| TASK-08 | 4 | Completed | Informe manual del usuario en Visual Studio, AC-01 a AC-17 (sección 19). | Ninguna para los AC. | Ninguno. |

Al ejecutar, actualizar esta tabla y añadir registros fechados por tarea/incremento con: revisión de Git y estado local evaluado, entorno, comando o procedimiento, resultado y código de salida, ruta de logs/TRX/Cobertura o evidencia manual, verificaciones pendientes, y vínculo con los AC correspondientes. Para bloqueos incluir origen conocido o incierto, reproducción, impacto, acción necesaria y autorización recibida cuando aplique. Conservar la evidencia de baseline sin sobrescribirla. B-00 es evidencia transversal de ejecución previa, no añade requerimientos ni altera la matriz funcional siguiente.
## 5. Matriz de trazabilidad

A = automatizada propuesta; M = manual propuesta; R = revisión estática propuesta. Todos los resultados de esta matriz están **pendientes de ejecución**. Una fila con varias pruebas exige reunir las evidencias complementarias, no sustituir una por otra.

| Requerimientos | Criterio | Tareas | Pruebas/evidencia prevista |
|---|---|---|---|
| SC-01 | AC-01 | TASK-01, TASK-02, TASK-08 | M-01: presencia, etiqueta, selección y ambas entradas. |
| SC-01, SC-02 | AC-02 | TASK-01, TASK-02, TASK-04, TASK-08 | A-01: fábrica con cada color; M-01: alta confirmada. |
| SC-02, SC-03 | AC-03 | TASK-01, TASK-02, TASK-04, TASK-08 | A-01: pertenencia de Random; M-01: vista previa y alta. |
| SC-03 | AC-04 | TASK-03, TASK-06, TASK-08 | A-04: frames; M-01/M-02: avance visible en diálogo. |
| SC-02 | AC-05 | TASK-01, TASK-04 | A-01: nombre no vacío perteneciente a lista, nombre explícito. |
| SC-03 | AC-06 | TASK-03, TASK-04, TASK-06, TASK-08 | A-01/A-04: tamaños y dimensiones; M-02: ausencia de recortes. |
| SC-04 | AC-07 | TASK-01, TASK-04, TASK-08 | A-02: Slow y movimiento; R-01: ruta común; M-03: velocidad global y persecución. |
| SC-04 | AC-08 | TASK-03, TASK-04, TASK-06, TASK-08 | A-02/A-04: nueve estados y frames; M-02/M-03: presentación real. |
| SC-04, SC-05 | AC-09 | TASK-04, TASK-08 | A-02: arrastre/reacciones del modelo; M-03: pelota, encuentros y compilación. |
| SC-04 | AC-10 | TASK-04, TASK-08 | A-02: banderas desactivadas; M-03: opciones aplicadas desde VS. |
| SC-06 | AC-11 | TASK-02, TASK-05, TASK-08 | A-03: round-trip; M-05: guardar, cerrar y restaurar. |
| SC-07 | AC-12 | TASK-01, TASK-05, TASK-07, TASK-08 | A-03: fixtures numéricos históricos; R-01; M-05: carga real. |
| SC-05 | AC-13 | TASK-02, TASK-04, TASK-08 | A-01: identidades distintas; M-04: eliminación selectiva y total. |
| SC-05, SC-06 | AC-14 | TASK-02, TASK-05, TASK-08 | A-03: colección sin eliminada; M-04/M-05: no reaparece tras guardar. |
| SC-08 | AC-15 | TASK-02, TASK-07, TASK-08 | R-01: lista cerrada y llamada inicial; M-06: inicio y restauración diferenciados. |
| SC-01, SC-05 | AC-16 | TASK-02, TASK-08 | M-01: cancelar no cambia colección activa. |
| SC-05 | AC-17 | TASK-02, TASK-08 | M-04: ocultar/mostrar conserva cuatro atributos en misma sesión. |
| SC-09 | Transversal AC-01 a AC-17 | TASK-04 a TASK-08 | A-01 a A-04, regresión completa, cobertura y M-01 a M-06. |
| SC-07, SC-10 | Restricciones transversales | TASK-01 a TASK-08 | R-01: net48, dependencias/destinos intactos, sin mecánicas, refactorizaciones ni correcciones ajenas. |

## 6. Riesgos y mitigaciones

| Riesgo | Mitigación propuesta | Evidencia/límite |
|---|---|---|
| Reordenar enums cambia interpretación de JSON histórico | Añadir al final; fixtures con valores literales históricos, no derivados del enum nuevo. | A-03 y R-01. |
| Un registro incompleto devuelve Cat o dibujo genérico | Comprobar tipo concreto en fábrica y revisar caso explícito del renderer. | A-01, R-01 y M-02. Un bitmap válido no prueba identidad visual. |
| Poco espacio en Tiny, contornos claros o orientación invertida | Márgenes con desplazamientos máximos y orientación izquierda coherente con BasePet; probar colores, tamaños y direcciones. | A-04 más M-02; no hay imagen de referencia aprobada. |
| Random y variaciones individuales generan tests inestables | Validar pertenencia, no distribución; controlar tiempo/posición y usar límites de movimiento. | A-01/A-02; no imponer nombres únicos. |
| Tests WPF requieren STA y estado global puede contaminar suites | Hilo STA de prueba con propagación de fallos, espera acotada, limpieza y finally; conservar no paralelismo. | A-02/A-04 y suite completa. |
| Confundir Slow con lentitud absoluta | Heredar factor natural 0.6 y conservar persecución de PetManager a 180 px/s. | R-01 y M-03; no cambiar mecánica común. |
| Pruebas de DTO no prueban persistencia real | Separar serialización en memoria del ciclo real de VS. | A-03 + M-05. |
| Archivo de mascotas compartido incluso con instancia experimental | Usar cuenta/perfil de Windows de prueba aislado: el servicio usa APPDATA y no RootSuffix. | M-05; no sobrescribir datos personales. |
| Guardado vacío al cerrar ocultas y otros defectos previos | Mantener exclusión aprobada; probar ocultar/mostrar dentro de sesión y guardar visibles para aceptación de persistencia. | Inferencia preexistente no reproducida; registrar hallazgos sin corregirlos aquí. |
| Renderer enlazado también en benchmarks | No depender de la clase Capybara desde el dibujo; usar PetType/estado/color y compilar toda la solución. | TASK-07. |
| Entorno VSIX/net48 o dependencia transitiva no disponible | Comprobar prerequisitos al iniciar ejecución; reportar bloqueo concreto sin actualizar paquetes/framework incidentalmente. | No comprobado durante Planning. |
| Crecimiento de variantes en caché | Reutilizar clave, límite y precalentamiento existentes; observar errores o pausas visibles en revisión. | Sin objetivos nuevos de CPU/memoria ni benchmarks obligatorios. |

## 7. Estrategia de verificación

### Automatización y compilación

A-01: contrato/fábrica en CapybaraTests y PetCreationTests. A-02: comportamiento compartido en CapybaraTests. A-03: JSON/compatibilidad en CapybaraPersistenceTests. A-04: WPF en CapybaraRenderingTests. Mantener BasePetTests, BallTests y los casos anteriores de PetCreationTests como regresión; no convertir esas clases en infraestructura genérica.

Prerrequisitos: Windows, MSBuild con soporte para la solución .slnx, SDK .NET 9.0.x usado por CI, targeting pack net48 y herramientas de extensión Visual Studio. Comprobar versiones/herramientas en TASK-00 antes de ejecutar. Los siguientes comandos son una plantilla para la línea base y cada incremento; no se ejecutan durante Planning. Desde la raíz:

```powershell
msbuild VSPets.slnx /v:m /t:Restore /p:Configuration=Release
msbuild VSPets.slnx /v:m /m /warnaserror /p:Configuration=Release /p:DeployExtension=False
dotnet test test\VSPets.Test\VSPets.Test.csproj --configuration Release --no-build --no-restore --verbosity normal --results-directory TestResults --logger "trx;LogFileName=test-results.trx" --blame-hang --blame-hang-timeout 2m --blame-hang-dump-type none --collect "Code Coverage;Format=Cobertura"
git diff --check
```

Conservar códigos de salida, TRX y reporte Cobertura. Comprobar line-rate >= 0.20 y branch-rate >= 0.13 como hace el paso adicional del workflow; dotnet test por sí solo no impone esos mínimos. No ejecutar los pasos de estampado de versión/publicación de CI. No son obligatorios benchmarks específicos ni ejecución de BenchmarkDotNet. Si hay cambios después de una ejecución, recompilar y repetir las verificaciones afectadas antes del cierre.

### Conservación de evidencia por incremento

Usar los comandos anteriores con `--results-directory` apuntando a un directorio distinto por ejecución: `TestResults/Baseline/<ejecucion>` para B-00 y `TestResults/Incremento-1/<ejecucion>` hasta `TestResults/Incremento-4/<ejecucion>` para los siguientes incrementos. `<ejecucion>` es un identificador real, por ejemplo fecha/hora, que se sustituirá al ejecutar. Capturar también logs de restore/build y códigos de salida en ese directorio. No reutilizar resultados de pruebas previas como evidencia de una compilación nueva ni sobrescribir la línea base.

En TASK-00 ejecutar exclusivamente la suite que ya existe, sin pruebas Capybara; en cada cierre posterior ejecutar la suite disponible según la sección 4. Registrar cobertura inicial y su evolución; los umbrales finales de TASK-07 permanecen intactos. Si restore o build falla, registrar tests como no ejecutados; no ejecutar --no-build contra salidas anteriores. Si alguna prueba falla, conservar el TRX y comparar con B-00 antes de clasificar el problema. Estos procedimientos no autorizan corregir defectos preexistentes.

### Revisión manual en Visual Studio

Registrar versión/arquitectura de Visual Studio, tema y escala de pantalla. Conservar los destinos amd64/arm64 declarados; informar explícitamente cuáles se probaron, sin afirmar validación de configuraciones no ejecutadas.

| ID | Recorrido y resultado esperado, aún no verificado |
|---|---|
| M-01 | Abrir selector desde menú del IDE y menú contextual; seleccionar Capybara, comprobar etiqueta/icono, tres colores y Random, vista previa animada Large y altas correctas. Cambiar especie/color y cancelar: contar mascotas antes/después y comprobar que no se agregó ninguna. |
| M-02 | Revisar cuerpo, cabeza, hocico, orejas, patas y ausencia de cola prominente. Examinar tres colores por cuatro tamaños, ambas direcciones y nueve estados en mascota activa; revisar legibilidad sobre temas claro/oscuro y alto contraste. Tiny/Medium/Large pueden prepararse mediante DTO válidos en el perfil aislado, sin nuevo selector. Para estados transitorios usar interacciones y, si hace falta, el depurador sobre APIs existentes; registrar si la evidencia proviene de un estado forzado. No confundir salida completa por Exiting con recorte del dibujo. |
| M-03 | Caminar/correr y cambiar velocidad global; perseguir/capturar pelota con reglas comunes; arrastrar y soltar, encuentros y compilación correcta/fallida; desactivar y reactivar opciones de animación/comportamiento. Observar la respuesta y comparar una especie existente como control. Restaurar opciones de prueba al terminar. |
| M-04 | Crear dos capybaras y otra especie, renombrar, eliminar una Capybara comprobando que sobreviven las demás; ocultar y mostrar en la misma sesión conservando nombre/tipo/color/tamaño; eliminar todas y comprobar colección vacía. |
| M-05 | En cuenta Windows de prueba, con RememberPets activo y mascotas visibles, guardar/cerrar normalmente y reabrir; confirmar cuatro atributos en colección mixta y tamaños preparados. Repetir tras eliminar una y tras eliminar todas: no deben reaparecer. Cargar JSON histórico válido y comprobar especies/colores/nombres/tamaños. Con RememberPets desactivado, no exigir restauración. No exigir persistencia de Guid/posición/estado ni robustez adicional ante cierres abruptos. |
| M-06 | Con AutoSpawnOnStartup activo y sin colección restaurable, observar generación inicial; corroborar estáticamente que la lista excluye Capybara. Luego restaurar una guardada y comprobar que sí aparece. La observación aleatoria complementa, pero no reemplaza, la revisión de la lista de candidatas. |

Para cada AC registrar resultado esperado, observación, evidencia (test/TRX, captura o nota de reproducción), entorno y estado: no ejecutado, bloqueado, fallido o verificado. Solo marcar verificado cuando exista evidencia suficiente de todas sus partes. Los resultados se registrarán en el informe de ejecución; este plan no declara resultados y no autoriza modificar spec.md.

## 8. Decisiones técnicas y límites

No quedan decisiones funcionales abiertas. Las decisiones técnicas de este documento (valor 15, orientación izquierda, archivos de tests y STA dedicado) quedan aprobadas con el plan el 2026-12-17; su implementación no está autorizada en este incremento.

Quedan para ejecución, sin ampliar requisitos:

- Ajustar coordenadas y márgenes exactos del dibujo mediante A-04/M-02. Los rasgos están aprobados, pero no existe una imagen de referencia; la revisión visual sigue siendo necesaria.
- Seleccionar instalación de Visual Studio, arquitectura disponible y cuenta Windows aislada para la verificación. Si no están disponibles, registrar bloqueo manual sin declarar aceptación completa.
- La referencia transitiva a Newtonsoft.Json solo resolvió la compilación. La sección 16 documenta el ajuste necesario en MSTest.

## 9. Fuentes consultadas y estado del entregable

Se consultaron CLAUDE.md, docs/architecture.md, docs/features/capybara/spec.md, .editorconfig y las instrucciones Toolkit de .github/instructions/vsixtoolkit.instructions.md; la solución, proyectos productivo/MSTest/benchmarks, manifiesto y workflow; PetEnums, PetState, BasePet, Cat, Bear, PetBehaviorSettings, PetManager, PetPersistenceService, VSPetsPackage, General, StatusBarInjector, selector, PetControl y ProceduralSpriteRenderer; PetCreationTests, BasePetTests y configuración DoNotParallelize. La revisión abarca lecturas completas y secciones relevantes; no constituye auditoría exhaustiva del repositorio.

Durante Planning y su refinamiento solo se modificó este documento y TASK-00 no se ejecutó. Posteriormente se aprobó el plan y se autorizó TASK-00: sus resultados parciales constan en la sección 10. Se revisará la coherencia de IDs, dependencias y cobertura de la matriz, y se comprobará que spec.md, CLAUDE.md y architecture.md permanezcan intactos respecto del inicio de esta tarea.

**El primer intento se documenta en la sección 10 y la resolución en la sección 11.**
## 10. Primer intento B-00 — 2026-12-17

**Autorización:** plan aprobado por el usuario; ejecutar exclusivamente TASK-00. **Estado final: Blocked**. Historial: Pending → In Progress (inventario) → Blocked (restauración). No se inició incremento 1.

### Fuentes y Git

Rama `feature/capybara`; HEAD `98922b3e599a5d179fc806ed41ea11265dae3522`. Estado inicial: `M docs/features/capybara/spec.md` y `?? docs/features/capybara/plan.md`. Cambios documentales previos preservados; `git diff -- src test` vacío. No se cambiaron rama, fuentes, pruebas ni dependencias declaradas; no se realizaron commits, reversiones ni correcciones.

### Entorno observado

- Windows 10.0.26300, win-x64.
- Visual Studio Community 2026, versión 18.13.2 (instalación 18.13.12514.329), ruta `C:\Program Files\Microsoft Visual Studio\18\Community`.
- MSBuild para .NET Framework 18.13.2.60702; ejecutable `MSBuild\Current\Bin\MSBuild.exe` bajo esa instalación. No figura en PATH; se utilizó ruta absoluta. La solución .slnx fue reconocida durante Restore.
- VSSDK detectado mediante vswhere con Microsoft.VisualStudio.Component.VSSDK. Directorio de referencias .NETFramework/v4.8 presente; compilación aún no demuestra suficiencia del targeting pack.
- dotnet en `C:\Program Files\dotnet\dotnet.exe`; SDK instalado 11.0.101, host 11.0.1 x64; MSBuild del SDK 18.12.4. Sin global.json ni workloads dotnet instalados. SDK 9.0.x de CI no instalado: diferencia de entorno registrada, sin instalar ni actualizar nada. El runtime 9.0.23 presente no sustituye al SDK 9.
- Visual Studio no se abrió; cuenta aislada para validación manual no comprobada.

### Comandos ejecutados y resultados

Inventario: `git status --short`, `git branch --show-current`, `git rev-parse HEAD`, `git diff -- src test`, `Get-Command msbuild,dotnet`, `dotnet --info`, `vswhere -all -products '*' -format json`, búsqueda de MSBuild con vswhere, consulta del componente VSSDK, `MSBuild.exe -version` y `Test-Path` del directorio net48. Se leyeron instrucciones y documentos de contexto.

Restauración ejecutada desde la raíz, capturando salida y LASTEXITCODE:

```powershell
& 'C:\Program Files\Microsoft Visual Studio\18\Community\MSBuild\Current\Bin\MSBuild.exe' VSPets.slnx /v:m /t:Restore /p:Configuration=Release
```

**Resultado: salida 1.** NU1301 en VSPets.csproj y VSPets.Test.csproj: no se puede cargar https://api.nuget.org/v3/index.json porque no se puede resolver el nombre remoto api.nuget.org. El log informa un proyecto de tres actualizado para restauración. No se obtuvo restauración completa. Se detuvo la ejecución al primer bloqueo; no se intentaron instalaciones, cambios de paquetes, correcciones ni rutas alternativas de red.

| Etapa | Resultado observado |
|---|---|
| Git/herramientas | Inventario completado con diferencias de entorno indicadas. |
| Restore | Fallido, código 1, NU1301 por resolución de nombre. |
| Build | No ejecutado por fallo previo de Restore. |
| Tests existentes | No ejecutados. Aprobadas/fallidas/omitidas: no disponibles; no hubo ejecución ni descubrimiento, por lo que no se informa cero como resultado de una suite. |
| Cobertura | No obtenida; no hay TRX/Cobertura ni evaluación de umbrales. |
| Advertencias | No aparecen advertencias MSBuild/NuGet en el log de restore; no se evaluaron advertencias de compilación. El shell emitió “Attempting to perform the InitializeDefaultDrives operation on the FileSystem provider failed”; las lecturas y el proceso MSBuild pudieron ejecutarse. |

El error se observa antes de implementar Capybara y corresponde al acceso a NuGet en este entorno. No se determina si su causa es DNS, conectividad o restricciones del entorno; no prueba un defecto del código ni permite certificar que la solución original compila o pasa pruebas.

### Evidencias y bloqueo

Directorio: [TestResults/Baseline/20261217-incremento0](../../../../TestResults/Baseline/20261217-incremento0).
Archivos: `git-before.txt`, `source-diff-before.txt`, `msbuild-path.txt`, `msbuild-version.txt`, `vssdk.txt`, `dotnet-info.txt`, `restore.log`, `restore-exit.txt` y `git-after.txt`.

Acción pendiente: habilitar/resolver el acceso a NuGet y autorizar reanudación de TASK-00; también considerar la diferencia entre SDK local 11 y SDK 9 de CI. No se cambió el entorno para resolverla. Reanudar con nueva evidencia sin sobrescribir esta ejecución; completar restore/build/test antes de declarar baseline satisfactoria.

Estado Git final esperado y comprobado al cierre: mismos cambios documentales (`spec.md` modificado previamente, `plan.md` sin seguimiento y actualizado en esta ejecución), sin diff en src/test. Las evidencias bajo TestResults son salidas locales ignoradas por Git. No se marca ningún AC como verificado. **No estamos preparados para iniciar incremento 1 con una línea base validada. Se espera autorización del usuario.**

## 11. Reanudación y cierre de B-00 — 2026-12-17

El usuario autorizó reanudar exclusivamente TASK-00. La tarea pasó de Blocked a In Progress y luego a Completed. La sección 10 conserva el intento fallido. TASK-01 a TASK-08 siguen en Pending.

**Evidencia manual aportada por el usuario.** Al ejecutar VSPets con F5 desde Visual Studio se abrió correctamente la instancia experimental y la extensión funcionó. Esta observación corresponde a la versión original. Quedan pendientes la validación de Capybara y la confirmación del perfil aislado para TASK-08.

**Diagnóstico de red.** Con [Net.Dns]::GetHostAddresses('api.nuget.org') y curl.exe contra https://api.nuget.org/v3/index.json, el sandbox devolvió «Host desconocido» y curl terminó con código 6 sin respuesta HTTP. Fuera del sandbox las mismas consultas devolvieron 184.31.2.141 y 184.31.2.155 y HTTP 200. La comparación y el éxito de Restore con acceso puntual atribuyen NU1301 a la restricción de red del sandbox en esta sesión. La restricción sigue vigente para futuras ejecuciones. No se modificó la configuración de NuGet ni se omitieron errores.

**Comandos desde la raíz.** Se usaron los parámetros de CI y el directorio de resultados propio de esta ejecución.

```powershell
& 'C:\Program Files\Microsoft Visual Studio\18\Community\MSBuild\Current\Bin\MSBuild.exe' VSPets.slnx /v:m /t:Restore /p:Configuration=Release
& 'C:\Program Files\Microsoft Visual Studio\18\Community\MSBuild\Current\Bin\MSBuild.exe' VSPets.slnx /v:m /m /warnaserror /p:Configuration=Release /p:DeployExtension=False
dotnet test test\VSPets.Test\VSPets.Test.csproj --configuration Release --no-build --no-restore --verbosity normal --results-directory TestResults/Baseline/20261217-132446 --logger "trx;LogFileName=test-results.trx" --blame-hang --blame-hang-timeout 2m --blame-hang-dump-type none --collect "Code Coverage;Format=Cobertura"
```

| Etapa | Resultado y evidencia |
|---|---|
| Restore | Fuera del sandbox, salida 0. Dos proyectos restaurados y uno actualizado. Ver restore.log. |
| Build | El intento paralelo dentro del sandbox dejó de avanzar. Se interrumpió solo su árbol de procesos (salida 1, build.log). Se repitió el mismo comando fuera del sandbox con salida 0 en build-retry.log. Compilaron los tres proyectos y se generó el VSIX Release sin despliegue. No se identificó la causa interna del bloqueo de MSBuild. |
| Pruebas | Fuera del sandbox, salida 0. El TRX registra 84 ejecutadas, 84 aprobadas, 0 fallidas y 0 omitidas. Sin errores ni advertencias en la ejecución satisfactoria. |
| Cobertura | Líneas 1071/4625 (23,16 % frente al mínimo 20 %). Ramas 206/1272 (16,19 % frente al mínimo 13 %). Ambas copias del XML tienen el mismo SHA-256. |

[Directorio de evidencias](../../../../TestResults/Baseline/20261217-132446) con logs, códigos de salida por etapa, estado Git, [TRX](../../../../TestResults/Baseline/20261217-132446/test-results.trx) y [Cobertura](../../../../TestResults/Baseline/20261217-132446/fa15c2de-db66-4773-9d35-5c0773cf7f6a/earroyo_PCVLW11096_2026-12-17.13_27_56.cobertura.xml).

**Entorno y alcance.** MSBuild de Visual Studio 18.13.2.60702 y SDK 11.0.101 (único SDK listado por dotnet --list-sdks) permitieron completar la línea base net48. La ausencia del SDK 9.0.x es una diferencia con CI que no bloqueó esta ejecución local. No se instalaron SDK ni se actualizaron dependencias. Los permisos fueron puntuales.

Git antes y después en feature/capybara, HEAD 98922b3e599a5d179fc806ed41ea11265dae3522. Se conservó spec.md modificado previamente y plan.md sin seguimiento. Sin cambios en src o test ni commits. La línea base permite iniciar el incremento 1 cuando el usuario lo autorice. No se inició ese incremento ni se verificaron AC de Capybara.

## 12. Incremento 1 — TDD Red del 2026-12-17

En feature/capybara se agregó únicamente [CapybaraTests.cs](../../../../test/VSPets.Test/CapybaraTests.cs) al proyecto MSTest. Se usó el valor 15 previsto en la sección 2 para invocar la API existente sin depender de símbolos futuros. Esto permite observar el comportamiento de la fábrica aunque todavía falte el registro del enum.

| Prueba | Relación | Fallo observado en red.trx |
|---|---|---|
| PetType_Capybara_IsRegistered | TASK-01 y TASK-04, AC-01 (catálogo) | Enum.GetName devolvió null para 15. Se esperaba Capybara. |
| CreatePet_Capybara_PreservesSelectedColor | TASK-02 y TASK-04, AC-02 | Brown, LightBrown y Gray fallaron individualmente al recibir Cat en lugar de 15. |
| CreatePet_Capybara_NullColorUsesApprovedPalette | TASK-02 y TASK-04, AC-03 | Con null (Random) se recibió Cat en lugar de 15. |

PetType termina en Tiger (14). CreatePet deriva los valores desconocidos a Cat.CreateRandom(). La comprobación de especie precede a la de color para evitar que un gato aleatorio del mismo color pase la prueba. Las cuatro comprobaciones de color siguen sin ejecutarse. No se evaluó el selector visual.

Se reutilizaron las dependencias restauradas en B-00 sin cambios de proyecto. Comandos ejecutados con permisos puntuales fuera del sandbox como en la línea base.

```powershell
& 'C:\Program Files\Microsoft Visual Studio\18\Community\MSBuild\Current\Bin\MSBuild.exe' VSPets.slnx /v:m /m /warnaserror /p:Configuration=Release /p:DeployExtension=False
dotnet test test\VSPets.Test\VSPets.Test.csproj --configuration Release --no-build --no-restore --filter "FullyQualifiedName~VSPets.Test.CapybaraTests" --results-directory TestResults/Incremento-1/20261217-133317-Red --logger "trx;LogFileName=red.trx"
```

[Build Release](../../../../TestResults/Incremento-1/20261217-133317-Red/build.log) con salida 0. [Ejecución filtrada](../../../../TestResults/Incremento-1/20261217-133317-Red/test.log) con salida 1. El [TRX](../../../../TestResults/Incremento-1/20261217-133317-Red/red.trx) registra cinco fallos de aserción en cinco casos, cero aprobados y cero omitidos. Las 84 pruebas originales no se repitieron en esta fase. No se cerró el incremento ni se verificó ningún AC. TASK-04 queda In Progress y TASK-01 y TASK-02 siguen Pending hasta la autorización de Green.

## 13. Incremento 1 — TDD Green del 2026-12-17

En feature/capybara, HEAD 98922b3, el árbol de trabajo ya contenía src/Pets/Capybara.cs, la ampliación de PetType y el caso de CreatePet. Se revisaron y conservaron sin cambios adicionales. La modificación previa de spec.md permanece intacta. El SHA-256 de CapybaraTests.cs se mantuvo en 589E0B1D28ACE79979757DD1345AE1A078415062166519DBFE01C1F601BD9DC7 durante la ejecución.

La revisión confirmó Capybara = 15 después de Tiger sin renumerar valores, los ocho nombres, nombre explícito delegado a BasePet, Brown predeterminado, copia de la paleta aprobada, Hello!, 🐾, Slow y tamaño Small heredado. La fábrica conserva el color elegido o usa CreateRandom para null. AddRandomPetAsync conserva Cat, Dog, Fox, Bear y Axolotl. Se revisaron el diff y la clase nueva por separado. git diff --check terminó sin errores.

Se reutilizó la restauración de TASK-00 sin cambios en dependencias. Comandos con permisos puntuales para MSBuild y VSTest, todos con salida 0 en la primera iteración.

```powershell
& 'C:\Program Files\Microsoft Visual Studio\18\Community\MSBuild\Current\Bin\MSBuild.exe' test\VSPets.Test\VSPets.Test.csproj /v:m /warnaserror /p:Configuration=Release /p:DeployExtension=False
dotnet test test\VSPets.Test\VSPets.Test.csproj --configuration Release --no-build --no-restore --results-directory TestResults/Incremento-1/20261217-141009-Green --filter "FullyQualifiedName~VSPets.Test.CapybaraTests" --logger "trx;LogFileName=green.trx"
& 'C:\Program Files\Microsoft Visual Studio\18\Community\MSBuild\Current\Bin\MSBuild.exe' VSPets.slnx /v:m /m /warnaserror /p:Configuration=Release /p:DeployExtension=False
dotnet test test\VSPets.Test\VSPets.Test.csproj --configuration Release --no-build --no-restore --results-directory TestResults/Incremento-1/20261217-141009-Green --verbosity normal --logger "trx;LogFileName=test-results.trx" --blame-hang --blame-hang-timeout 2m --blame-hang-dump-type none --collect "Code Coverage;Format=Cobertura"
```

- [Green](../../../../TestResults/Incremento-1/20261217-141009-Green/green.trx) pasó los cinco casos de Red. AC-01 tiene evidencia del catálogo, AC-02 de Brown, LightBrown y Gray, y AC-03 de pertenencia a la paleta con null. Esta vez se ejecutaron las aserciones de color.
- [Build Release](../../../../TestResults/Incremento-1/20261217-141009-Green/build.log) de los tres proyectos correcto. [Suite completa](../../../../TestResults/Incremento-1/20261217-141009-Green/test-results.trx) con 89 aprobadas, 0 fallidas y 0 omitidas. Los nombres coinciden con los 84 casos de B-00 y los cinco de Red. Sin errores ni correcciones en esta iteración.
- [Cobertura](../../../../TestResults/Incremento-1/20261217-141009-Green/de64979e-9e9c-493a-ab7b-dd10d8a3fc3c/earroyo_PCVLW11096_2026-12-17.14_11_08.cobertura.xml) de líneas 23,62 % (1100/4657) y ramas 16,58 % (212/1279), por encima de 20 % y 13 %.

El catálogo y la fábrica tienen evidencia parcial. El selector y la vista previa no se validaron en Visual Studio. El renderizador aún usa el dibujo genérico. No se verificó ningún AC completo ni se cerró el incremento. Se espera autorización para Refactor o para las pruebas restantes de TASK-04.

## 14. Incremento 1 — revisión y verificación del 2026-12-17

El usuario autorizó la revisión y las pruebas pendientes de TASK-04 y de fábrica. Se cierra el incremento 1 según la sección 4. TASK-01 y TASK-02 conservan evidencias posteriores pendientes. El incremento 2 queda sin iniciar.

### Revisión

No se modificó producción. Capybara sigue el patrón BasePet de las otras especies, delega el comportamiento común y mantiene una sola paleta privada. La copia devuelta impide modificarla desde el selector. Los dos accesos al Random compartido están protegidos por el mismo bloqueo y la construcción se realiza fuera de la sección crítica. Extraer un método adicional no aportaría una mejora concreta. El valor 15 se agregó después de Tiger sin desplazar los anteriores. La fábrica distingue color explícito y null. R-01 confirmó que las cinco candidatas iniciales y la persecución compartida permanecen intactas. La revisión del enum no sustituye las pruebas de compatibilidad JSON.

### Alcance y evidencias

- [CapybaraTests.cs](../../../../test/VSPets.Test/CapybaraTests.cs) conserva el código de Red (SHA-256 del bloque original reconstruido idéntico al de Green). Se agregaron diez métodos con trece casos. [PetCreationTests.cs](../../../../test/VSPets.Test/PetCreationTests.cs) suma un DataRow de Capybara.
- A-01 cubre el tipo concreto con color explícito y null, pertenencia del nombre a la lista, nombre explícito, renombrado e identidades independientes, valores predeterminados, saludo, emoji, paleta exacta y copia defensiva y los cuatro tamaños. Aporta evidencia para AC-02, AC-03, AC-05, AC-06 y AC-13.
- A-02 cubre AC-07 a AC-10 a nivel de modelo. Se simulan desplazamientos con factor global normal en el host de pruebas y margen de variación individual, frames en nueve estados, arrastre, reacciones a ambos resultados de compilación y opciones desactivadas durante 16 segundos simulados. Las banderas se restauran en finally. No se exige una distribución aleatoria ni se usa tiempo real.
- Se reutilizó la restauración existente sin cambios de dependencias. Las tres ejecuciones con permiso puntual terminaron con código 0 al primer intento. [Build Release](../../../../TestResults/Incremento-1/20261217-143429-Verification/build.log) de los tres proyectos sin errores, [selección](../../../../TestResults/Incremento-1/20261217-143429-Verification/focused.trx) de 34 casos aprobados (18 de Capybara y 16 de fábrica) y [suite](../../../../TestResults/Incremento-1/20261217-143429-Verification/test-results.trx) de 103 aprobados, cero fallidos u omitidos. La comparación por nombre conserva todos los casos previos.
- [Cobertura global](../../../../TestResults/Incremento-1/20261217-143429-Verification/35d40247-8d43-433a-9034-3c1296281bc8/earroyo_PCVLW11096_2026-12-17.14_35_50.cobertura.xml) de 1202/4745 líneas y 226/1285 ramas. Supera ambos mínimos de CI. Los porcentajes corresponden al conjunto medido por el recolector.

| Ejecución | Aprobadas | Líneas | Ramas |
|---|---:|---:|---:|
| B-00 | 84 | 23,16 % | 16,19 % |
| Green | 89 | 23,62 % | 16,58 % |
| Verification | 103 | 25,33 % | 17,59 % |

```powershell
& 'C:\Program Files\Microsoft Visual Studio\18\Community\MSBuild\Current\Bin\MSBuild.exe' VSPets.slnx /v:m /m /warnaserror /p:Configuration=Release /p:DeployExtension=False
dotnet test test\VSPets.Test\VSPets.Test.csproj --configuration Release --no-build --no-restore --results-directory TestResults/Incremento-1/20261217-143429-Verification --filter "FullyQualifiedName~CapybaraTests|FullyQualifiedName~PetManager_CreatePet_AllTypesSucceed" --logger "trx;LogFileName=focused.trx"
dotnet test test\VSPets.Test\VSPets.Test.csproj --configuration Release --no-build --no-restore --results-directory TestResults/Incremento-1/20261217-143429-Verification --verbosity normal --logger "trx;LogFileName=test-results.trx" --blame-hang --blame-hang-timeout 2m --blame-hang-dump-type none --collect "Code Coverage;Format=Cobertura"
git diff --check
```

Se revisaron las diferencias y los archivos sin seguimiento. No se cambió spec.md. Sin nuevos AC marcados como verificados. La presentación todavía usa el dibujo genérico. Quedan pendientes las verificaciones visuales, los recorridos en Visual Studio y la persistencia. No se hicieron commits.

## 15. Incremento 2 — renderizado y verificación del 2026-12-17

El usuario aprobó el incremento 1 y autorizó TASK-03 y TASK-06. Rama feature/capybara, HEAD a1210a6. El único cambio productivo es el caso explícito en CreateSprite y [DrawCapybara](../../../../src/Animation/ProceduralSpriteRenderer.cs). Se reutilizaron la escala de 32 unidades, paletas, contornos, pinceles y GetLegPositions. El perfil mira a la izquierda como indica FacesLeftByDefault. La postura baja y las patas recogidas diferencian Sleeping. Happy eleva el cuerpo y cambia la expresión. La amplitud de la zancada depende de las tablas existentes. Se preservan los tiempos, la caché y los demás dibujos.

[CapybaraRenderingTests.cs](../../../../test/VSPets.Test/CapybaraRenderingTests.cs) ejecuta WPF en STA con espera acotada y propagación de excepciones. A-04 recorre 3 colores × 4 tamaños × 28 frames repartidos entre 9 estados. Comprueba imágenes congeladas, dimensiones, píxeles visibles y diferencias entre zancadas opuestas en los cinco estados de locomoción. El [control previo](../../../../TestResults/Incremento-2/20261217-153500/generic.trx) falló en los tres colores al comparar Walking 1 y 3 en Tiny con el dibujo genérico (salida 1). Con el dibujo propio pasaron los [tres casos focalizados](../../../../TestResults/Incremento-2/20261217-153500/focused.trx) sin modificar las pruebas.

[Build Release](../../../../TestResults/Incremento-2/20261217-153500/build.log) satisfactorio, incluida la compilación enlazada de benchmarks. [Suite completa](../../../../TestResults/Incremento-2/20261217-153500/test-results.trx) de 106 aprobadas, 0 fallidas, 0 omitidas. La comparación de TRX conserva los 103 casos anteriores. [Cobertura global](../../../../TestResults/Incremento-2/20261217-153500/d1d654c3-28dd-449e-99a5-11bc40e3ae3a/earroyo_PCVLW11096_2026-12-17.15_37_51.cobertura.xml) de 28,06 % de líneas (1357/4836) y 21,82 % de ramas (290/1329), frente a 25,33 % y 17,59 %. Sin dependencias nuevas. Se reutilizó la restauración anterior. Comandos con permisos puntuales y salida 0 salvo el control previo.

```powershell
& 'C:\Program Files\Microsoft Visual Studio\18\Community\MSBuild\Current\Bin\MSBuild.exe' test\VSPets.Test\VSPets.Test.csproj /v:m /warnaserror /p:Configuration=Release /p:DeployExtension=False
dotnet test test\VSPets.Test\VSPets.Test.csproj --configuration Release --no-build --no-restore --results-directory TestResults/Incremento-2/20261217-153500 --filter "FullyQualifiedName~CapybaraRenderingTests" --logger "trx;LogFileName=generic.trx"
& 'C:\Program Files\Microsoft Visual Studio\18\Community\MSBuild\Current\Bin\MSBuild.exe' test\VSPets.Test\VSPets.Test.csproj /v:m /warnaserror /p:Configuration=Release /p:DeployExtension=False
dotnet test test\VSPets.Test\VSPets.Test.csproj --configuration Release --no-build --no-restore --results-directory TestResults/Incremento-2/20261217-153500 --filter "FullyQualifiedName~CapybaraRenderingTests" --logger "trx;LogFileName=focused.trx"
& 'C:\Program Files\Microsoft Visual Studio\18\Community\MSBuild\Current\Bin\MSBuild.exe' VSPets.slnx /v:m /m /warnaserror /p:Configuration=Release /p:DeployExtension=False
dotnet test test\VSPets.Test\VSPets.Test.csproj --configuration Release --no-build --no-restore --results-directory TestResults/Incremento-2/20261217-153500 --verbosity normal --logger "trx;LogFileName=test-results.trx" --blame-hang --blame-hang-timeout 2m --blame-hang-dump-type none --collect "Code Coverage;Format=Cobertura"
powershell.exe -NoProfile -STA -File TestResults/Incremento-2/20261217-153500/mosaic.ps1
git diff --check
```

El [mosaico de diagnóstico](../../../../TestResults/Incremento-2/20261217-153500/capybara.png) se generó con [PowerShell STA](../../../../TestResults/Incremento-2/20261217-153500/mosaic.ps1) usando el mismo código de RenderFrame enlazado por benchmarks. La ejecución inicial del script quedó restringida en el sandbox y al cargar directamente VSPets.dll faltaba Microsoft.VisualStudio.Shell.15.0. Se usó el ensamblado enlazado sin ejecutar benchmarks ni añadir recursos al producto. Las filas superiores muestran los frames de 48 px ampliados a 64 px y la última fila muestra Idle a tamaño nativo. En el mosaico se distinguen el perfil, el hocico, los pasos y las posturas sin recortes evidentes. En Tiny disminuye el detalle facial.

A-04 aporta evidencia parcial para AC-04, AC-06 y AC-08. M-02 queda pendiente en Visual Studio para vista previa, ambas orientaciones, legibilidad, temas, escalado y recortes en movimiento. No se verificaron AC completos. Se revisó el diff y git diff --check pasó. El incremento 2 cumple su salida automatizada. Se espera autorización para el incremento 3. TASK-05 sigue Pending.

## 16. Incremento 3 — TASK-05, 2026-12-17

**Evidencia manual preliminar del incremento 2.** El usuario informó que ejecutó F5 en Visual Studio y observó que Capybara funciona correctamente. Aprobó el cierre del incremento 2. No se documentaron todos los recorridos, temas, tamaños o estados. TASK-03 sigue Ready for Verification y TASK-08 permanece Pending.

En feature/capybara, HEAD a1210a6, se añadió [CapybaraPersistenceTests.cs](../../../../test/VSPets.Test/CapybaraPersistenceTests.cs). A-03 usa PetData, JsonConvert y PetManager.CreatePet en memoria. Los auxiliares de prueba proyectan los cuatro campos y reaplican nombre y tamaño como en el camino de datos válidos de AddPetAsync. No se accedió a pets.json.

| Evidencia parcial | Casos | Resultado |
|---|---:|---|
| AC-12 | 18 | JSON literal basado en PetEnums de 98922b3. Se preservan las 15 especies previas, los 17 colores y los cuatro tamaños con sus valores numéricos originales. |
| AC-11 | 3 | Cada color recorre los cuatro tamaños. Se compara una colección mixta con JSON esperado independiente, solo Name, PetType, Color y Size. Se comprueba tipo 15, nombre renombrado con acento, reconstrucción por fábrica e identidad nueva. |
| AC-14 | 1 | Se excluye una instancia por ID de la lista de prueba y se recupera únicamente la restante. La eliminación real del administrador queda pendiente. |

**Ajuste de pruebas.** La primera compilación falló por corchetes faltantes en los nuevos DataRow. Tras corregirlos, el [primer TRX](../../../../TestResults/Incremento-3/20261217-154659/focused.trx) registró 22 fallos de carga de Newtonsoft.Json antes de las aserciones. El archivo de assets ofrecía la versión 13.0.3 para compilar y excluía la DLL en ejecución. Se declaró explícitamente esa misma versión solo en [VSPets.Test.csproj](../../../../test/VSPets.Test/VSPets.Test.csproj). El proyecto productivo no cambió.

Comandos finales con permisos puntuales, todos con salida 0.

```powershell
& 'C:\Program Files\Microsoft Visual Studio\18\Community\MSBuild\Current\Bin\MSBuild.exe' VSPets.slnx /v:m /t:Restore /p:Configuration=Release
& 'C:\Program Files\Microsoft Visual Studio\18\Community\MSBuild\Current\Bin\MSBuild.exe' VSPets.slnx /v:m /m /warnaserror /p:Configuration=Release /p:DeployExtension=False
dotnet test test\VSPets.Test\VSPets.Test.csproj --configuration Release --no-build --no-restore --results-directory TestResults/Incremento-3/20261217-154659 --filter "FullyQualifiedName~CapybaraPersistenceTests" --logger "trx;LogFileName=focused-final.trx"
dotnet test test\VSPets.Test\VSPets.Test.csproj --configuration Release --no-build --no-restore --results-directory TestResults/Incremento-3/20261217-154659 --verbosity normal --logger "trx;LogFileName=test-results.trx" --blame-hang --blame-hang-timeout 2m --blame-hang-dump-type none --collect "Code Coverage;Format=Cobertura"
git diff --check
```

[Restauración](../../../../TestResults/Incremento-3/20261217-154659/restore.log) y [build Release](../../../../TestResults/Incremento-3/20261217-154659/build-final.log) correctos. [Focalizadas](../../../../TestResults/Incremento-3/20261217-154659/focused-final.trx) 22/22. [Suite completa](../../../../TestResults/Incremento-3/20261217-154659/test-results.trx) 128 aprobadas, 0 fallidas, 0 omitidas. Comparar los TRX por nombre confirmó los 106 casos anteriores más 22 nuevos. [Cobertura global](../../../../TestResults/Incremento-3/20261217-154659/715dcd93-8d32-4173-9f58-c7321e823cca/earroyo_PCVLW11096_2026-12-17.15_49_04.cobertura.xml) de líneas 1419/4898 (28,97 %) y ramas 308/1333 (23,11 %), frente a 28,06 % y 21,82 % del incremento 2. Se superan ambos mínimos de CI.

Se revisaron las diferencias y se conservaron los cambios anteriores. Los hashes del renderizador, su prueba y spec.md permanecen intactos. A-03 completa TASK-05 y la evidencia pendiente de TASK-01. Los auxiliares podrían divergir del flujo real si el paquete cambia. M-04/M-05 deberán comprobar eliminación, RememberPets, escritura, cierre y restauración en un perfil aislado. La posible pérdida al cerrar con mascotas ocultas sigue sin reproducirse y fuera del alcance de corrección. No se certifican AC completos por estas pruebas. El incremento 3 cumple su verificación de salida. No se inició el incremento 4 ni se hicieron commits.

## 17. TASK-07 — verificación final del 2026-12-17

Rama feature/capybara, HEAD a1210a6. El usuario aprobó el incremento 3 y Newtonsoft.Json 13.0.3 exclusivamente en MSTest. Se ejecutaron los siguientes comandos desde la raíz, con permisos puntuales para MSBuild y VSTest. Todos finalizaron con salida 0.

```powershell
& 'C:\Program Files\Microsoft Visual Studio\18\Community\MSBuild\Current\Bin\MSBuild.exe' VSPets.slnx /v:m /t:Restore /p:Configuration=Release
& 'C:\Program Files\Microsoft Visual Studio\18\Community\MSBuild\Current\Bin\MSBuild.exe' VSPets.slnx /v:m /m /warnaserror /p:Configuration=Release /p:DeployExtension=False
dotnet test test\VSPets.Test\VSPets.Test.csproj --configuration Release --no-build --no-restore --verbosity normal --results-directory TestResults/Incremento-4/20261217-155435 --logger "trx;LogFileName=test-results.trx" --blame-hang --blame-hang-timeout 2m --blame-hang-dump-type none --collect "Code Coverage;Format=Cobertura"
git diff HEAD --check
```

[Restore](../../../../TestResults/Incremento-4/20261217-155435/restore.log) al día. [Compilación Release](../../../../TestResults/Incremento-4/20261217-155435/build.log) de los tres proyectos con MSBuild 18.13.2, sin despliegue. [TRX](../../../../TestResults/Incremento-4/20261217-155435/test-results.trx) con 128 ejecutadas, cero fallidas u omitidas. La comparación por nombre conserva los 84 casos iniciales y suma 44. [Cobertura global](../../../../TestResults/Incremento-4/20261217-155435/7632ebb2-705e-4e49-8118-03db1539fb29/earroyo_PCVLW11096_2026-12-17.15_55_10.cobertura.xml) evaluada contra los mínimos del workflow.

| Medición | B-00 | Incremento 3 | TASK-07 | Mínimo CI |
|---|---:|---:|---:|---:|
| Aprobadas | 84 | 128 | 128 | — |
| Líneas | 23,16 % | 28,97 % | 28,97 % (1419/4898) | 20 % |
| Ramas | 16,19 % | 23,11 % | 23,03 % (307/1333) | 13 % |

Entre las dos últimas ejecuciones cambió la cobertura de una rama de la aserción de color aleatorio en CapybaraTests.cs, línea 41. La comparación de XML localizó ahí la diferencia. La medición global incluye pruebas. No hubo cambios de código ni de pruebas en esta etapa.

### R-01 — revisión de alcance

- Frente a HEAD, se revisaron plan.md, el caso y método específicos de ProceduralSpriteRenderer y la única línea adicional del proyecto de pruebas. Se revisaron aparte CapybaraRenderingTests.cs y CapybaraPersistenceTests.cs, aún sin seguimiento y compilados localmente por el SDK. Deberán incluirse en una futura entrega para reproducir la suite.
- El modelo, enum, fábrica y pruebas del incremento 1 ya están en HEAD. Frente a B-00 se conserva la numeración 0 a 14 y se añade 15. Se mantienen net48, manifiesto, otras especies, BasePet, opciones, estados, persecución y campos JSON. La única referencia de paquete añadida es la aprobada para MSTest. No se detectaron cambios productivos fuera de alcance.
- SC-01 a SC-05 tienen evidencia de modelo, fábrica y dibujo. SC-06 y SC-07 tienen evidencia de serialización en memoria y compatibilidad histórica. Para SC-08, AddRandomPetAsync conserva Cat, Dog, Fox, Bear y Axolotl. La restauración usa la fábrica independiente. SC-09 tiene su parte automatizada cubierta y SC-10 se respetó en el diff. Quedan pendientes la integración en el IDE y el ciclo real de persistencia. Sin publicación ni commits.

## 18. TASK-08 — guía de validación manual

Esta guía se preparó durante TASK-07. El F5 preliminar de la sección 16 no bastaba para cerrar los recorridos. Los resultados aportados después se registran por criterio en la sección 19.

### Preparación

Usar una cuenta Windows de prueba aislada, con una copia del árbol actual que incluya los archivos sin seguimiento. La instancia experimental comparte %APPDATA% con las demás instancias de la misma cuenta. No utilizar el pets.json personal. Si falta un entorno aislado, dejar las comprobaciones afectadas pendientes. Abrir VSPets.slnx, seleccionar VSPets como proyecto de inicio en Debug y pulsar F5. Trabajar en la instancia experimental. En Tools → Options → VS Pets → General activar Remember Pets y desactivar Auto-spawn Pet on Startup para distinguir restauración y alta automática. Registrar los valores originales. Al reiniciar, cerrar normalmente la instancia experimental con mascotas visibles y volver a pulsar F5. Esperar la carga escalonada (4 a 10 segundos entre altas).

### M-01 — selector

- AC-01. Abrir Window → Add Pet... y luego clic derecho en una mascota → Add Pet... Confirmar etiqueta Capybara, icono y selección en ambos accesos.
- AC-16. Anotar cantidad, cambiar especie y color y pulsar Cancel. Deben quedar las mismas mascotas.
- AC-04. Comprobar que Preview muestra la capibara caminando hacia la derecha y avanza sin desplazarse fuera del panel.
- AC-02. Confirmar con Add pet una vez por Brown, LightBrown y Gray. Verificar cada alta y su color.
- AC-03. Agregar con Random. El color debe pertenecer a esa paleta y puede diferir de Preview.
- AC-05. Pasar el cursor sobre las nuevas mascotas antes de renombrar. Esperar Coco, Mocha, Pebble, Willow, Rio, Hazel, Maple o Puddle. Se admiten repeticiones.

### M-02 — apariencia y estados

- AC-06. Revisar Tiny/Small/Medium/Large (20/26/36/48 px) usando las muestras indicadas abajo. Comprobar en ambos sentidos el cuerpo alargado, hocico romo, orejas redondeadas, patas cortas y ausencia de cola prominente. Registrar recortes o problemas de contraste en temas claro, oscuro y alto contraste. Distinguir recortes de la salida intencional por el borde.
- AC-08. Registrar individualmente Idle, Walking, Running, Sleeping, Happy, Exiting, Entering, Dragging y Chasing con ayuda de M-03. Verificar animación y transiciones sin errores. Anotar los estados no observados o forzados en el depurador.

### M-03 — interacción y opciones

- AC-07. Comparar caminata y carrera con Pet Speed en Normal y Active. Esperar respuesta al ajuste global y movimiento natural lento con variación individual. La persecución usa la regla común.
- AC-09. Arrastrar y soltar, hacer doble clic para lanzar la pelota y observar persecución y captura. Agregar otra mascota para un encuentro. Compilar un proyecto descartable en la instancia experimental con éxito y con un error controlado y registrar ambas reacciones.
- AC-10. Desactivar Enable Idle Animations y Enable Random Behaviors. Comprobar reposo sin balanceo ni gestos aleatorios y comparar con otra especie. Reactivar y comprobar que vuelve el comportamiento común.

### M-04 y M-05 — colección y reinicios

- AC-17. Mantener dos capybaras y un gato. Usar Rename... para distinguirlas como Río y Maple. Ejecutar Hide Pets y Show Pets en la misma sesión. Comparar nombre, especie, color y tamaño.
- AC-11. Con Remember Pets activo, cerrar normalmente y reabrir. Confirmar los cuatro atributos de la colección mixta. Repetir con los tamaños de las muestras.
- AC-13 y AC-14. Usar Remove Pet solo en Río. Confirmar que Maple y el gato siguen activos. Reiniciar y confirmar que Río no reaparece. Ejecutar Remove All Pets y reiniciar con generación automática desactivada. Verificar colección vacía. Registrar cada AC por separado.
- AC-12. Cargar la muestra histórica y confirmar Luna (Cat, Orange, Small) y Rayas (Tiger, Orange, Medium). Con Remember Pets desactivado no se exige restauración.

**Muestras para AC-06, AC-11 y AC-12.** Usarlas después de comprobar la colección creada manualmente. Solo con la instancia experimental cerrada, Remember Pets activado y en el perfil descartable, copiar una muestra por vez como %APPDATA%\VSPets\pets.json de prueba. Reiniciar y comprobar antes de pasar a la siguiente. [Histórica](../../../../TestResults/Incremento-4/20261217-155435/manual/historico.json), [Brown](../../../../TestResults/Incremento-4/20261217-155435/manual/Brown.json), [LightBrown](../../../../TestResults/Incremento-4/20261217-155435/manual/LightBrown.json) y [Gray](../../../../TestResults/Incremento-4/20261217-155435/manual/Gray.json). Cada muestra de Capybara contiene cuatro tamaños. Son datos sintéticos locales en TestResults, sin instalación en el perfil del usuario.

### M-06 — inicio automático

- AC-15. Activar Auto-spawn Pet on Startup y Remember Pets. Eliminar todas las mascotas de prueba y reiniciar. Esperar una de las cinco candidatas revisadas en R-01. Agregar y renombrar una Capybara, cerrar con ella visible y reiniciar. Debe restaurarse con su nombre. Una muestra aleatoria sola no demuestra exclusión. Restaurar opciones originales al terminar.

Durante TASK-07 no se ejecutaron estos pasos ni se modificaron perfiles o datos personales.

## 19. TASK-08 — aceptación funcional registrada el 2026-12-17

El usuario informó los siguientes resultados de su validación manual en Visual Studio. Cada fila corresponde a un criterio **verificado**. Los identificadores M vinculan el resultado con la guía de la sección 18.

| Criterio | Recorrido | Resultado informado |
|---|---|---|
| AC-01 | M-01 | Capybara aparece en ambas entradas del selector. |
| AC-02 | M-01 | Se puede crear con los tres colores aprobados. |
| AC-03 | M-01 | Random genera un color válido. |
| AC-04 | M-01 | La vista previa tiene apariencia propia y está animada. |
| AC-05 | M-01 | Los nombres automáticos son válidos. |
| AC-06 | M-02 | Los cuatro tamaños se renderizan correctamente, sin recortes. |
| AC-07 | M-03 | La velocidad natural lenta y los ajustes globales funcionan. |
| AC-08 | M-02 | Los nueve estados presentan un comportamiento correcto. |
| AC-09 | M-03 | Funcionan el arrastre, la pelota, los encuentros y las reacciones a compilaciones. |
| AC-10 | M-03 | Se respetan las opciones generales de animación y comportamiento. |
| AC-11 | M-05 | Se restauran nombre, especie, color y tamaño. |
| AC-12 | M-05 | Los datos históricos se interpretan correctamente. |
| AC-13 | M-04 | Se pueden eliminar mascotas individualmente y en conjunto. |
| AC-14 | M-04, M-05 | Las mascotas eliminadas no reaparecen tras reiniciar. |
| AC-15 | M-06 | Capybara queda excluida de la generación aleatoria inicial y puede restaurarse. |
| AC-16 | M-01 | Cancelar el selector no agrega mascotas. |
| AC-17 | M-04 | Ocultar y mostrar conserva los atributos. |

**Contraste con TASK-07.** La revisión R-01 de AddRandomPetAsync confirma la exclusión de AC-15 independientemente del resultado aleatorio observado. La validación en el IDE complementa las pruebas de fábrica, renderizado y persistencia en memoria, y aporta la evidencia visual y de reinicio que faltaba.

**Alcance de la evidencia.** El informe no indicó versión ni arquitectura de Visual Studio, tema o escala de pantalla. No se acredita por separado cada combinación de color, tamaño, orientación y tema ni el uso de muestras concretas. Se registran los resultados por AC sin inferir pasos adicionales.

**Incidencias y cierre.** El campo de observaciones llegó vacío. No se informaron errores, bloqueos ni criterios sin ejecutar. AC-17 cubre ocultar y mostrar en la misma sesión. El posible problema al cerrar con mascotas ocultas sigue fuera del alcance y no se informó como hallazgo. Con 17/17 criterios verificados y 128/128 pruebas aprobadas en TASK-07, se cumplen las condiciones de cierre funcional. TASK-02, TASK-03 y TASK-08 pasan a Completed.
