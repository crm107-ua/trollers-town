# Trabajar en Trollers Town

El equipo utiliza tareas pequeñas con un resultado verificable. Una persona o agente se hace responsable de integrar cada cambio. La misma forma de trabajo sirve para una sesión local y para una propuesta en GitHub.

## 1. Definir el cambio

Abre una incidencia con el resultado esperado, la situación de partida y el criterio que permitirá cerrarla. Para reproducir un fallo indica plataforma, escena, semilla, personaje, cámara y los pasos mínimos. Elige un área en [la arquitectura](docs/ARQUITECTURA.md) y revisa el [estado compartido](docs/CONTINUIDAD.md).

Por ejemplo, una incidencia sobre el relevo con carga se puede cerrar si, al cambiar de personaje en la Tartana, la bolsa sigue en la mochila, los vasos quedan en la mano y el reloj conserva la hora. La prueba A19 ya comprueba esa situación.

## 2. Aislar el trabajo

Parte de un árbol limpio y de una rama actualizada. Sustituye el nombre de ejemplo por el de tu tarea.

```sh
git status -sb
git fetch origin
git switch -c fix/relevo-con-carga origin/main
python3 scripts/setup.py
```

Usa `feat/`, `fix/`, `docs/`, `art/` o `test/` según el propósito. Para trabajo simultáneo usa clones independientes o `git worktree` con una rama por tarea. Cada editor necesita su propia carpeta de proyecto y su propia caché.

En tareas con varias personas o agentes, anota en la incidencia quién cambia cada archivo. Coordina los contratos entre módulos antes de empezar. Reserva un único responsable para cada escena, prefab o recurso binario compartido. Si dos tareas necesitan el mismo recurso, integra primero la que modifica la fuente y después vuelve a generar el recurso en una sola copia.

## 3. Implementar y comprobar

| Tipo de cambio | Comprobación mínima útil |
| --- | --- |
| Documentación o estructura | Revisa enlaces y rutas con `python3 scripts/check.py`. Añade primero los archivos nuevos al índice. |
| Economía, reloj, cartas o guardado | Añade o ajusta un caso en RulesTests y ejecuta las reglas. Trabaja con perfiles temporales. |
| Encargos, objetos o enemigos | Recorre el caso en Play y pasa la prueba de recorrido completo. |
| Personajes o cámara | Ejecuta A19 y verifica un relevo en primera y tercera persona. Adjunta la captura pertinente. |
| Ciudad o navegación | Comprueba calles y servicios, un encargo con carga y las tres vistas del móvil. |
| Publicación de binarios | Revisa arquitecturas, firma si procede, hashes y arranque real. Sigue [la guía de paquetes](Builds/README.md). |

Consulta los comandos y resultados esperados en [Pruebas](docs/PRUEBAS.md). Si una prueba falla, conserva la primera causa reproducible y evita mezclar el arreglo con otros cambios.

## 4. Revisar y compartir

- Revisa el diff de código, las escenas y los metadatos. Selecciona solo los archivos de la tarea con `git add`. Para recursos grandes revisa `git lfs status`. Garantiza que los binarios nuevos tienen la regla LFS antes de su primer commit.
- Comprueba `git diff --cached --stat` y usa un mensaje breve que explique el efecto, por ejemplo `fix(carga): conserva el portavasos al cambiar de cámara`.
- Envía la rama y abre una propuesta de cambio con la plantilla de GitHub. Vincula la incidencia, indica cómo probar el cambio y especifica qué queda sin verificar. La integración continua comprueba la estructura. Los resultados de Unity y de los equipos de destino se documentan aparte.
- Durante la revisión, comprueba compatibilidad de guardados, referencias de escena, permisos sobre el material nuevo y riesgos de regresión. Integra cuando se cumplan los criterios de aceptación y el equipo haya revisado los resultados.

## 5. Cerrar y entregar el relevo

Actualiza el manual si cambiaron controles o reglas, el mapa técnico si cambiaron responsabilidades y el estado si hay un hito. Para una entrega, etiqueta el commit verificado y conserva las sumas SHA-256 con los ZIP correspondientes. El siguiente colaborador debe poder arrancar, repetir la prueba y localizar la decisión sin necesitar el historial del chat.
