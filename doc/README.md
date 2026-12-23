# El Último Descenso - GDD definitivo v1.0

Actualización del 02/12/2026 para la entrega preliminar.

## Archivos

- `El_Ultimo_Descenso_GDD_Definitivo.pdf`: PDF listo para adjuntar a la tarea.
- `main.pdf`: copia idéntica con el nombre habitual.
- `main.tex` y `assets/`: fuente editable y recursos para regenerar el documento.
- `TEXTO_ENTREGA_PRELIMINAR.txt`: anotaciones breves para el campo de la tarea, independientes del GDD.

## Alcance de la revisión

El GDD actualiza la versión, la revisión de Unity y el estado del MVP. La revisión de coherencia distingue las funciones implementadas del acabado pendiente y actualiza narrativa, salas, menús, guardado y diagramas. Se conservan el reparto de responsabilidades y el calendario original, identificado como planificación inicial. No se atribuyen fechas reales ni horas de trabajo sin registro.

El GDD no incluye información añadida sobre compilaciones por sistema operativo, enlace al proyecto ni autoría de commits. Tampoco se añaden cifras de pruebas ni estimaciones de horas. Las anotaciones de la tarea mantienen su propio contenido.

## Regenerar el PDF

Ejecutar dos veces `pdflatex -interaction=nonstopmode -halt-on-error main.tex` desde `doc/`, con los paquetes LaTeX necesarios y conservando `assets/`.
