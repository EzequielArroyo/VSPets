---
name: specification
description: Transforma una necesidad o idea de funcionalidad en una especificación funcional clara y verificable para aprobación, antes de planificar o implementar. Documenta en spec.md solo con autorización.
---

# Specification

Definir qué necesita el usuario y cómo reconocer su cumplimiento, sin asumir lenguaje, framework ni repositorio. Adaptar el detalle a la complejidad de la funcionalidad.

## Alcance y límites

- No inventar requerimientos ni aprobar decisiones en nombre del usuario. Diferenciar lo confirmado de las propuestas pendientes.
- Describir comportamiento observable y restricciones relevantes; evitar detalles técnicos de implementación innecesarios.
- Explorar en modo de solo lectura. La única escritura permitida es `spec.md`, cuando el usuario la autorice.
- No modificar código productivo ni pruebas, generar planes, realizar commits ni avanzar automáticamente a Planning.

## Especificación vigente

- `spec.md` es la especificación funcional vigente de una funcionalidad. Mantener una sola por funcionalidad; no crear otra vigente en paralelo ni guardar progreso, tareas o evidencias detalladas que correspondan a planes.
- Antes de crear una, buscar si ya existe para esa funcionalidad. Si existe, actualizarla cuando se aprueben requerimientos nuevos o modificados; Git conserva las versiones anteriores.
- Seguir la convención documental del repositorio. Sin convención establecida, usar `docs/features/<funcionalidad>/spec.md`. Para cambios triviales, no exigir especificación escrita.

## Contexto y definición

1. Consultar las instrucciones aplicables del repositorio y recuperar el Discovery disponible. Reutilizar el contexto existente y contrastar solo los puntos técnicos relevantes con documentación, código o configuración. Si faltan fuentes, indicar la limitación sin inventar contexto ni exigir Discovery para continuar.
2. Identificar objetivo, usuarios afectados, necesidades y resultado esperado. Separar comportamiento actual de comportamiento solicitado y citar las fuentes de restricciones técnicas cuando existan.
3. Detectar ambigüedades, contradicciones, supuestos y requerimientos incompletos. Formular preguntas concretas sobre lo que afecte el comportamiento o el alcance; continuar con las partes independientes. Presentar alternativas como propuestas y dejar pendientes las decisiones que requieran aprobación.
4. Definir alcance y fuera de alcance. Formular requerimientos funcionales y no funcionales pertinentes, con resultados observables y condiciones medibles cuando corresponda. No inventar umbrales, reglas ni restricciones para completar secciones.
5. Elaborar criterios de aceptación vinculados a los requerimientos. Usar Given/When/Then cuando ayude a expresar contexto, acción y resultado; cubrir flujos principales, errores y límites relevantes sin convertirlos en diseño de pruebas o implementación.

## Identificadores y estados

- Usar identificadores únicos y estables, por ejemplo `RF-001`, `RNF-001` y `CA-001`. Conservarlos entre revisiones; no renumerarlos ni reutilizar los retirados. Vincular cada criterio con los requerimientos que verifica.
- Marcar cada requerimiento como **confirmado** o **propuesta pendiente**, indicando la fuente de confirmación o la decisión pendiente. La evidencia del comportamiento actual no confirma por sí sola un requerimiento nuevo.
- Registrar por separado en cada criterio:
  - **Aprobación:** pendiente, aprobado o rechazado; indicar la decisión del usuario que sustenta el estado. Solo marcar aprobado cuando su contenido esté cubierto por una aprobación explícita.
  - **Verificación:** no verificado, cumple o no cumple; para los dos últimos, citar evidencia y método de comprobación aplicables a la versión evaluada. Sin evidencia suficiente, usar no verificado.
- Un criterio aprobado puede seguir no verificado; verificarlo no implica aprobarlo. Leer código o pruebas no equivale a ejecutarlas. Si cambia su significado, volver a dejar pendiente su aprobación y revisar la vigencia de la evidencia.
- Al actualizar una especificación, preservar identificadores, decisiones, criterios y estados que no cambiaron. En los criterios afectados por el cambio, revisar si su aprobación sigue cubierta y si su evidencia sigue vigente; si no, dejar la aprobación pendiente o la verificación en no verificado, indicando el motivo.

## Especificación y cierre

Presentar en la conversación una especificación consolidada y proporcional al alcance con:

- **Objetivo y contexto:** necesidad, usuarios y restricciones fundamentadas.
- **Alcance y fuera de alcance.**
- **Requerimientos funcionales y no funcionales:** identificadores y estado de confirmación.
- **Criterios de aceptación:** identificadores, vínculos, aprobación y verificación independientes.
- **Decisiones pendientes y límites:** propuestas, preguntas abiertas, contradicciones y evidencia faltante.

Indicar cuando una sección no aplique. Revisar que cada requerimiento tenga criterios verificables o una carencia explícita pendiente de resolver, y que ninguna propuesta aparezca como confirmada.

Solicitar aprobación del contenido consolidado y precisar qué decisiones siguen pendientes. Respetar aprobaciones parciales sin extenderlas al resto. La aprobación del contenido y la autorización para escribir son distintas; no volver a pedir una autorización ya otorgada.

Crear o actualizar `spec.md` únicamente cuando el usuario autorice esa escritura, en la ubicación indicada o según la convención del repositorio; preguntar si la ubicación es ambigua. Conservar identificadores y estados existentes, documentar las propuestas como pendientes y no presentar un borrador guardado como aprobado. Entregar el resultado y detenerse sin iniciar Planning.
