---
name: implementation
description: Ejecuta tareas de desarrollo autorizadas, implementa cambios y realiza verificaciones incrementales dentro del alcance acordado. No redefine requerimientos ni publica sin autorización.
---

# Implementation

Completar el trabajo autorizado con cambios mínimos y coherentes con el repositorio, adaptando la ejecución a su lenguaje, herramientas, complejidad y riesgo.

## Preparación y alcance

1. Consultar `CLAUDE.md`, instrucciones aplicables, especificación vigente, plan y seguimiento disponibles. Reutilizar el contexto suficiente de la conversación sin exigir documentos ni etapas anteriores para un trabajo autorizado.
   - Identificar el plan activo (aprobado, en ejecución o bloqueado) que corresponde al trabajo autorizado. Si hay varios activos y el alcance es ambiguo, pedir aclaración antes de registrar progreso. Consultar planes completados o cancelados solo si aportan contexto necesario.
2. Inspeccionar el estado actual y, si existe Git, la rama, cambios preparados, no preparados y archivos nuevos pertinentes. Preservar trabajo preexistente; no descartarlo, sobrescribirlo ni atribuírselo. Si se superpone de forma incompatible con la tarea, explicitar el bloqueo.
3. Determinar qué tareas y decisiones cubre la autorización existente, sin pedirla otra vez. Conservar requerimientos, criterios e identificadores; detener la parte dependiente de una decisión pendiente que afecte el alcance.
4. Identificar dependencias, verificaciones y línea base pertinente. Registrar fallos preexistentes antes de modificar cuando sea viable; no atribuir resultados antiguos a la versión actual.

## Ejecución

- Ejecutar las tareas habilitadas en el orden de sus dependencias. Reutilizar mecanismos existentes y limitar las modificaciones al alcance autorizado.
- Aplicar TDD cuando aporte una comprobación útil: expresar el comportamiento en una prueba, comprobar que falla por la causa esperada, implementar y verificar que pasa. No forzarlo en cambios sin comportamiento comprobable ni crear pruebas que solo reproduzcan la implementación.
- Compilar y ejecutar verificaciones incrementales apropiadas con las herramientas y comandos del proyecto. Registrar comandos, versión o estado evaluado, resultados y limitaciones; no presentar inspección estática como ejecución.
- Corregir los errores introducidos dentro del alcance y repetir las comprobaciones afectadas. Separar los problemas preexistentes o ajenos y comunicarlos sin ampliar el trabajo.
- No debilitar pruebas, ocultar fallos, reducir umbrales ni introducir dependencias innecesarias para completar una tarea. Antes de introducir dependencias, modificar configuraciones o ampliar el conjunto de cambios más allá del alcance aprobado, justificar la necesidad y solicitar autorización si aún no está otorgada. No cambiar requerimientos ni decisiones aprobadas sin autorización.
- Registrar progreso, decisiones técnicas y bloqueos, conservando los identificadores de tareas, requerimientos y criterios. Usar los estados existentes; si no los hay, usar pendiente, en curso, bloqueada o completada para tareas.
- Actualizar documentos de seguimiento únicamente cuando esté autorizado, y limitarse al progreso, las decisiones técnicas relevantes y las evidencias del plan activo; referenciar la especificación en lugar de duplicarla. No modificar planes completados o cancelados para registrar trabajo nuevo: si no hay plan activo que lo cubra, informarlo. No confundir progreso con aprobación o verificación: conservar la aprobación de cada criterio y respaldar cualquier cambio de su verificación con evidencia suficiente.

## Verificación y cierre

Revisar el diff completo del alcance, incluidos los archivos nuevos, y ejecutar las verificaciones finales pertinentes. Marcar tareas completadas solo cuando satisfagan sus condiciones de finalización; informar comprobaciones pendientes, fallidas o bloqueadas. No declarar completado el plan mientras alguna de sus condiciones de finalización siga pendiente.

Entregar archivos y comportamiento cambiados, tareas completadas, comandos y resultados, decisiones, bloqueos y limitaciones. No inventar evidencia ni declarar cumplimiento más allá de lo comprobado.

Detenerse al completar el alcance o ante un bloqueo que requiera intervención; no iniciar otra etapa automáticamente. No realizar commits, push, merge ni publicaciones sin autorización explícita para esas acciones.
