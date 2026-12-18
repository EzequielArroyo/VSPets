# Tank — especificación funcional

**Estado:** especificación aprobada. Documentada el 2026-12-18 a partir de Discovery y Specification, con autorización explícita del usuario para escribir este archivo («Documenta la especificación»). El mismo día, el usuario aprobó todas las propuestas («Aprobar todo»): requerimientos, criterios de aceptación, decisiones y fuera de alcance. Queda abierta solo la decisión 9 (README), que no tenía propuesta. Este documento no acredita implementación ni verificación.

## Objetivo y contexto

Incorporar **Tank** como nueva especie de mascota de VSPets, seleccionable por quien usa la extensión en Visual Studio, con el mismo ciclo de vida que las especies existentes: alta desde el selector, animación sobre la barra de estado, interacción, ocultar/mostrar y guardado/restauración.

Comportamiento actual relevante (evidencia estática, sin ejecución):

- El catálogo de especies es [PetType](../../../src/Models/PetEnums.cs); Capybara tiene el valor explícito 15 y no existe ninguna especie Tank. "Tank" solo aparece como nombre posible de Turtle ([OtherPets.cs](../../../src/Pets/OtherPets.cs)).
- El [selector](../../../src/Controls/PetSelectionDialog.xaml.cs) enumera `PetType`, ordena por etiqueta y obtiene los colores desde `GetPossibleColors()` de la especie.
- La [fábrica](../../../src/Services/PetManager.cs) `CreatePet` y el [renderizador](../../../src/Animation/ProceduralSpriteRenderer.cs) usan casos explícitos; sin caso propio, la fábrica devuelve un gato y el renderizador un dibujo genérico.
- [PetData](../../../src/Services/PetPersistenceService.cs) persiste nombre, tipo, color y tamaño; el tipo se guarda como valor numérico.
- `AddRandomPetAsync` usa una lista fija de cinco especies.
- Estados existentes: Idle, Walking, Running, Sleeping, Happy, Exiting, Entering, Dragging, Chasing ([PetState](../../../src/Models/PetState.cs)).

Restricciones del repositorio ([AGENTS.md](../../../AGENTS.md)): no reordenar ni renumerar enums persistidos, mantener la lectura de datos anteriores, conservar la generación aleatoria de especie como decisión independiente del selector y preservar net48 y dependencias.

## Alcance y fuera de alcance

**Alcance:** especie Tank en el catálogo, creación con color explícito o aleatorio, aparición en el selector con ícono y vista previa, representación visual propia en todos los estados y tamaños existentes, comportamiento compartido de mascotas, persistencia y restauración, y compatibilidad con datos guardados anteriores.

**Fuera de alcance (aprobado, «Aprobar todo», 2026-12-18):**

- Disparos, proyectiles, sonidos o cualquier mecánica de combate.
- Nuevos estados de `PetState` u opciones de configuración propias de Tank.
- Inclusión de Tank en la generación aleatoria de especie (ver RF-009).
- Nuevos colores en `PetColor` (ver RF-004).
- Benchmarks propios, comparación automatizada de imágenes y nombres localizados.

## Requerimientos funcionales

