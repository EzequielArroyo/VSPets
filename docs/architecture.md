# Arquitectura actual de VSPets

Fecha de contraste con el código: 2026-12-17. Documento descriptivo derivado de Discovery general y específico; no propone una arquitectura nueva ni un plan de cambios.

**Hecho comprobado** significa observado en fuentes o configuración. **Inferencia** significa una interpretación o consecuencia deducida, sin reproducción en ejecución. No se ejecutaron la aplicación, compilaciones, pruebas ni benchmarks para esta documentación. Las reglas de trabajo y los comandos están en [AGENTS.md](../AGENTS.md); no se duplican aquí.

## Solución, tecnologías y dependencias

**Hechos comprobados.** [VSPets.slnx](../VSPets.slnx) contiene tres proyectos, todos con destino `net48`:

| Proyecto | Responsabilidad y dependencias |
|---|---|
| [VSPets](../src/VSPets.csproj) | Único proyecto productivo: extensión VSIX, WPF, Visual Studio SDK, Community.VisualStudio.Toolkit, herramientas de VSIX y Emoji.Wpf. Declara `LangVersion=latest`. |
| [VSPets.Test](../test/VSPets.Test/VSPets.Test.csproj) | MSTest/VSTest; tiene `ProjectReference` a VSPets y referencias WPF. |
| [VSPets.Benchmarks](../test/VSPets.Benchmarks/VSPets.Benchmarks.csproj) | Ejecutable BenchmarkDotNet con diagnósticos de Visual Studio. No referencia VSPets como proyecto: compila enlaces a `ProceduralSpriteRenderer.cs`, `PetEnums.cs` y `PetState.cs`. |

El [manifiesto VSIX](../src/source.extension.vsixmanifest) declara Visual Studio desde 17.0 y arquitecturas amd64/arm64. Las plataformas de la solución no deben confundirse con los destinos de instalación del manifiesto. La compatibilidad está declarada, no verificada aquí en instalaciones reales.

La persistencia usa Newtonsoft.Json; no figura como paquete directo en el proyecto productivo. No se verificó su origen transitivo mediante restauración. No se identificaron conexiones a bases de datos, ORM ni migraciones en el código revisado.

**Inferencia arquitectónica.** Es una extensión con organización funcional dentro de un único ensamblado productivo, coordinación centralizada y eventos .NET. Las carpetas no constituyen capas independientes. No se identificó un contenedor propio de inyección de dependencias ni una separación MVVM general; existen code-behind y un modelo de presentación pequeño (`PetTypeItem`).

## Componentes y responsabilidades

| Componente y fuente | Responsabilidad comprobada |
|---|---|
| [VSPetsPackage](../src/VSPetsPackage.cs), `InitializeAsync`, `Dispose` | Registra comandos, carga opciones, inicializa mascotas, escucha compilaciones, restaura y guarda la colección. |
| [StatusBarInjector](../src/StatusBarInjector.cs), `InjectControlAsync`, `EnsureUIAsync` | Busca `StatusBarPanel` y un Grid en el árbol visual del IDE e inserta el canvas superpuesto. Reintenta la búsqueda hasta diez veces. |
| [Commands](../src/Commands/AddPetCommand.cs) | Comandos del Toolkit para agregar, eliminar todas y alternar visibilidad; llaman al administrador. |
| [PetManager](../src/Services/PetManager.cs) | Singleton: fábrica, altas/bajas, colecciones, controles, pelota, encuentros, visibilidad y temporizador de simulación. Usa `ReaderWriterLockSlim`. |
| [IPet](../src/Pets/IPet.cs) y [BasePet](../src/Pets/BasePet.cs) | Contrato y comportamiento común: identidad, posición, estados, movimiento, animación, arrastre, mensajes y reacción a compilaciones. |
| [PetState](../src/Models/PetState.cs), [PetEnums](../src/Models/PetEnums.cs), [Ball](../src/Models/Ball.cs) | Estados y valores del modelo; pelota con fricción, rebotes, detención, captura e identificación de perseguidor. |
| [PetControl](../src/Controls/PetControl.xaml.cs) y [PetHostCanvas](../src/Controls/PetHostCanvas.cs) | Presentación de cada mascota, transformaciones, interacción con el mouse, menús y alojamiento visual. |
| [PetSelectionDialog](../src/Controls/PetSelectionDialog.xaml.cs) y [PetTypeItem](../src/Controls/PetTypeItem.cs) | Selección de especie/color, etiquetas, iconos y vista previa animada. |
| [ProceduralSpriteRenderer](../src/Animation/ProceduralSpriteRenderer.cs) | Dibujo WPF por especie y frame, paletas, contornos, caché y precalentamiento en tareas de fondo. |
| [General](../src/Options/General.cs) y [PetBehaviorSettings](../src/Models/PetBehaviorSettings.cs) | Opciones del Toolkit y banderas compartidas de animación/comportamiento. |
| [PetPersistenceService y PetData](../src/Services/PetPersistenceService.cs) | Lectura/escritura JSON y DTO de la colección. |

