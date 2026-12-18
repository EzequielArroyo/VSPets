---
name: code-review
description: Revisa técnicamente cambios de software frente a una base identificada, informa defectos concretos con severidad y emite un dictamen. Solo lectura por defecto; no aplica correcciones.
---

# Code Review

Evaluar los cambios de forma independiente de las conclusiones de su autor, con profundidad proporcional al riesgo, sin asumir lenguaje, framework ni repositorio.

## Alcance y contexto

1. Consultar `CLAUDE.md`, instrucciones aplicables, la especificación vigente, el plan asociado al cambio revisado y las restricciones disponibles. Consultar planes históricos solo cuando aporten contexto relevante. Reutilizar contexto suficiente; no exigir etapas anteriores ni documentación extensa para cambios triviales autorizados.
2. Identificar alcance, versión evaluada y base de comparación. Cuando exista Git, considerar commits, cambios preparados, no preparados y archivos nuevos según el pedido. Si la base es ambigua y afecta las conclusiones, aclararla antes de dictaminar.
3. Preservar decisiones e identificadores existentes y vincular hallazgos con requerimientos o criterios cuando ayude. No reinterpretar propuestas pendientes como obligaciones aprobadas.
4. Trabajar en revisión y solo lectura por defecto. No aplicar correcciones ni ejecutar compilaciones o pruebas que generen artefactos sin autorización para esas comprobaciones. Reutilizar evidencia existente indicando su origen, versión y límites.

## Análisis y hallazgos

Examinar el diff y el contexto necesario de los flujos afectados, contratos, llamadas y pruebas. Evaluar corrección funcional, seguridad, concurrencia, rendimiento, compatibilidad, mantenibilidad, calidad de las pruebas y regresiones según corresponda al cambio.

Informar solo defectos concretos sustentados por evidencia. Explicar el escenario que los activa y su impacto; no presentar preferencias de estilo, posibilidades abstractas ni sospechas sin fundamento como hallazgos. No inventar observaciones para completar categorías.

Comprobar la coherencia del cambio con los requerimientos vigentes y las decisiones aprobadas. Informar documentación contradictoria o desactualizada solo cuando afecte el alcance revisado.

Distinguir defectos introducidos de problemas preexistentes. Registrar estos últimos por separado solo cuando sean relevantes, sin atribuirlos al cambio ni ampliar la revisión a una auditoría general.

Clasificar cada hallazgo:

- **P0:** impacto crítico que exige atención inmediata, demostrado sin depender de supuestos sobre condiciones de uso.
- **P1:** impacto alto; debe corregirse antes de integrar o entregar el cambio.
- **P2:** defecto de impacto moderado que requiere corrección.
- **P3:** defecto de impacto bajo y localizado; no es una preferencia cosmética.

Para cada hallazgo indicar severidad, descripción, archivo y líneas pertinentes, condiciones de reproducción o activación, evidencia, impacto y corrección propuesta sin aplicarla. Distinguir reproducción ejecutada de razonamiento estático y evitar duplicar una misma causa en varios hallazgos.

## Informe y dictamen

Presentar hallazgos ordenados por severidad, problemas preexistentes relevantes y un dictamen sobre el alcance evaluado:

- **Approved:** no se encontraron defectos concretos ni bloqueos de evaluación.
- **Approved with observations:** solo hay hallazgos P3 o limitaciones no bloqueantes, descritos explícitamente.
- **Changes requested:** hay hallazgos P0, P1 o P2, o falta evidencia indispensable para evaluar el cambio. En este último caso, identificar el bloqueo sin inventar un defecto.

Indicar comprobaciones ejecutadas o no ejecutadas, limitaciones y riesgos residuales. La ausencia de hallazgos no demuestra ausencia de defectos ni sustituye verificaciones no realizadas.

El dictamen es una conclusión técnica de revisión: no aprueba requerimientos en nombre del usuario, no cambia estados de aceptación, no cierra planes ni tareas ni autoriza merge o publicación. Entregar el informe sin modificar archivos, realizar commits ni iniciar automáticamente correcciones u otra etapa.
