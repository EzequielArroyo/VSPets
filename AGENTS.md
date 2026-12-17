# Instrucciones para agentes — VSPets

## Proyecto y estructura (verificado)

Extensión VSIX de mascotas animadas sobre la barra de estado de Visual Studio.
Usa C#, .NET Framework 4.8 (`net48`), WPF y Community.VisualStudio.Toolkit.
Los proyectos declaran `LangVersion=latest`; esto no habilita APIs de runtimes posteriores.

- `VSPets.slnx`: solución con tres proyectos.
- `src/VSPets.csproj`: único proyecto productivo. `VSPetsPackage.cs` coordina el ciclo de vida y `StatusBarInjector.cs` integra el canvas con el IDE.
- `src/Pets`, `src/Models`: especies, comportamiento, estados y pelota.
- `src/Services`: administración de mascotas y persistencia JSON.
- `src/Controls`, `src/Animation`: interfaz WPF y renderizado procedural con caché.
- `src/Commands`, `src/Options`: comandos y opciones del Toolkit.
- `test/VSPets.Test`: MSTest; referencia el proyecto productivo y deshabilita el paralelismo del ensamblado.
- `test/VSPets.Benchmarks`: BenchmarkDotNet; compila fuentes enlazadas del renderizador y enums, sin ProjectReference al proyecto productivo.
- `.github/workflows/build.yaml`: compilación, pruebas, cobertura y publicación.

## Convenciones y arquitectura existentes (verificado)

- Aplicar `.editorconfig`: espacios, CRLF, cuatro espacios en C#, llaves en líneas separadas, `using` fuera del namespace y System primero; campos privados `_camelCase` y métodos async con sufijo `Async`. Respetar las excepciones existentes sin reformatear archivos ajenos al cambio.
- Seguir los patrones `ToolkitPackage`, `BaseCommand<T>` y `BaseOptionModel<T>`. Consultar `.github/instructions/vsixtoolkit.instructions.md` para trabajo sobre el Toolkit.
- Mantener la organización funcional del único proyecto productivo: no hay capas en proyectos separados. La UI usa code-behind y eventos.
- Las especies heredan `BasePet : IPet`; comparten máquina de estados y exponen parámetros virtuales. `PetManager` es singleton, contiene la fábrica y coordina simulación y controles.
- `PetControl` consume eventos del modelo y `ProceduralSpriteRenderer` genera imágenes por tipo, color, estado, frame y tamaño. El selector enumera `PetType`; fábrica y dibujo usan casos explícitos.
- La UI se actualiza en el hilo principal mediante Dispatcher/JoinableTaskFactory. Conservar sincronización, liberación de recursos y desuscripción de eventos. Los comandos registran errores con `LogAsync()` y muestran mensajes en la barra de estado.
- `PetPersistenceService` guarda `PetData` (nombre, tipo, color, tamaño) en `%APPDATA%\VSPets\pets.json`; el paquete guarda/restaura según `RememberPets`. No hay base de datos.

## Comandos de compilación y pruebas (extraídos de CI)

Desde la raíz, en Windows con `msbuild` y `dotnet` disponibles y los componentes de compilación para VSIX/net48. CI usa MSBuild y SDK .NET 9.0.x; el destino sigue siendo net48.
Estos comandos sustituyen las variables del workflow por sus valores y usan `TestResults` local:

```powershell
msbuild VSPets.slnx /v:m /t:Restore /p:Configuration=Release
msbuild VSPets.slnx /v:m /m /warnaserror /p:Configuration=Release /p:DeployExtension=False
dotnet test test\VSPets.Test\VSPets.Test.csproj --configuration Release --no-build --no-restore --verbosity normal --results-directory TestResults --logger "trx;LogFileName=test-results.trx" --blame-hang --blame-hang-timeout 2m --blame-hang-dump-type none --collect "Code Coverage;Format=Cobertura"
```

Ejecutar pruebas después de restaurar y compilar. CI exige cobertura mínima de 20 % de líneas y 13 % de ramas mediante un paso adicional del workflow; `dotnet test` por sí solo no aplica esos umbrales. La CI no ejecuta benchmarks. No confundir compilación con los pasos de publicación.

## Reglas propuestas para agentes (nuevas, no convenciones históricas)

- Trabajar dentro del alcance autorizado. Separar hallazgos preexistentes de cambios solicitados; no añadir refactorizaciones, correcciones laterales ni decisiones funcionales pendientes de aprobación.
- Para funcionalidades nuevas, recorrer modelo, fábrica, UI, renderizado, opciones y persistencia según corresponda. Agregar pruebas de comportamiento relevantes; los casos por especie existentes son explícitos y no se amplían automáticamente.
- Conservar la generación aleatoria de especie como decisión independiente de su aparición en el selector; no ampliar sus candidatas sin que el alcance lo requiera.
- Preservar net48, dependencias necesarias y los destinos declarados en `src/source.extension.vsixmanifest`. No cambiar framework, arquitecturas ni paquetes por conveniencia incidental.
- Preservar los valores numéricos existentes de enums persistidos: no reordenar ni renumerar miembros. Mantener la lectura de datos anteriores; cualquier cambio del contrato JSON requiere alcance explícito y pruebas de compatibilidad.
- Revisar los generadores declarados en `src/VSPets.csproj` antes de tocar `VSCommandTable.cs` o `source.extension.cs`; partir de sus fuentes `.vsct` y `.vsixmanifest`.
- Ejecutar verificaciones proporcionales cuando la tarea permita ejecución. Para cambios de código, usar compilación y pruebas; para cambios visuales, indicar si hubo revisión en Visual Studio. No afirmar corrección visual por aprobar pruebas unitarias.
- Revisar el diff y comunicar archivos cambiados, comportamiento resultante, comandos ejecutados, resultados y limitaciones. Distinguir evidencia estática de validación en ejecución; informar comprobaciones omitidas y su motivo.
- No realizar commits ni publicar la extensión sin instrucción del usuario.

## Límite de verificación de este documento

Estructura, convenciones y comandos contrastados con código, proyectos, `.editorconfig` y workflow. Los comandos no se ejecutaron al crear este archivo; no se verificaron herramientas locales, resultados de CI ni compatibilidad visual en el IDE.