`PetManager` depende de modelos, controles, renderizador e integración con Visual Studio; `PetControl` también llama a `PetManager`. `BasePet.GlobalSpeedFactor()` consulta `General.Instance` y `SetState()` consulta `ProceduralSpriteRenderer.Instance`. **Inferencia:** el dominio no es independiente de opciones y animación; las dependencias internas no son unidireccionales.

## Creación, presentación y animación

**Flujo comprobado**, basado en los métodos citados:

1. `AddPetCommand.ExecuteAsync()` o `PetControl.AddPetFromMenuAsync()` abre el selector.
2. El constructor de `PetSelectionDialog` enumera `PetType`, crea elementos con `CreatePetTypeItem()` y los ordena por nombre. `FormatPetName()` deriva la etiqueta del enum; el icono se renderiza en Idle, frame 0, tamaño Medium.
3. `UpdateColorOptions()` crea una mascota temporal con la fábrica y consulta `BasePet.GetPossibleColors()`. La opción Random se representa mediante color `null`.
4. `UpdatePreview()` crea otra instancia, la orienta a la derecha y fija Walking/Large. Su temporizador llama a `BasePet.UpdateAnimation()` sin desplazarla. El diálogo no ofrece selección de nombre ni tamaño.
5. Confirmar llama a `PetManager.AddPetAsync(tipo, color)`. `CreatePet()` despacha por `PetType`; no reutiliza la instancia de vista previa. Un color aleatorio puede cambiar al confirmar.
6. `AddPetAsync()` inicializa el canvas si hace falta, crea el modelo, solicita precalentamiento, aplica nombre/tamaño opcionales, crea `PetControl`, establece posición/dirección y estado Entering, registra la instancia, la agrega al canvas y emite `PetAdded`.
7. `OnUpdateTick()` actualiza simulación y controles. Usa un DispatcherTimer inicialmente de 33 ms, con modos adaptativos de 50/66 ms. La persecución se coordina en el administrador. La UI usa el hilo principal.
8. `BasePet.Update()` avanza frames, transiciones, comportamientos y movimiento. Los eventos `FrameChanged` y `StateChanged` llegan a `PetControl`.
9. `PetControl.UpdateSprite()` llama a `RenderFrame(tipo, color, estado, frame, tamaño)` y asigna el BitmapSource a `PetSprite.Source`. Ante un fallo de caché, `CreateSprite()` dibuja la especie en un RenderTargetBitmap y lo congela con `Freeze()`.

Fuentes del flujo: [comando](../src/Commands/AddPetCommand.cs), [selector](../src/Controls/PetSelectionDialog.xaml.cs), [administrador](../src/Services/PetManager.cs), [modelo base](../src/Pets/BasePet.cs), [control](../src/Controls/PetControl.xaml.cs) y [renderizador](../src/Animation/ProceduralSpriteRenderer.cs).

El renderizador define cantidad/duración de frames por estado, sin recibir especie: Walking usa 4 frames de 0.15 s; Running, 4 de 0.08 s; Sleeping, 2 de 0.8 s. `GetLegPositions()` usa tablas de desplazamientos. El control añade transformaciones WPF de respiración, inclinación, transición y comportamientos; `SetDirection()` invierte la imagen según `FacesLeftByDefault`.

### Especie de referencia: Cat

[Cat.cs](../src/Pets/Cat.cs) hereda `BasePet`, declara tipo, emoji, saludo, 28 nombres y parámetros propios de transición/movimiento ocioso. Su constructor admite nombre y color; el predeterminado es Orange. `GetPossibleColors()` devuelve siete colores, mientras `CreateRandom()` usa cinco: excluye LightBrown y Tuxedo. Hereda velocidad Normal, tamaño Small y orientación gráfica hacia la izquierda.

