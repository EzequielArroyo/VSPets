# Plan 001 — implementación inicial de Tank

**Estado del plan:** completado el 2026-12-18 (aprobado el mismo día). Elaborado el 2026-12-18 con autorización del usuario para documentarlo («Elaborá y documentá un plan técnico»). El usuario lo aprobó el mismo día («Aprobar plan»), incluidas las cuatro decisiones técnicas de la sección 8. La aprobación no iniciaba la implementación. El usuario la ordenó el 2026-12-18 («Ejecutá el plan aprobado»).

**Completado.** T-000 a T-008 están completadas y los 14 criterios cumplen. El cierre está en la sección 12.

**Fuente funcional:** [especificación de Tank](../spec.md), aprobada el 2026-12-18 («Aprobar todo»). Cubre RF-001 a RF-012, RNF-001 a RNF-004 y CA-001 a CA-014, todos confirmados o aprobados y ninguno verificado.
**Instrucciones y contexto:** [AGENTS.md](../../../../AGENTS.md), [arquitectura](../../../architecture.md). El plan de [Capybara 001](../../capybara/plans/001-initial-implementation.md) se usa solo como precedente de estructura.

## 1. Entrada

- No hay decisiones funcionales pendientes que bloqueen el plan. La decisión 9 de la especificación (README) queda fuera del plan hasta que se resuelva y no afecta ningún criterio.
- Las conclusiones técnicas surgen de lectura estática. No se comprobó la disponibilidad local de MSBuild, del SDK .NET, de los componentes VSIX/net48 ni de una instancia experimental de Visual Studio: son prerrequisitos de ejecución.

## 2. Solución técnica

Usar los puntos de extensión existentes, sin capas, registros ni dependencias nuevas:

1. **Catálogo:** agregar `Tank = 16` al final de [PetType](../../../../src/Models/PetEnums.cs), sin tocar Cat=0 a Capybara=15 ni `PetColor`.
2. **Especie:** crear `src/Pets/Tank.cs` (`Tank : BasePet`), siguiendo el patrón de [Capybara.cs](../../../../src/Pets/Capybara.cs):
   - Constructor `(PetColor color = PetColor.Green, string name = null)`.
   - Paleta Green, Gray, DarkGray y Brown, compartida por `GetPossibleColors()` y `CreateRandom()`.
   - Los ocho nombres aprobados, `NaturalSpeed = Slow`, `Emoji = "🛡️"` y `HelloMessage = "Rolling in!"`.
   - Rigidez (RF-012): `IdleBobAmplitudePixels = 0` e `IdleTiltAmplitudeDegrees = 0`.
   - Comportamientos (RF-012): reemplazar `GetPossibleBehaviors()`, `GetBehaviorDuration()` y `GetBehaviorSpeech()` por un conjunto de vehículo, como ya hace Clippy en [OtherPets.cs](../../../../src/Pets/OtherPets.cs). **Propuesta técnica:** `look_around` → «👀», `engine_rumble` → «💨», `antenna_wiggle` → «📡». Ninguna frase de animal.
3. **Respiración (cambio compartido mínimo):** hoy la amplitud es la constante privada `_breathingAmplitude = 0.03` de [BasePet](../../../../src/Pets/BasePet.cs) y no hay forma de que una especie la cambie. **Propuesta técnica:** exponer `protected virtual double BreathingAmplitude => 0.03`, usarla en `UpdateBreathingAnimation` y hacer que Tank devuelva 0. Así el resto de las especies conserva el mismo valor. La alternativa de no tocar `BasePet` dejaría la respiración activa en Tank y no cumpliría RF-012 ni CA-013.
4. **Fábrica:** agregar `PetType.Tank => color.HasValue ? new Tank(color.Value) : Tank.CreateRandom()` en [PetManager.CreatePet](../../../../src/Services/PetManager.cs). No modificar `AddRandomPetAsync` (RF-009).
5. **Renderizado:** agregar `case PetType.Tank` y `DrawTank()` en [ProceduralSpriteRenderer](../../../../src/Animation/ProceduralSpriteRenderer.cs), con las coordenadas escaladas, helpers, pinceles y contornos existentes, dibujado mirando a la izquierda (`FacesLeftByDefault` heredado):
   - Casco con orugas, torreta y cañón.
   - Las ruedas o marcas de las orugas se desplazan según el frame en Walking, Running, Chasing, Entering y Exiting.
   - Sleeping: escotilla cerrada. Happy: cañón elevado.
   - Dragging: casco inclinado y orugas separadas del piso. Idle: estático. Ambos son detalles que la especificación dejó para la implementación.
   - Los cuatro colores ya tienen base en `GetPetBaseColor`, así que no hace falta una entrada propia en el `switch` por tipo.