| ID | Estado | Requerimiento |
|---|---|---|
| RF-001 | **Confirmado** — pedido del usuario («incorporación de Tank») | Existe una especie de mascota llamada Tank, distinta de las especies existentes. |
| RF-002 | **Confirmado** — restricción de AGENTS.md sobre enums persistidos | Incorporar Tank no cambia el valor de ninguna especie existente. Valor persistido 16, el siguiente después de Capybara, aprobado por el usuario («Aprobar todo», 2026-12-18). |
| RF-003 | **Confirmado** — aprobación del usuario («Aprobar todo», 2026-12-18) | El selector muestra Tank con la etiqueta «Tank», ícono propio y vista previa animada, en la posición que le corresponde por orden alfabético. |
| RF-004 | **Confirmado** — aprobación del usuario («Aprobar todo», 2026-12-18) | Colores explícitos de Tank, en este orden: Green, Gray, DarkGray, Brown, todos existentes en `PetColor`. Color predeterminado al construir sin color: Green. |
| RF-005 | **Confirmado** — aprobación del usuario («Aprobar todo», 2026-12-18) | Con «Random», el color de Tank pertenece a la paleta de RF-004. No se exige que coincida con la vista previa, igual que en las especies existentes. |
| RF-006 | **Confirmado** — aprobación del usuario («Aprobar todo», 2026-12-18) | Al crearse sin nombre, Tank recibe uno de esta lista: Sherman, Patton, Bolt, Rusty, Tread, Diesel, Brick, Moss. |
| RF-007 | **Confirmado** — aprobación del usuario («Aprobar todo», 2026-12-18) | Tank tiene velocidad natural Slow, emoji «🛡️» y saludo «Rolling in!». |
| RF-008 | **Confirmado** — aprobación del usuario («Aprobar todo», 2026-12-18) | Tank tiene representación visual propia (casco con orugas, torreta y cañón) en todos los estados y tamaños existentes; no usa el dibujo genérico ni el de otra especie. Las orugas se animan al moverse (Walking, Running, Chasing, Entering, Exiting); en Sleeping la escotilla se ve cerrada; en Happy el cañón se eleva. |
| RF-009 | **Confirmado** — aprobación del usuario («Aprobar todo», 2026-12-18) | Tank no se incluye en la aparición aleatoria de especie (`AddRandomPetAsync`); solo se agrega por selección explícita o restauración. |
| RF-010 | **Confirmado** — aprobación del usuario («Aprobar todo», 2026-12-18) | Tank participa en los comportamientos compartidos existentes: movimiento, arrastre, pelota, encuentros, reacción a compilaciones, ocultar/mostrar y eliminación. |
| RF-011 | **Confirmado** — aprobación del usuario («Aprobar todo», 2026-12-18) | Tank se guarda y restaura con nombre, tipo, color y tamaño bajo las condiciones actuales de `RememberPets`, sin atributos adicionales. |
| RF-012 | **Confirmado** — aprobación del usuario («Aprobar todo», 2026-12-18) | Tank reduce o elimina la respiración, el balanceo y la inclinación en reposo para verse como un objeto rígido. Las frases de comportamiento heredadas (bostezo, mover la cola) se reemplazan por equivalentes de vehículo o se suprimen. |

## Requerimientos no funcionales

| ID | Estado | Requerimiento |
|---|---|---|
| RNF-001 | **Confirmado** — AGENTS.md | Un JSON guardado antes de esta funcionalidad se restaura con las mismas especies, colores, tamaños y nombres. |
| RNF-002 | **Confirmado** — AGENTS.md | Se mantienen net48, las dependencias actuales y los destinos del manifiesto VSIX. |
| RNF-003 | **Confirmado** — aprobación del usuario («Aprobar todo», 2026-12-18) | Los frames de Tank son visibles (no vacíos) y congelados en todos los estados y tamaños, igual que los de las especies existentes. |
| RNF-004 | **Confirmado** — aprobación del usuario («Aprobar todo», 2026-12-18) | La compilación con `/warnaserror` y las pruebas existentes siguen pasando; se agregan pruebas de comportamiento de Tank. |

## Criterios de aceptación

