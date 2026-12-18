---
name: verification
description: Evalúa el cumplimiento de una implementación mediante criterios de aceptación, compilación, pruebas y evidencia trazable. Informa resultados sin modificar código, pruebas ni dependencias.
---

# Verification

Comprobar objetivamente una implementación, con verificaciones proporcionales al alcance y riesgo e independientes del lenguaje, framework o repositorio.

## Preparación

1. Consultar `CLAUDE.md`, instrucciones aplicables, la especificación vigente con sus criterios de aceptación, el plan correspondiente a la implementación evaluada y sus verificaciones previstas. Consultar planes históricos solo si aportan línea base o contexto necesario. Reutilizar contexto suficiente sin exigir etapas anteriores ni documentos para un trabajo ya autorizado.
2. Delimitar lo evaluado y preservar decisiones e identificadores existentes. Separar criterios aprobados de propuestas pendientes; comprobar una propuesta no la convierte en requerimiento confirmado.
3. Identificar la versión evaluada: commit y cambios locales relevantes, incluidos archivos nuevos, si existe Git; de otro modo, una instantánea o identificación reproducible de los archivos. Registrar entorno y configuración que condicionen los resultados.
4. Recuperar la línea base disponible y los comandos y umbrales documentados. Comprobar que la comparación sea válida; sin línea base, indicar que un fallo actual no demuestra por sí solo una regresión.

## Ejecución y evidencia

- Antes de ejecutar comandos de validación, revisar sus scripts, configuración y acciones encadenadas pertinentes para comprobar que no activen despliegues, publicaciones ni modificaciones de datos reales sin autorización. Utilizar entornos y datos de prueba cuando corresponda; si esos efectos no pueden descartarse o aislarse, solicitar autorización antes de ejecutar.
- Ejecutar compilación y testing pertinentes, respetando prerrequisitos y orden del proyecto. Los artefactos normales de estas comprobaciones están permitidos; no modificar código productivo, pruebas ni dependencias para hacerlas pasar.
- Elegir comprobaciones disponibles y relevantes; no asumir CI, cobertura o pruebas automatizadas. Verificar explícitamente los umbrales documentados: ejecutar pruebas no demuestra por sí solo que se alcanzaron.
- Distinguir pruebas automatizadas, revisión estática y validación manual. Registrar comandos, configuración, códigos de salida, resultados y ubicación de evidencia cuando exista; para validaciones manuales, pasos, resultado y quién las realizó. En documentos persistidos, registrar evidencia consolidada: comandos, resultados resumidos, versión evaluada y referencias a los artefactos. Conservar logs y resultados detallados en los mecanismos existentes del proyecto, como directorios de resultados o artefactos de CI, sin copiarlos ni repetir información ya registrada.
- Comparar con la línea base cuando exista, investigar diferencias dentro del alcance y separar regresiones demostradas de fallos preexistentes o de entorno. No corregirlos en esta etapa.
- Clasificar cada comprobación como **satisfactoria**, **fallida**, **bloqueada** o **pendiente**. Bloqueada significa que un impedimento evita ejecutarla o concluirla; pendiente significa que aún no se realizó. Explicar el motivo y no inventar resultados.

## Criterios y cierre

Relacionar comprobaciones y evidencia con cada criterio mediante sus identificadores. Mantener independientes sus dos estados:

- **Aprobación:** pendiente, aprobado o rechazado; no cambiarla por el resultado de una comprobación.
- **Verificación:** no verificado, cumple o no cumple. Usar cumple solo con evidencia suficiente para todo el criterio y no cumple ante evidencia de incumplimiento. Una comprobación bloqueada o pendiente sin evidencia concluyente deja el criterio no verificado; una comprobación satisfactoria parcial no basta para marcarlo cumple.

Actualizar estados persistidos únicamente con autorización y evidencia suficiente para la versión evaluada. Sin autorización, presentar la evaluación en la conversación. No trasladar resultados a otra versión sin comprobar su vigencia. Señalar evidencias registradas que hayan perdido vigencia por cambios posteriores en el código, la especificación o el entorno. No agregar evidencia nueva a planes completados o cancelados; asociarla al plan activo o presentarla en la conversación.

Entregar alcance y versión, relación entre criterios y resultados, comparación con la línea base, comandos y evidencias, fallos, bloqueos y límites de verificación. Indicar qué falta comprobar sin convertir la falta de evidencia en cumplimiento. Detenerse sin iniciar automáticamente correcciones u otra etapa.