6. **Selector, persistencia y caché:** no requieren cambios. El selector enumera `PetType` y la etiqueta «Tank» se ordena entre «T Rex» y «Tiger». `PetData` serializa el número y la clave de caché usa el nombre del tipo.

## 3. Tareas

| ID | Resultado esperado | Componentes | Requerimientos / criterios | Depende de | Finaliza cuando |
|---|---|---|---|---|---|
| T-000 | Línea base registrada antes de cambiar código | Solución completa | RNF-004 / CA-014 | — | Se registran el commit, el entorno, los tres comandos de AGENTS.md y sus resultados (compilación, cantidad de pruebas aprobadas/fallidas, cobertura) |
| T-001 | Pruebas de especie y fábrica escritas, fallando por ausencia de Tank | `test/VSPets.Test/TankTests.cs`, `PetCreationTests.cs` (agregar `DataRow(PetType.Tank)`) | RF-001–RF-007, RF-012 / CA-001–CA-004, CA-006, CA-007, CA-013 (parte automatizable) | T-000 | Las pruebas nuevas existen y fallan solo porque falta Tank |
| T-002 | Catálogo, especie y hook de respiración | `PetEnums.cs`, `Tank.cs`, `BasePet.cs` | RF-001, RF-002, RF-004–RF-007, RF-012, RNF-002 | T-001 | Las pruebas de T-001 relativas al modelo pasan; el resto de las pruebas existentes sigue pasando |
| T-003 | Fábrica integrada | `PetManager.CreatePet` | RF-001, RF-004, RF-005, RF-009 | T-002 | Las pruebas de T-001 pasan; `AddRandomPetAsync` queda sin cambios en el diff |
| T-004 | Pruebas de renderizado de Tank | `test/VSPets.Test/TankRenderingTests.cs` | RF-008, RNF-003 / CA-008 | T-003 | Las pruebas recorren colores × estados × frames × tamaños y fallan por el dibujo genérico |
| T-005 | Dibujo procedural de Tank | `ProceduralSpriteRenderer.cs` | RF-008, RNF-003 | T-004 | Las pruebas de T-004 pasan; el proyecto de benchmarks compila |
| T-006 | Pruebas de persistencia y compatibilidad | `test/VSPets.Test/TankPersistenceTests.cs` | RF-011, RNF-001 / CA-012 | T-003 | Pasan el round-trip de una colección mixta con Tank en los cuatro colores y tamaños, y la restauración de un JSON anterior a Tank |
| T-007 | Verificación automatizada completa | Solución | RNF-002, RNF-004 / CA-014 | T-005, T-006 | Restauración y compilación con `/warnaserror` sin errores ni advertencias, todas las pruebas pasan, cobertura ≥ 20 % de líneas y ≥ 13 % de ramas, y sin cambios de framework o paquetes en el diff |
| T-008 | Validación manual en Visual Studio | Instancia experimental | RF-003, RF-008–RF-010, RF-012 / CA-005, CA-009, CA-010, CA-011, CA-013 (parte visual) | T-007 | El usuario confirma la lista de comprobación de la sección 6 |

`PetCreationTests` cubre CA-002 y la identidad de tipo por especie. Comprobar en el código las colecciones afectadas por agregar el `DataRow`, sin ampliar otros casos por especie.

## 4. Orden y reglas de avance

1. **Incremento 1 (modelo):** T-000 → T-001 → T-002 → T-003.
2. **Incremento 2 (dibujo):** T-004 → T-005.
3. **Incremento 3 (persistencia):** T-006. Puede ejecutarse en paralelo al incremento 2 una vez terminado T-003.
4. **Cierre:** T-007 → T-008.

- Cada incremento termina con compilación y las pruebas existentes en verde antes de seguir.
- Si T-000 no puede completarse por falta de herramientas, el plan pasa a **bloqueado** y no se cambia código.
- Estados de tarea: pendiente, en curso, bloqueada, completada. Una tarea implementada cuya comprobación de finalización dependa de una verificación posterior queda **en curso** hasta que esa verificación se ejecute.
- Completar una tarea no verifica por sí solo ningún criterio. La verificación de los CA se registra en la especificación con evidencia.

| Tarea | Estado |
|---|---|
| T-000 | completada |
| T-001 | completada |
| T-002 | completada |
| T-003 | completada |
| T-004 | completada |
| T-005 | completada |
| T-006 | completada |
| T-007 | completada |
| T-008 | completada |