| ID | Vínculos | Aprobación | Verificación | Criterio |
|---|---|---|---|---|
| CA-001 | RF-001, RF-002 | Aprobado — «Aprobar todo», 2026-12-18 | Cumple — V-01 (2026-12-18): TankTests.PetType_Tank_IsRegisteredWithoutRenumbering | **Given** el catálogo de especies, **When** se consulta el valor propuesto para Tank, **Then** corresponde a Tank y los valores 0–15 conservan sus especies actuales. |
| CA-002 | RF-001, RF-004 | Aprobado — «Aprobar todo», 2026-12-18 | Cumple — V-01 (2026-12-18): TankTests.CreatePet_Tank_PreservesSelectedColor (4 colores), PetCreationTests.PetManager_CreatePet_AllTypesSucceed(Tank) | **Given** Tank y un color de su paleta, **When** se crea la mascota con ese color, **Then** es de tipo Tank y conserva ese color. |
| CA-003 | RF-005 | Aprobado — «Aprobar todo», 2026-12-18 | Cumple — V-01 (2026-12-18): TankTests.CreatePet_Tank_NullColorUsesApprovedPalette (50 altas) | **Given** Tank con «Random», **When** se crea la mascota, **Then** su color pertenece a la paleta aprobada; no se exige coincidencia con la vista previa ni que salgan todos los colores en una cantidad fija de intentos. |
| CA-004 | RF-004 | Aprobado — «Aprobar todo», 2026-12-18 | Cumple — V-01 (2026-12-18): TankTests.Constructor_UsesSpeciesDefaults | **Given** Tank construido sin color, **When** se crea, **Then** su color es Green. |
| CA-005 | RF-003, RF-004 | Aprobado — «Aprobar todo», 2026-12-18 | Cumple — V-02 (2026-12-18): validación manual del usuario en Visual Studio | **Given** el selector abierto, **When** se elige Tank, **Then** se ven la etiqueta «Tank», su ícono, una vista previa y los colores «Random», Green, Gray, DarkGray y Brown, en ese orden y sin repetidos. |
| CA-006 | RF-006 | Aprobado — «Aprobar todo», 2026-12-18 | Cumple — V-01 (2026-12-18): TankTests.CreatePet_Tank_UsesApprovedNames | **Given** Tank creado sin nombre, **When** se le asigna nombre, **Then** el nombre pertenece a la lista aprobada. |
| CA-007 | RF-007 | Aprobado — «Aprobar todo», 2026-12-18 | Cumple — V-01 (2026-12-18): TankTests.Constructor_UsesSpeciesDefaults | **Given** una instancia de Tank, **When** se consultan sus propiedades, **Then** la velocidad natural es Slow, el emoji y el saludo son los aprobados. |
| CA-008 | RF-008, RNF-003 | Aprobado — «Aprobar todo», 2026-12-18 | Cumple — V-01 (2026-12-18): TankRenderingTests (4 colores × 9 estados × 4 tamaños × frames) | **Given** cada color, estado y tamaño existente, **When** se renderiza Tank, **Then** el frame es visible y congelado, y en movimiento hay frames distintos entre sí. |
| CA-009 | RF-008 | Aprobado — «Aprobar todo», 2026-12-18 | Cumple — V-02 (2026-12-18): validación manual del usuario en Visual Studio | **Given** Visual Studio con la extensión, **When** se agrega un Tank y pasa por sus estados, **Then** se reconoce como tanque en cada estado y tamaño. Requiere revisión visual en el IDE; las pruebas unitarias no lo acreditan. |
| CA-010 | RF-009 | Aprobado — «Aprobar todo», 2026-12-18 | Cumple — V-01 (2026-12-18): revisión estática: lista fija de AddRandomPetAsync sin cambios respecto de 704d86e | **Given** la aparición aleatoria de especie, **When** se agrega una mascota aleatoria, **Then** la especie pertenece a las cinco candidatas actuales y nunca es Tank. |
| CA-011 | RF-010 | Aprobado — «Aprobar todo», 2026-12-18 | Cumple — V-02 (2026-12-18): validación manual del usuario en Visual Studio | **Given** un Tank activo, **When** se arrastra, se lanza la pelota, termina una compilación o se ocultan y muestran las mascotas, **Then** responde como las demás especies, sin errores. |
| CA-012 | RF-011, RNF-001 | Aprobado — «Aprobar todo», 2026-12-18 | Cumple — V-01 (2026-12-18): TankPersistenceTests (JSON previo y round-trip de 4 colores × 4 tamaños); revisión estática de AddPetAsync → CreatePet | **Given** una colección con Tank y otras especies, **When** se guarda y restaura, **Then** se recuperan tipo, color, tamaño y nombre de cada una. **Given** un JSON anterior a Tank, **When** se restaura, **Then** las mascotas son las originales. |
| CA-013 | RF-012 | Aprobado — «Aprobar todo», 2026-12-18 | Cumple — V-02 (2026-12-18): validación manual del usuario en Visual Studio | **Given** Tank en reposo, **When** se muestra su animación y sus frases de comportamiento, **Then** no tiene respiración ni balanceo orgánico perceptibles ni frases propias de animales. |
| CA-014 | RNF-002, RNF-004 | Aprobado — «Aprobar todo», 2026-12-18 | Cumple — V-01 (2026-12-18): restauración, compilación con /warnaserror y dotnet test con código 0; 159/159; cobertura 34,5 % líneas / 30,2 % ramas; sin cambios en csproj ni manifiesto | **Given** el cambio completo, **When** se ejecutan la compilación y las pruebas de CI, **Then** terminan sin advertencias ni fallas y el framework y las dependencias no cambian. |

## Decisiones y límites

Decisiones aprobadas por el usuario el 2026-12-18 («Aprobar todo»):