`DrawCat()` en el renderizador dibuja cuerpo, patas, cabeza, orejas, ojos, boca, bigotes y cola mediante primitivas WPF escaladas por `size / 32.0`. El color Tuxedo tiene vientre blanco y los colores claros reciben contorno según la paleta común. No utiliza el emoji como imagen principal ni requiere una hoja de sprites externa.

## Puntos de extensión y convenciones observadas

| Punto | Mecanismo actual | Límite comprobado |
|---|---|---|
| Catálogo | `PetType` en PetEnums | El selector lo enumera automáticamente; otras listas son explícitas. |
| Modelo | Subclases de BasePet | Identidad, nombres y colores son abstractos; velocidad, orientación y parámetros visuales son virtuales. |
| Comportamientos | `GetPossibleBehaviors`, `GetBehaviorDuration`, `GetBehaviorSpeech` | Son extensibles, pero `PetControl.OnPetBehavior()` reconoce cadenas concretas. |
| Construcción | `PetManager.CreatePet()` | Switch explícito; el caso desconocido devuelve un gato aleatorio. |
| Dibujo | `CreateSprite()` y métodos privados `Draw...` | Switch explícito con dibujo genérico por defecto; no hay registro de renderizadores por especie. |
| Generación inicial | `AddRandomPetAsync()` | Lista independiente: Cat, Dog, Fox, Bear y Axolotl. |
| Persistencia | PetData y reconstrucción por fábrica | Solo cuatro atributos comunes. |
| Pruebas | DataRow y tests por especie | La cobertura de especies nuevas no se incorpora automáticamente. |

Fuentes: [BasePet](../src/Pets/BasePet.cs), [PetEnums](../src/Models/PetEnums.cs), [PetManager](../src/Services/PetManager.cs), [PetControl](../src/Controls/PetControl.xaml.cs), [renderizador](../src/Animation/ProceduralSpriteRenderer.cs) y [PetCreationTests](../test/VSPets.Test/PetCreationTests.cs).

`ChooseNextState()`, `UpdateMovement()` y `GetStateDuration()` son privados; `Update()` no es virtual. El selector y el control realizan conversiones a BasePet. **Inferencia:** implementar únicamente IPet o introducir locomoción muy distinta no garantiza aprovechar todas las funcionalidades existentes. Los patrones observados son herencia con parámetros virtuales, fábrica simple, máquina de estados, eventos, singletons y DTO; estos nombres son interpretaciones del código.

## Persistencia y tratamiento de errores

**Hechos comprobados.** `PetPersistenceService` guarda `%APPDATA%\VSPets\pets.json` con Newtonsoft.Json y sobrescribe el archivo completo. PetData conserva nombre, tipo, color y tamaño; no conserva Guid, posición, estado, frame o pelota. `VSPetsPackage.InitializeAsync()` restaura mediante `AddPetAsync`; `Dispose()` guarda si RememberPets está activo y espera hasta tres segundos. El límite de espera no cancela la tarea de escritura.

La carga devuelve una lista vacía si falta el archivo, el resultado es null o ocurre un error. Guardado/carga/eliminación registran excepciones; el guardado no propaga explícitamente su fallo. El almacenamiento de opciones se delega a `BaseOptionModel<General>`; su implementación interna no está en este repositorio.

Fuentes: [persistencia](../src/Services/PetPersistenceService.cs), [ciclo del paquete](../src/VSPetsPackage.cs) y [opciones](../src/Options/General.cs).

Los comandos capturan errores y notifican en la barra de estado; el bucle de actualización captura por mascota. `BasePet.GlobalSpeedFactor()` usa velocidad normal ante errores sin registrarlos. La observación de tareas no es uniforme: el lanzamiento aleatorio observa excepciones mediante una continuación, pero el doble clic y `PreWarmCache()` descartan tareas sin captura local. Fuentes: [AddPetCommand](../src/Commands/AddPetCommand.cs), [PetManager](../src/Services/PetManager.cs), [BasePet](../src/Pets/BasePet.cs), [PetControl](../src/Controls/PetControl.xaml.cs) y [renderizador](../src/Animation/ProceduralSpriteRenderer.cs).

**Inferencia:** predomina registrar y continuar, con distintas señales de fallo según el componente; el llamador de SavePetsAsync no puede distinguir éxito de escritura de error registrado mediante su resultado.