## 5. Riesgos y mitigaciones

| Riesgo | Mitigación |
|---|---|
| El cambio en `BasePet` altera la respiración de otras especies | Valor por defecto idéntico (0.03); prueba de que una especie existente conserva la escala de respiración no nula en Idle; revisar el diff de `BasePet` |
| Un caso olvidado en la fábrica o en el renderizador cae en silencio al gato o al dibujo genérico | Pruebas de tipo (T-001) y una prueba de renderizado que compare con el dibujo genérico o verifique el contenido propio (T-004) |
| Las orugas o el cañón quedan fuera del cuadro en tamaño 20 o en Dragging | Pruebas de visibilidad en todos los tamaños y revisión visual (T-008) |
| `🛡️` (con selector de variación) se ve mal en la etiqueta de nombre | Guardar el archivo como UTF-8 y revisar en T-008 |
| Renumerar `PetType` por error rompe datos guardados | Valor explícito 16 y prueba de JSON anterior (T-006) |
| Las pruebas unitarias no acreditan apariencia ni integración en el IDE | CA-009, CA-011 y las partes visuales de CA-005 y CA-013 solo se dan por verificados con T-008 |
| CA-010 depende de `AddRandomPetAsync`, que requiere el hilo de UI | Verificar por diff que la lista de candidatas no cambia y comprobarlo en T-008 agregando mascotas aleatorias |

## 6. Verificación

**Automatizada (T-007), con los comandos de AGENTS.md:**

```powershell
msbuild VSPets.slnx /v:m /t:Restore /p:Configuration=Release
msbuild VSPets.slnx /v:m /m /warnaserror /p:Configuration=Release /p:DeployExtension=False
dotnet test test\VSPets.Test\VSPets.Test.csproj --configuration Release --no-build --no-restore --verbosity normal --results-directory TestResults --logger "trx;LogFileName=test-results.trx" --blame-hang --blame-hang-timeout 2m --blame-hang-dump-type none --collect "Code Coverage;Format=Cobertura"
```

Comparar contra la línea base de T-000: misma cantidad de pruebas previas aprobadas más las nuevas y cobertura sobre los umbrales de CI. La CI no ejecuta benchmarks; basta con que su proyecto compile.

**Manual (T-008), en la instancia experimental de Visual Studio:**

- [ ] Selector: Tank aparece entre «T Rex» y «Tiger» con ícono y vista previa; colores «Random», Green, Gray, DarkGray, Brown (CA-005).
- [ ] Tank se reconoce como tanque en los cuatro tamaños y en cada estado, con orugas animadas al moverse, escotilla cerrada al dormir y cañón elevado al estar contento (CA-009).
- [ ] Arrastre, pelota, compilación correcta y fallida, ocultar/mostrar y eliminar funcionan sin errores (CA-011).
- [ ] En reposo no hay respiración, balanceo ni inclinación perceptibles; las frases son las de vehículo (CA-013).
- [ ] Varias altas aleatorias nunca producen Tank (CA-010).
- [ ] Con `RememberPets` activo, cerrar y reabrir Visual Studio restaura Tank con nombre, color y tamaño (CA-012, complemento).

## 7. Condiciones de finalización

El plan pasa a **completado** cuando T-000 a T-008 estén completadas, los CA-001 a CA-014 estén registrados como «cumple» en la especificación con su evidencia, y el usuario haya revisado el diff. No incluye commit ni publicación sin instrucción explícita.

## 8. Decisiones técnicas aprobadas (2026-12-18, «Aprobar plan»)

1. Agregar el hook `BreathingAmplitude` a `BasePet` (sección 2.3).
2. Conjunto de comportamientos y frases de Tank (sección 2.2).
3. Representación de Dragging e Idle (sección 2.5).
4. Orden con pruebas primero (TDD) por incremento, igual que en Capybara.

## 9. Ejecución del 2026-12-18

**Entorno:** rama `feature/tanque`, commit base `704d86e`, con cambios sin confirmar. MSBuild 18.13.2 de Visual Studio 18 Community, que no está en el PATH y se invocó con su ruta completa. SDK .NET 11.0.101; CI usa 9.0.x y el destino sigue siendo net48.

**T-000 — línea base**, antes de cambiar código, con los tres comandos de AGENTS.md:
- Restauración y compilación con `/warnaserror`: código 0, sin errores ni advertencias.
- `dotnet test`: 131 de 131 pruebas aprobadas.
- Cobertura: 29,0 % de líneas y 23,3 % de ramas.

