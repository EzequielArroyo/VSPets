# Capybara — plan técnico de implementación

**Estado del plan:** completado. Especificación: [spec.md](../spec.md). Plan anterior: [001 — implementación inicial de Capybara](001-initial-implementation.md).

## Revisión vigente: White como cuarto color

**Aprobación del plan:** aprobado. El usuario respondió «Aprobado» a la solicitud de aprobación de este plan técnico, incluidas TASK-09 a TASK-12, sus dependencias, verificaciones y condiciones de cierre. **Ejecución:** autorizada por el usuario mediante «Ejecutá el plan aprobado y realizá las verificaciones incrementales correspondientes». TASK-09 a TASK-12 completadas. Cierre funcional registrado con la confirmación manual del usuario. La [especificación vigente](../spec.md#revisión-vigente-white-como-cuarto-color) fue aprobada explícitamente por el usuario («Aprobado»), incluida SC-11: White participa en Random. No hay decisiones funcionales pendientes.

Esta revisión gobierna exclusivamente la ampliación White. Conserva TASK-00 a TASK-08 y su seguimiento como historial de la especie original; agrega TASK-09 a TASK-12. Los resultados históricos no verifican White. La limitación de iniciar Planning escrita en spec.md corresponde a la etapa anterior y queda superada por la solicitud actual; no implica autorización de implementación.

### Solución técnica y alcance

Añadir `PetColor.White` al final de `_colors` en [Capybara.cs](../../../../src/Pets/Capybara.cs), conservando Brown, LightBrown y Gray en ese orden. `GetPossibleColors()` seguirá devolviendo una copia y `CreateRandom()` seguirá eligiendo de la misma paleta bajo su sincronización actual. Conservar Brown como valor predeterminado, nombres, velocidad y comportamiento.

No se prevén cambios en otros componentes productivos:

- [PetSelectionDialog.UpdateColorOptions/UpdatePreview](../../../../src/Controls/PetSelectionDialog.xaml.cs) obtiene los colores del modelo y utiliza la fábrica; [PetManager.CreatePet](../../../../src/Services/PetManager.cs) ya distingue color explícito y null. `AddRandomPetAsync` mantiene sus candidatas actuales sin Capybara.
- [ProceduralSpriteRenderer](../../../../src/Animation/ProceduralSpriteRenderer.cs) ya admite White en `GetPetBaseColor`, `GetPetAccentColor` y `GetOutlineColor`; `DrawCapybara` consume esos colores y la caché incluye color. No se requieren recursos gráficos nuevos. Su adecuación visual queda pendiente de TASK-12.
- [PetEnums](../../../../src/Models/PetEnums.cs) ya define White=1 y Capybara=15. [PetPersistenceService/PetData](../../../../src/Services/PetPersistenceService.cs), [VSPetsPackage](../../../../src/VSPetsPackage.cs) y ocultar/mostrar en PetManager conservan el contrato existente, sin migración ni nueva opción.

Archivos previstos para modificación: `src/Pets/Capybara.cs`, `test/VSPets.Test/CapybaraTests.cs`, `test/VSPets.Test/CapybaraRenderingTests.cs` y `test/VSPets.Test/CapybaraPersistenceTests.cs`. Respetar net48, CRLF, convenciones y dependencias actuales. No tocar enums, proyectos, archivos generados, otras especies ni documentación general. Los registros de seguimiento se incorporarán a este plan cuando corresponda.

### Tareas, dependencias y comprobación de finalización

| ID / estado | Resultado y componentes | Trazabilidad | Dependencias y condición de finalización |
|---|---|---|---|
| **TASK-09 — completada** | Capturar una línea base acotada antes de cambiar código: HEAD, rama, diferencias locales, versiones/rutas de MSBuild y dotnet, disponibilidad de net48/VSIX y Visual Studio. Ejecutar restore, build y suite actual con los comandos de abajo; conservar resultados separados de los finales. No modificar fuentes. | SC-07, SC-09, SC-10; soporte de regresión, sin acreditar AC de White. | Plan y ejecución autorizados. Finaliza con fuentes identificadas y restore/build/tests satisfactorios. Distinguir fallos previos o de entorno; no corregirlos incidentalmente. Si impiden verificar, registrar bloqueo. La falta de Visual Studio manual no impide el trabajo automatizado, pero deja TASK-12 pendiente. |
| **TASK-10 — completada** | Ampliar `_colors` y ajustar las tres clases de pruebas conforme al detalle siguiente. Revisar el diff para confirmar el alcance de cuatro archivos y conservación de valores persistidos y candidatos de especie aleatoria. | SC-02, SC-03, SC-06, SC-07, SC-09, SC-11; AC-02, AC-03, AC-06, AC-08, AC-11, AC-12, AC-18. | Depende de TASK-09. Cambios preparados no equivalen a tarea completada: finaliza cuando pasan las comprobaciones automatizadas de TASK-11. No acredita aceptación visual o del IDE. |
| **TASK-11 — completada** | Restaurar, compilar Release con advertencias como errores y ejecutar la suite completa con TRX/Cobertura sobre las fuentes modificadas. Comparar con la línea base, revisar diff final y registrar comandos, códigos de salida, casos aprobados/fallidos/omitidos y cobertura. | SC-07, SC-09, SC-10; evidencia automatizada de AC-02, AC-03, AC-06, AC-08, AC-11, AC-12, AC-18 y regresión de criterios históricos cubiertos por pruebas. | Requiere cambios preparados de TASK-10, no su cierre. Finaliza con build y suite satisfactorios, umbrales evaluados y resultados trazables. No ejecutar tests con binarios viejos tras un build fallido. No sustituye TASK-12. |
| **TASK-12 — completada** | Validar en Visual Studio la integración y apariencia según la lista manual inferior. Registrar versión evaluada, entorno, observaciones y evidencia por AC; consolidar el cierre de White. | SC-01 a SC-09 y SC-11; AC-01 a AC-18 combinando evidencia de TASK-11, revisión estática y recorridos manuales. | Depende de TASK-11 y de disponer del IDE. Finaliza solo con criterios aplicables comprobados sin pendientes. Si falta un recorrido o evidencia visual, permanece pendiente o bloqueada; no se extrapola la aceptación histórica. |

**Detalle de TASK-10:**

- En `CapybaraTests`, agregar White al caso de conservación del color explícito; ampliar la pertenencia del color aleatorio; comprobar la paleta exacta y ordenada de cuatro colores mediante comparación de secuencia, conservando el caso de protección frente a modificación del arreglo devuelto. Mantener la prueba de Brown predeterminado. No exigir que White ni todos los colores aparezcan en una cantidad fija de sorteos: la elegibilidad se sustenta además en revisar que `CreateRandom()` usa toda la paleta compartida. No introducir inyección de Random ni refactorizaciones para este cambio.
- En `CapybaraRenderingTests`, agregar White a los DataRow existentes: reutilizar el recorrido STA por estados, tamaños y frames y las aserciones de dimensiones, visibilidad, congelación y movimiento. No tratar estas aserciones como verificación de contraste o parecido.
- En `CapybaraPersistenceTests`, agregar `(PetColor.White, 1)` al round-trip de colección mixta para todos los tamaños; conservar las expectativas de PetType=15, nombre y contrato JSON, y los casos de compatibilidad histórica. Estas pruebas usan memoria; el archivo real y la restauración del IDE corresponden a TASK-12.

### Orden, línea base y verificaciones automatizadas

Orden: TASK-09 → preparación de TASK-10 → TASK-11 (habilita cierre de TASK-10) → TASK-12. Todas las tareas son técnicamente definibles; el plan y su ejecución están autorizados. No se propone delegación ni trabajo paralelo para este alcance.

La evidencia previa de TASK-07/TASK-08 corresponde a la paleta de tres colores y no se ha revalidado. Capturar una ejecución inicial y otra final identificando el código y entorno reales. Preservar cambios locales, incluida la especificación aprobada; no hacer reset, stash, commits ni limpiezas automáticas. No se ejecutó esta captura durante Planning.

Comandos de referencia desde la raíz, tomados de CLAUDE.md; usar directorios distintos para la evidencia inicial y final, por ejemplo `TestResults/White/Baseline/<ejecucion>` y `TestResults/White/Final/<ejecucion>`, sustituyendo `<directorio-de-resultados>`:

```powershell
msbuild VSPets.slnx /v:m /t:Restore /p:Configuration=Release
msbuild VSPets.slnx /v:m /m /warnaserror /p:Configuration=Release /p:DeployExtension=False
dotnet test test\VSPets.Test\VSPets.Test.csproj --configuration Release --no-build --no-restore --verbosity normal --results-directory <directorio-de-resultados> --logger "trx;LogFileName=test-results.trx" --blame-hang --blame-hang-timeout 2m --blame-hang-dump-type none --collect "Code Coverage;Format=Cobertura"
```

Confirmar herramientas durante TASK-09; si `msbuild` no está en PATH, localizar la instalación existente y registrar el ejecutable utilizado sin cambiar paquetes ni framework. Ejecutar las etapas en orden. Para este cambio basta una suite completa tras el cambio, que incluye los casos específicos; repetirla solo ante modificaciones o fallos que lo justifiquen.

CLAUDE.md documenta mínimos de cobertura de **20 % de líneas y 13 % de ramas**. Calcular y registrar ambos sobre el Cobertura generado; `dotnet test` no aplica esos umbrales por sí solo. El workflow citado no está disponible en el checkout examinado: no presumir ejecución de CI ni inventar su algoritmo de agregación. Si no puede obtenerse una medición comparable, registrar la limitación y dejar pendiente esa comprobación. No ejecutar benchmarks ni publicar la extensión.

### Validación manual de TASK-12

Usar un entorno de prueba de Visual Studio y datos de prueba, preservando el archivo personal de mascotas: `PetPersistenceService` utiliza `%APPDATA%\VSPets\pets.json`, por lo que un perfil experimental por sí solo no garantiza aislamiento del archivo. Registrar cómo se preservaron/restauraron los datos antes de probar reinicios.

1. Abrir el selector desde el menú de Visual Studio y desde el menú contextual. Comprobar Capybara, Random y el orden Brown/LightBrown/Gray/White sin duplicados; elegir White, observar la vista previa animada, confirmar el alta y cancelar otra alta sin agregar mascotas. Repetir selección explícita de los colores previos como regresión breve. AC-01, AC-02, AC-04, AC-16, AC-18.
2. Revisar White en Tiny, Small, Medium y Large, en temas claro y oscuro: silueta, rasgos, contornos y ausencia de recortes. Combinar los frames de todos los estados comprobados en TASK-11 con observación de animación en el IDE; identificar cualquier estado no observado. Usar mecanismos existentes de prueba/configuración para los tamaños, sin crear UI nueva. AC-06, AC-08.
3. Comprobar nombre automático, velocidad e interacciones compartidas con una White: renombrar, arrastrar, pelota, encuentros, reacción a compilación, opciones generales y ocultar/mostrar conservando color, nombre y tamaño. Eliminar una de varias mascotas y comprobar eliminar todas. Reutilizar la guía histórica como checklist, registrando resultados nuevos. AC-05, AC-07, AC-09, AC-10, AC-13, AC-17.
4. Con RememberPets activo, guardar y restaurar una colección mixta con White y datos anteriores; cubrir los tamaños existentes con instancias de prueba. Comprobar que una mascota eliminada no reaparece tras un guardado correcto. Registrar el archivo y reinicio reales; no cerrar con mascotas ocultas para ampliar una garantía excluida. Con RememberPets desactivado no exigir restauración. AC-11, AC-12, AC-14.
5. Para Random, comprobar la integración sin exigir un resultado concreto ni coincidencia con la vista previa. Sustentar elegibilidad de White con paleta y recorrido de código verificados en TASK-10/11. Para la elección inicial de especie, revisar `AddRandomPetAsync` sin inferir exclusión por observar unos pocos sorteos; distinguir restauración de generación inicial. AC-03, AC-15.

### Riesgos, bloqueos y mitigaciones

- **Contraste de White:** soporte estático existente no prueba legibilidad. TASK-12 debe resolverlo; si falla, registrar el defecto y evaluar una corrección acotada a Capybara White dentro del alcance aprobado, sin alterar otras especies. Repetir solo las verificaciones afectadas y las necesarias para cerrar tras cualquier corrección.
- **Pruebas aleatorias:** una expectativa limitada a tres colores produciría fallos intermitentes; ampliar pertenencia y verificar la fuente compartida de la elección, sin pruebas de frecuencia.
- **Compatibilidad:** preservar enums y contrato numérico; conservar casos legacy y añadir White=1 al round-trip. No introducir validaciones o migraciones laterales.
- **Entorno y evidencia:** herramientas/IDE no comprobados ahora y workflow ausente. Registrar bloqueos concretos en su tarea; no presentar resultados históricos ni comprobaciones estáticas como pruebas ejecutadas de White.

### Condiciones de cierre y seguimiento

El alcance termina con TASK-09 a TASK-12 completadas, diff acotado, compilación/suite y cobertura satisfactorias, validación visual e integración registradas, y evidencia aplicable para AC-01 a AC-18. Conservar aprobación del plan, estado de tarea y verificación de criterios como campos independientes. Si el código está listo pero falta TASK-12, informar implementación pendiente de validación manual; no declarar cierre funcional. Un fallo previo no se corrige como parte de White sin ampliar alcance.

En esta etapa solo se documentó el plan: no se modificaron código, pruebas ni spec.md, ni se ejecutaron restore/build/test o revisión visual. No quedan decisiones funcionales ni de aprobación del plan pendientes. TASK-09 a TASK-12 mantienen estado pendiente y los criterios de White siguen no verificados. La respuesta «Aprobado» confirma el plan técnico y no se interpreta automáticamente como permiso de implementación.

---

### Ejecución de White — 2026-12-18

Autorización: solicitud explícita de ejecutar el plan aprobado. Rama `feature/capybara-white`, HEAD inicial `03f05051b70fd870fe66f47fd9760ef9fd2c4faa`. Se preservaron las modificaciones previas de spec.md y plan.md. Entorno: MSBuild 18.13.2 en `C:\Program Files\Microsoft Visual Studio\18\Community\MSBuild\Current\Bin\MSBuild.exe`, SDK dotnet 11.0.101, destino net48.

TASK-09 completada: restore satisfactorio; el primer build restringido quedó sin progreso y fue interrumpido. El reintento autorizado fuera del sandbox terminó correctamente (build-retry.log). Suite inicial: 128/128 correctas, cero fallidas u omitidas. TASK-10 completada: White añadido a la paleta y tres casos de pruebas; pertenencia aleatoria ampliada y comparación de paleta ordenada conservando copia defensiva. No se modificaron enums, fábrica, renderizador, selector ni contrato JSON.

TASK-11 completada: comandos de restore/build/test de esta revisión, usando la ruta absoluta de MSBuild, `/fl` y logs locales; build Release con `/warnaserror` y `/p:DeployExtension=False` satisfactorio. Suite final: 131/131 correctas, cero fallidas u omitidas. No se ejecutó una fase Red separada: se reutilizaron casos parametrizados y se contrastó la suite antes/después. Diff de los cuatro archivos revisado y `git diff --check` satisfactorio.

| Evidencia | Línea base | Final |
|---|---|---|
| TRX | [128 pruebas](../../../../TestResults/White/Baseline/test-results.trx) | [131 pruebas](../../../../TestResults/White/Final/test-results.trx) |
| Build | [Reintento correcto](../../../../TestResults/White/Baseline/build-retry.log) | [Build correcto](../../../../TestResults/White/Final/build.log) |
| Líneas globales | 1419/4898 = 28,97 % | 1421/4898 = 29,01 % |
| Ramas globales | 306/1333 = 22,96 % | 308/1333 = 23,11 % |

Mediciones tomadas de los atributos globales de Cobertura (incluyen pruebas), sin sumar copias duplicadas del mismo reporte. Final: `TestResults/White/Final/1026be4d-fe5e-462f-9708-f3b635da48af/earroyo_PCVLW11096_2026-12-18.14_22_55.cobertura.xml`. Ambas superan 20 % de líneas y 13 % de ramas; no se afirma ejecución de CI.

**TASK-12 pendiente:** no se realizó revisión interactiva en Visual Studio, ni escritura/reinicio sobre datos personales. Se comprobó que no había un proceso devenv abierto. Se requiere completar los recorridos manuales ya detallados, particularmente contraste claro/oscuro, selector real y persistencia tras reinicio. La evidencia automatizada cubre creación White, paleta/default, renderizado por estados/tamaños y JSON en memoria; no acredita por sí sola los criterios completos de integración. Se conserva su aprobación y no se declaran verificados los AC de White ni el cierre funcional. No hubo commits, publicación ni despliegue de la extensión.

## Verificación independiente de White — 2026-12-18

Solicitud: verificar cumplimiento y registrar evidencias. Versión evaluada: HEAD `03f05051b70fd870fe66f47fd9760ef9fd2c4faa` más los cambios locales de White en Capybara.cs y sus tres clases de pruebas; rama feature/capybara-white. Documentos locales previos preservados. [Inventario SHA256](../../../../TestResults/White/Verification/sources.csv) de fuentes C#, XAML y proyectos fuera de bin/obj: comparación posterior sin cambios (0 hashes distintos). No se modificaron código, pruebas ni dependencias en Verification.

Se revisaron proyectos y pruebas antes de ejecutar: sin comandos personalizados de despliegue/publicación identificados; configuración Release con DeployExtension=False. La suite de persistencia opera sobre JSON en memoria, sin invocar escritura del archivo personal. No se desplegó ni publicó la extensión.

**V-01 — satisfactoria:** restore y build con salida 0, MSBuild 18.13.2, SDK 11.0.101, net48. Se ejecutaron los comandos de la sección automatizada usando la ruta absoluta de MSBuild, directorio `TestResults/White/Verification` y `/fl /flp:logfile=...` para restore/build. [Restore](../../../../TestResults/White/Verification/restore.log), [build](../../../../TestResults/White/Verification/build.log). Sin errores ni advertencias reportados.

**V-02 — satisfactoria:** dotnet test Release --no-build --no-restore, logger TRX, detección de hang 2m sin dump y Code Coverage; salida 0. [TRX actual](../../../../TestResults/White/Verification/test-results.trx): 131 pruebas correctas. Comparación por nombre con [línea base](../../../../TestResults/White/Baseline/test-results.trx): ningún caso eliminado y tres añadidos, exclusivamente CreatePet_Capybara_PreservesSelectedColor (White), RenderFrame_AllStatesHaveVisibleFrozenFramesAndMovingLegs (White) y MixedCollection_RoundTripsAllSizesAndNames (White,1). No se detectaron regresiones automatizadas.

**V-03 — satisfactoria:** [Cobertura](../../../../TestResults/White/Verification/4a030b50-0d98-4a1f-a802-3243ba2bfe4e/earroyo_PCVLW11096_2026-12-18.14_32_09.cobertura.xml), atributos globales (incluyen pruebas): líneas 1421/4898 = 29,01 %, ramas 308/1333 = 23,11 %. Superan mínimos 20 % y 13 %. Línea base: 28,97 % y 22,96 %. Coinciden con la ejecución Final previa; no se atribuye a CI ni se suman reportes duplicados.

**V-04 — satisfactoria, estática:** paleta compartida con White al final; Random indexa `_colors.Length`; selector y alta pasan null a la misma fábrica para Random. Constructor mantiene Brown. Enum White=1 y Capybara=15, JSON y candidatos de especie inicial sin cambios. AddRandomPetAsync excluye Capybara y el paquete distingue restauración de generación. Diff revisado; git diff --check satisfactorio.

**V-05 — pendiente, manual:** no se ejecutaron los recorridos de TASK-12 en Visual Studio. No se aporta evidencia visual de contraste ni evidencia de escritura/reinicio real. No se clasifica como bloqueada: no se ha demostrado un impedimento técnico; falta ejecución manual y registro de resultados. No se declaran fallos de producto por falta de esa evidencia.

### Matriz de aceptación previa a la confirmación manual

Todos los criterios mantienen aprobación **aprobado**. Esta matriz registra la verificación actual y prevalece sobre las menciones anteriores a criterios aún no evaluados. Una prueba parcial satisfactoria no acredita todo el criterio.

| Criterio | Verificación | Evidencia y límite |
|---|---|---|
| AC-01 | No verificado | Enum y enumeración del selector revisados; falta abrirlo y seleccionar en el IDE (V-05). |
| AC-02 | No verificado | V-02 conserva los cuatro colores por fábrica; faltan las dos entradas reales al selector. |
| AC-03 | Cumple | V-02 pertenencia aleatoria y paleta exacta; V-04 demuestra elegibilidad de los cuatro mediante la misma fábrica en vista previa y alta. No se exige frecuencia ni coincidencia de sorteos. |
| AC-04 | No verificado | V-02 genera frames White; falta observar animación y apariencia en vista previa. |
| AC-05 | Cumple | CreatePet_ReturnsCapybaraWithApprovedName, Constructor_UsesSpeciesDefaults y Rename_DoesNotAffectAnotherPetWithSameName pasan en V-02; generación revisada selecciona nombres no vacíos de la lista y permite repetición, independiente del color. |
| AC-06 | No verificado | V-02 comprueba dimensiones, congelación y píxeles visibles en los cuatro tamaños; falta legibilidad y recortes en temas claro/oscuro. |
| AC-07 | No verificado | Pruebas de velocidad Slow correctas; no cubren íntegramente ajustes globales y persecución del criterio. |
| AC-08 | No verificado | V-02 renderiza White en todos los estados; falta completar observación de presentación e integración activa. |
| AC-09 | No verificado | Arrastre y reacción a build probados en modelo; no cubren toda la interacción con pelota y encuentros dentro del IDE. |
| AC-10 | Cumple | Update_RespectsDisabledIdleAnimationsAndRandomBehaviors pasa en V-02; el control por opciones reside en BasePet y no depende del color. Evidencia de modelo, sin atribuir una revisión de UI. |
| AC-11 | No verificado | V-02 round-trip White/1 con nombres y tamaños correcto; falta guardado y restauración reales con RememberPets en el IDE. |
| AC-12 | No verificado | V-02 casos legacy conservan valores al deserializar/fabricar; falta completar el recorrido de carga real de archivo. |
| AC-13 | No verificado | Identidad independiente comprobada; falta eliminación individual y total en la colección activa. |
| AC-14 | No verificado | SnapshotAfterRemoval_RestoresOnlyRemainingPet pasa; falta eliminación/guardado/reinicio reales. |
| AC-15 | Cumple | V-04 comprueba lista explícita Cat/Dog/Fox/Bear/Axolotl y recorrido de inicio/restauración del paquete. Evidencia estática suficiente para la exclusión; no se infiere por muestreo. |
| AC-16 | No verificado | Falta cancelación del diálogo con comprobación de colección activa. |
| AC-17 | No verificado | Falta ocultar/mostrar White en el IDE conservando los cuatro atributos. |
| AC-18 | No verificado | V-02 acredita orden, copia defensiva y Brown predeterminado; V-04 el llenado del combo. Falta observar el selector real. |

**Resultado:** 4 criterios cumplen, 14 no verificados, ninguno demostrado como no cumple. TASK-09 a TASK-11 completadas; TASK-12 pendiente. No se certifica cumplimiento integral ni cierre funcional. La guía manual de TASK-12 define los pasos restantes; sus resultados deben identificar versión, ejecutor y observaciones. No se realizaron correcciones ni commits.

## Cierre de TASK-12 — confirmación del usuario

**V-05 — satisfactoria, manual.** Evidencia recibida en esta conversación: «TasK-12 satisfactoria.» Ejecutor/informante: el usuario. Se registra como confirmación del conjunto de recorridos definidos en TASK-12 para la implementación White evaluada en esta conversación; no como observación directa del agente. No se aportaron capturas, versión adicional del IDE ni resultados desglosados por paso; no se inventan esos datos. No se informaron excepciones ni incidencias.

La confirmación completa los recorridos pendientes: selector desde ambas entradas y cancelación; apariencia y animación White en tamaños y temas previstos; opciones e interacciones; ocultar/mostrar; colecciones, eliminación y persistencia con reinicio. La evidencia automatizada V-01 a V-04 se conserva sin volver a ejecutarla ni atribuirle observaciones visuales.

### Matriz de aceptación de la versión evaluada

Todos los criterios conservan aprobación **aprobado**. Esta matriz reemplaza el estado provisional de la evaluación anterior; las limitaciones anteriores se conservan como registro cronológico.

| Criterios | Verificación | Evidencia de cierre |
|---|---|---|
| AC-01, AC-02, AC-04, AC-16, AC-18 | Cumple | V-05: recorrido 1 de TASK-12, selector, alta, vista previa y cancelación; complementado por V-02/V-04. |
| AC-06, AC-08 | Cumple | V-05: recorrido 2, revisión visual en tamaños y temas; V-02 cubre frames/estados. |
| AC-07, AC-09, AC-13, AC-17 | Cumple | V-05: recorrido 3, velocidad, interacciones, eliminación y ocultar/mostrar; pruebas de modelo V-02. |
| AC-11, AC-12, AC-14 | Cumple | V-05: recorrido 4, guardado/restauración y eliminación tras reinicio; V-02 aporta JSON y compatibilidad en memoria. |
| AC-03, AC-05, AC-10, AC-15 | Cumple | Ya acreditados por V-02/V-04; V-05 complementa los recorridos 3 y 5. |

**Resultado final:** TASK-09 a TASK-12 completadas; AC-01 a AC-18 cumplen, con aprobación preservada. Cierre funcional de White sustentado en 131 pruebas correctas, cobertura superior a los mínimos, revisión estática y validación manual confirmada por el usuario. No se modificó código ni se ejecutaron nuevas pruebas en este registro. No se realizaron commits ni publicaciones.