## Testing y validación configurada

**Hechos comprobados.** Hay 70 métodos con TestMethod, no 70 ejecuciones garantizadas:

- [BasePetTests](../test/VSPets.Test/BasePetTests.cs): 36 métodos, usando Cat para estados, eventos, movimiento, transiciones, arrastre y opciones.
- [PetCreationTests](../test/VSPets.Test/PetCreationTests.cs): 21 métodos; incluye 15 DataRow explícitos para fábrica. `PetData_PropertiesRoundTrip` solo verifica propiedades, no serialización JSON.
- [BallTests](../test/VSPets.Test/BallTests.cs): 13 métodos de física y captura.

[AssemblyInfo.cs](../test/VSPets.Test/AssemblyInfo.cs) declara DoNotParallelize. Algunos tests modifican banderas estáticas y las restauran con finally; el avance de simulación se controla con Update(deltaTime, ...).

El [workflow](../.github/workflows/build.yaml) configura build Release en Windows, advertencias como errores, pruebas con TRX y Cobertura, y umbrales de 20 % de líneas y 13 % de ramas. Son umbrales configurados, no resultados medidos aquí.

Los benchmarks de [sprites](../test/VSPets.Benchmarks/SpriteRendererBenchmarks.cs), [claves](../test/VSPets.Benchmarks/CacheKeyBenchmarks.cs) y [cálculos/caché/métricas](../test/VSPets.Benchmarks/AnimationMathBenchmarks.cs) miden desempeño; algunos comparan algoritmos reproducidos dentro del benchmark. No equivalen a pruebas funcionales ni a mediciones integrales dentro del IDE, y el workflow no los ejecuta.

No se identificaron pruebas de UI/Visual Studio, comparación visual, persistencia real en archivos ni ciclo completo de restauración/cierre en los tests presentes. **Inferencia:** la protección automatizada se concentra en simulación y creación, con menor respaldo para integración y persistencia.

## Limitaciones técnicas conocidas e inconsistencias

| Evidencia comprobada | Consecuencia inferida o límite de validación |
|---|---|
| BasePet consulta opciones y renderizador; PetManager y controles se conocen mutuamente. | No hay un núcleo de dominio aislado para reutilizar sin esas dependencias. |
| StatusBarInjector busca nombres y estructura en el árbol visual de Visual Studio. | Cambios del IDE pueden afectar la integración; no se verificó en distintas versiones. |
| Factory devuelve Cat para tipos desconocidos; renderer ofrece dibujo genérico. | Un registro incompleto puede quedar oculto por esos valores alternativos. |
| HidePetsAsync guarda DTO en memoria y vacía la colección activa; Dispose del paquete guarda GetPets(). | Cerrar con mascotas ocultas podría sobrescribir el archivo con una lista vacía. Riesgo deducido, no reproducido. |
| El servicio sobrescribe directamente el JSON, sin reemplazo atómico ni coordinación entre procesos. | Interrupciones o varias instancias podrían afectar los datos; no se ensayaron esos casos. |
| Los enums persistidos tienen valores implícitos y el servicio no configura StringEnumConverter. | Con la serialización numérica predeterminada, reordenarlos puede alterar el significado de archivos anteriores. No se validó con archivos reales. |
| La caché del renderer combina especie, color, estado, frame y tamaño, con límite de 500 imágenes. | Más variantes pueden aumentar fallos de caché y trabajo de renderizado; no hay medición actual. |

Fuentes de estas limitaciones: [BasePet](../src/Pets/BasePet.cs), [PetManager](../src/Services/PetManager.cs), [StatusBarInjector](../src/StatusBarInjector.cs), [VSPetsPackage](../src/VSPetsPackage.cs), [persistencia](../src/Services/PetPersistenceService.cs), [enums](../src/Models/PetEnums.cs) y [renderizador](../src/Animation/ProceduralSpriteRenderer.cs).

El [README](../README.md) describe hojas de sprites renderizadas en segundo plano. La ruta actual de PetControl usa renderizado procedural; en un fallo de caché RenderFrame dibuja sincrónicamente, aunque existe precalentamiento en segundo plano. [SpriteManager](../src/Animation/SpriteManager.cs) contiene carga de recursos gráficos, pero no se encontraron referencias externas a esa clase en el código revisado. La documentación comercial no demuestra el recorrido técnico actual; no se modificó durante esta revisión.