1. **Significado de «Tank»:** tanque blindado (vehículo con orugas, torreta y cañón).
2. **Valor persistido:** 16 (RF-002).
3. **Paleta y color predeterminado:** Green, Gray, DarkGray y Brown; predeterminado Green; sin colores nuevos en `PetColor` (RF-004, RF-005).
4. **Identidad:** nombres, velocidad Slow, emoji «🛡️» y saludo «Rolling in!» (RF-006, RF-007). «🛡️» es una aproximación porque no existe un emoji de tanque.
5. **Representación por estado:** según RF-008.
6. **Aparición aleatoria:** Tank excluido (RF-009).
7. **Rigidez y frases:** según RF-012.
8. **Fuera de alcance:** combate, estados nuevos, colores nuevos y demás exclusiones listadas.

Pendiente:

9. **README:** decidir si la lista de especies del README incorpora Tank; hoy esa lista no incluye todas las especies existentes. No había propuesta, por lo que la aprobación general no la resuelve. No bloquea los criterios aprobados.

**Límites:** RF-008 no detalla la apariencia de Tank en Dragging e Idle, y RF-012 admite reducir o eliminar la animación orgánica. Esos detalles se resuelven en la implementación dentro de lo aprobado y se validan con CA-009 y CA-013. El contexto técnico surge de lectura estática del código y de la documentación: no se compiló, no se ejecutaron pruebas y no hubo revisión visual en Visual Studio. Todos los criterios están aprobados y ninguno está verificado.

## Verificación registrada

### V-01 — 2026-12-18

**Versión evaluada:** commit `704d86e` en la rama `feature/tanque`, más cambios locales sin confirmar: 5 archivos modificados y `Tank.cs`, `TankTests.cs`, `TankRenderingTests.cs` y `TankPersistenceTests.cs` nuevos. Huella SHA-256 del diff y de los archivos nuevos: `e62a6e914919ce13`.

**Entorno:** MSBuild 18.13.2 (Visual Studio 18 Community) y SDK .NET 11.0.101. CI usa 9.0.x; el destino es net48.

**Comandos:** los tres de [AGENTS.md](../../../AGENTS.md), con `/p:DeployExtension=False`, sin despliegue ni publicación.

**Resultados:**
- Restauración, compilación y pruebas: código de salida 0. Compilación sin errores ni advertencias, incluida la VSIX.
- 159 de 159 pruebas aprobadas.
- Cobertura: 34,5 % de líneas y 30,2 % de ramas; los umbrales de CI son 20 % y 13 %.
- Evidencia en `TestResults/test-results.trx` y en el archivo `.cobertura.xml` de `TestResults/`, que no se versionan.
- Contra la línea base del [plan](plans/001-initial-implementation.md) (131/131, 29,0 % / 23,3 %): las 131 pruebas previas siguen aprobadas y la cobertura no bajó. No hay regresiones.

**Métodos:** pruebas automatizadas para CA-001 a CA-004, CA-006 a CA-008, CA-012 y CA-014. Revisión estática para CA-010 y como complemento de CA-012. No hubo validación manual en Visual Studio.

**No verificados y por qué:**
- **CA-005:** el orden de la paleta está probado (`GetPossibleColors_ProtectsApprovedPalette`), pero la etiqueta, el ícono, la vista previa y la posición en el selector requieren el IDE.
- **CA-009:** requiere revisión visual en Visual Studio (T-008).
- **CA-011:** el arrastre y la reacción a compilaciones están probados en el modelo. La pelota, los encuentros, ocultar/mostrar y la eliminación requieren el IDE.
- **CA-013:** las pruebas confirman que en Idle y Sleeping no hay respiración, balanceo ni inclinación, y que las frases son 👀, 💨 y 📡. La revisión estática confirma que el dibujo en reposo no cambia entre frames. Falta la parte perceptible en el IDE. Además, el comportamiento aprobado `look_around` reutiliza la animación existente de `PetControl.AnimateLookAround`, que desplaza el sprite 3 px de lado a lado; hay que confirmar en T-008 si se percibe como «balanceo orgánico».

### V-02 — 2026-12-18

**Versión evaluada:** la misma que V-01 (`704d86e` más cambios locales, huella `e62a6e914919ce13`). Se volvió a calcular antes de registrar y no hubo cambios.

**Método:** validación manual en Visual Studio, realizada por el usuario. El usuario informó en la conversación: «CA-005, CA-009, CA-011, CA-013 Cumplen». No se registraron pasos, capturas ni versión de la instancia más allá de esa confirmación.

**Resultado:** CA-005, CA-009, CA-011 y CA-013 cumplen. Con V-01, los 14 criterios quedan en «Cumple». En CA-013, la confirmación del usuario cubre también la observación sobre `look_around` registrada en V-01.