**Incremento 1 (T-001 a T-003):**
- Red: `TankTests.cs` y `DataRow` de Tank en `PetCreationTests`. La compilación falló solo por CS0246 (`Tank` inexistente). También aparecieron tres avisos del analizador MSTest en la prueba nueva, que corregí sin debilitar lo que comprueba.
- Green: `PetType.Tank = 16`, `src/Pets/Tank.cs`, hook `BreathingAmplitude` en `BasePet` y caso en `CreatePet`. Resultado: 150 de 150 pruebas aprobadas.

**Incremento 2 (T-004, T-005):**
- Red: `TankRenderingTests.cs` falló en los cuatro casos de color con el mensaje «generic sprite».
- Green: `DrawTank()` y su `case` en el renderizador. Resultado: 154 de 154 aprobadas; el proyecto de benchmarks compila.

**Incremento 3 (T-006):** `TankPersistenceTests.cs` cubre un JSON con valores 0–15 (anterior a Tank) y el round-trip de Tank en los cuatro colores y tamaños, con formato `PetType: 16`.

**T-007 — verificación final:**
- Restauración, compilación con `/warnaserror` (incluye la VSIX) y `dotnet test` con cobertura: código 0 en todos.
- 159 de 159 pruebas aprobadas.
- Cobertura: 34,5 % de líneas y 30,1 % de ramas; los umbrales de CI son 20 % y 13 %.
- Diff revisado: sin cambios en `.csproj`, manifiesto VSIX ni paquetes, y `AddRandomPetAsync` sin cambios.
- Después reemplacé `(PetType)16` por `PetType.Tank` en el `DataRow` de `PetCreationTests`. Recompilé sin advertencias y pasaron las 159 pruebas, pero sin volver a recolectar cobertura.

**Decisiones técnicas tomadas dentro de lo aprobado:**
- `BreathingAmplitude` es `protected virtual` y por defecto devuelve la constante existente de 0.03.
- Dragging: rotación de −12° y elevación del casco. Idle: dibujo estático. Happy: salto de 1 unidad y cañón elevado.
- Las marcas de las orugas avanzan 0,9 unidades por frame en los estados de movimiento y la antena oscila.

**Pendiente:**
- T-008: revisión manual en la instancia experimental de Visual Studio, con la lista de la sección 6.
- Registrar en la especificación la verificación de los CA, que hoy siguen «no verificado». La evidencia automatizada de esta sección respalda CA-001 a CA-004, CA-006 a CA-008, CA-012 y CA-014, y en parte CA-005, CA-010, CA-011 y CA-013. CA-009 depende por completo de T-008.

## 10. Verificación V-01 — 2026-12-18

Se registró en la [especificación](../spec.md#verificación-registrada), sobre la misma versión que la sección 9 (huella `e62a6e914919ce13`).

- Restauración, compilación y pruebas con cobertura: código 0; 159/159 pruebas; 34,5 % de líneas y 30,2 % de ramas.
- La evidencia de la sección 9 sigue vigente para esta versión. La cobertura que faltaba tras el último ajuste del `DataRow` ya se volvió a medir.
- Cumplen CA-001 a CA-004, CA-006 a CA-008, CA-010, CA-012 y CA-014.
- Siguen sin verificar CA-005, CA-009, CA-011 y CA-013, que dependen de T-008.
- El plan sigue **en ejecución** hasta completar T-008.

## 11. Validación manual V-02 — 2026-12-18

El usuario validó en Visual Studio, sobre la versión `e62a6e914919ce13`, que CA-005, CA-009, CA-011 y CA-013 cumplen. Quedó registrado en la [especificación](../spec.md#v-02--2026-12-18). Los 14 criterios están en «Cumple».

Para cerrar el plan (sección 7) falta:
- **T-008:** confirmar los dos ítems de la lista de la sección 6 que no se informaron. Uno es que varias altas aleatorias nunca producen Tank; CA-010 ya cumple por revisión estática. El otro es que Tank se restaura al reiniciar con `RememberPets`; CA-012 ya cumple por pruebas automatizadas.
- **Revisión del diff** por parte del usuario.

## 12. Cierre — 2026-12-18

El usuario confirmó («Confirmo los tres»):
- Varias altas aleatorias no produjeron Tank (CA-010, complemento manual).
- Tank se restauró al reiniciar Visual Studio con `RememberPets` (CA-012, complemento manual).
- Revisó el diff.

La versión es la misma: huella `e62a6e914919ce13` recalculada. T-008 queda completada y se cumplen las condiciones de la sección 7: T-000 a T-008 completadas, CA-001 a CA-014 en «Cumple» y diff revisado. El plan queda **completado**. Sigue sin commit ni publicación.
