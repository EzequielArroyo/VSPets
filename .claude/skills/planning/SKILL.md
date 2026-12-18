---
name: planning
description: Transforma requerimientos aprobados en un plan técnico ejecutable con tareas, dependencias y verificaciones trazables. Documenta un plan por cambio significativo solo con autorización; no implementa.
---

# Planning

Definir cómo realizar el alcance aprobado, con detalle proporcional a su complejidad y riesgo, sin asumir lenguaje, framework ni repositorio.

## Contexto y límites

- Consultar `CLAUDE.md`, las instrucciones aplicables, la especificación y el Discovery disponibles. Reutilizar contexto suficiente de la conversación; no exigir documentos ni etapas anteriores para trabajo ya autorizado.
- Comprobar qué requerimientos están confirmados y qué criterios están aprobados, junto con la decisión que los respalda. No convertir propuestas pendientes en compromisos; aislar las tareas dependientes de decisiones no resueltas.
- Preservar decisiones e identificadores existentes, incluidos `RF-001`, `RNF-001` y `CA-001`. No modificar requerimientos ni aprobar el plan en nombre del usuario.
- Explorar en solo lectura. No implementar ni ejecutar comandos que alteren estado; la única escritura permitida es el archivo del plan cuando esté autorizada.

## Planes y ciclo de vida documental

- Respetar la convención documental del repositorio. Sin convención establecida, usar esta estructura; no imponerla a correcciones triviales ni migrar documentación existente sin autorización:

  ```
  docs/
  ├── architecture.md
  ├── decisions/
  └── features/<funcionalidad>/
      ├── spec.md                   # especificación vigente
      └── plans/NNN-descripcion.md  # un plan por cambio significativo
  ```

- Crear un plan independiente por cada cambio significativo. Usar el siguiente número libre de la carpeta y un nombre descriptivo, por ejemplo `002-feature-extension.md`; no reutilizar números ni nombres existentes. Los identificadores de tareas son propios de cada plan; al citarlos desde fuera, anteponer el plan.
- Encabezar el plan con la especificación y los requerimientos o criterios que lo fundamentan, por identificador y sin copiarlos, y con su estado: **borrador**, **aprobado**, **en ejecución**, **bloqueado**, **completado** o **cancelado**. El estado del plan es distinto del de sus tareas y de la aprobación o verificación de los criterios. Un plan aprobado, en ejecución o bloqueado está activo; uno completado o cancelado es un registro histórico.
- No modificar ni ampliar planes históricos para cubrir trabajo nuevo: crear otro plan y referenciar el anterior si aporta contexto. No eliminar documentación histórica; Git conserva versiones anteriores. Consultar planes históricos solo cuando expliquen una decisión o restricción vigente.
- No duplicar en el plan contenido de la especificación ni de la arquitectura; referenciarlo. Adaptar la extensión del plan a la complejidad y riesgo del cambio.

## Elaboración

1. Recuperar arquitectura, convenciones, contratos y restricciones pertinentes mediante búsquedas dirigidas. Identificar componentes afectados y mecanismos reutilizables, fundamentados en archivos y símbolos cuando existan.
2. Proponer una solución técnica coherente con el alcance. Explicar alternativas solo cuando impliquen una decisión relevante; distinguir decisiones aprobadas de propuestas pendientes.
3. Descomponer el trabajo en tareas acotadas y verificables con identificadores estables, por ejemplo `T-001`. Para cada tarea indicar resultado esperado, componentes afectados, requerimientos y criterios relacionados, dependencias y comprobación de finalización. No renumerar ni reutilizar identificadores retirados.
4. Establecer el orden de ejecución, riesgos, bloqueos y mitigaciones. Explicitar tareas habilitadas y tareas que dependen de aprobación o información faltante.
5. Cuando ayude a detectar regresiones, definir una línea base a capturar antes de cambiar código: versión, entorno, comandos y resultados relevantes. Reutilizar evidencia vigente y señalar diferencias que impidan compararla; no inventar resultados ni ejecutar la captura en esta etapa.
6. Definir verificaciones incrementales y finales según los mecanismos disponibles, incluidos umbrales documentados y validaciones manuales pertinentes. No presuponer CI, cobertura ni pruebas automatizadas.
7. Establecer criterios de finalización del alcance y preservar los estados de seguimiento existentes; si no los hay, usar pendiente, en curso, bloqueada o completada para tareas. Registrar explícitamente las tareas implementadas que dependen de verificaciones posteriores, indicando cuáles faltan; no marcarlas completadas si esas verificaciones forman parte de sus condiciones de finalización. Separar progreso, aprobación del plan y verificación de criterios; una tarea completada no demuestra por sí sola que un criterio se cumple.

## Entrega y cierre

Presentar un plan consolidado con solución propuesta, tareas y trazabilidad, orden, riesgos, verificaciones y condiciones de finalización. Integrar estos elementos en una lista breve para cambios simples.

Solicitar aprobación del plan si aún falta, precisando decisiones pendientes. La autorización para guardar no implica aprobación del contenido ni permiso para implementarlo. Crear el plan, o actualizar un plan en borrador, solo con autorización, en la ubicación indicada o según la convención del repositorio; aclararla si es ambigua. Registrarlo como borrador hasta su aprobación explícita. Conservar identificadores y estados previos.

Entregar el resultado sin avanzar automáticamente a Implementation ni a otra etapa; respetar autorizaciones ya otorgadas.
