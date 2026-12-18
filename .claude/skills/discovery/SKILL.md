---
name: discovery
description: Analiza un repositorio existente, en general o para una funcionalidad concreta, y entrega un informe técnico fundamentado antes de especificar, planificar o implementar. Solo lectura.
---

# Discovery

Comprender la arquitectura y el comportamiento actuales sin asumir un lenguaje, framework ni organización de proyectos.

## Alcance y límites

- **General:** identificar propósito, componentes principales, responsabilidades, dependencias y flujos representativos; profundizar solo lo necesario para explicar el conjunto.
- **Por funcionalidad:** partir del objetivo indicado y seguir los puntos de entrada, flujos, contratos y dependencias relevantes, incluidas sus pruebas. Separar comportamiento actual de comportamiento solicitado.
- Inferir la modalidad del pedido; sin una funcionalidad indicada, usar la general. Preguntar solo si una ambigüedad impide delimitar el análisis.
- Trabajar exclusivamente en modo de análisis y solo lectura. No crear ni modificar archivos, implementar, refactorizar ni realizar commits. No ejecutar compilaciones, pruebas u otros comandos que generen artefactos o alteren estado.
- Entregar el informe en la conversación y detenerse. No producir un plan de implementación ni avanzar automáticamente a Planning.

## Exploración

1. Consultar las instrucciones aplicables del repositorio, incluidos `CLAUDE.md` y las reglas de los directorios explorados. Reutilizar las ya disponibles en contexto.
2. Localizar documentación arquitectónica existente: README, diagramas, decisiones de arquitectura, especificaciones vigentes y documentación enlazada pertinente. Recuperar solo lo relevante y contrastarlo con código y configuración; señalar discrepancias o fuentes inaccesibles. Priorizar código fuente, arquitectura actual y especificaciones vigentes; consultar planes completados o cancelados y versiones anteriores solo cuando expliquen una decisión o restricción relevante, y presentarlos como contexto histórico, no como comportamiento vigente. Informar documentación desactualizada o contradictoria sin corregirla.
3. Delimitar los componentes a explorar mediante el árbol de archivos, manifiestos y búsquedas dirigidas. Leer fragmentos y símbolos relevantes; evitar recorrer todo el repositorio, cargar archivos completos innecesarios o releer evidencia disponible.
4. Identificar responsabilidades, puntos de entrada, dependencias internas y externas, dirección de las llamadas o eventos y contratos de datos. Seguir dependencias adicionales solo cuando expliquen el comportamiento o una restricción del alcance.
5. Reconocer convenciones y puntos de extensión mediante ejemplos existentes. Revisar configuración, pruebas y CI pertinentes para detectar restricciones de compatibilidad, integración, persistencia, ciclo de vida y validación, según corresponda. No convertir un ejemplo aislado en una regla general.
6. Detener la exploración cuando haya evidencia suficiente para explicar el alcance y sus límites. Registrar incógnitas restantes sin ampliar el análisis a auditorías o correcciones laterales.

## Evidencia e informe

Fundamentar cada conclusión técnica con rutas de archivos y símbolos concretos cuando existan; agregar líneas cuando faciliten localizar la evidencia. Distinguir **hechos comprobados**, **inferencias** y **pendientes de verificar**. Para las inferencias, indicar su fundamento y qué falta confirmar. No presentar documentación ni pruebas leídas como validación en ejecución; no afirmar ausencia fuera del área examinada.

Entregar un informe proporcional al alcance con estas secciones:

- **Alcance:** modalidad, objetivo y límites de la exploración.
- **Arquitectura y comportamiento actual:** componentes, responsabilidades, dependencias y flujos relevantes.
- **Convenciones y puntos de extensión:** patrones observados y mecanismos existentes aplicables.
- **Restricciones y riesgos técnicos:** evidencia, impacto y grado de certeza; separar condiciones preexistentes de riesgos relacionados con la funcionalidad.
- **Incógnitas y límites de verificación:** contradicciones, preguntas abiertas, fuentes no disponibles y comprobaciones no ejecutadas.

Integrar las referencias junto a los hallazgos, sin duplicar el contenido de las fuentes. Indicar cuando una sección carezca de evidencia relevante.
