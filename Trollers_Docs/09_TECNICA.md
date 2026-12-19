# 09 · Arquitectura propuesta

Godot 4 estable y GDScript tipado. Registrar la versión exacta probada en el README del futuro juego. Si ya hay un proyecto funcional, inspeccionarlo antes de decidir cambios. Mantener la documentación separada del código. No hace falta un servicio externo.

## Árbol recomendado
    project.godot
    src/
      core/          RunState, NightClock, ProfileStore, RewardService
      world/         District, HomeBase, DeliveryZone, RecoveryPoint
      actors/        Player, InteractionRay, CarryController
      care/          NeedsState, Backpack, RestPoint
      missions/      MissionDirector, ObjectiveTracker
      horror/        ThreatDirector, Double, Duck, NoiseBus
      rules/         DecreeDirector, ModifierStack
      ui/            HUD, Phone, RewardPanel, Results
    data/            missions, items, ministers, upgrades, decrees
    assets/          models, textures, audio
    tests/           simulaciones de reglas y escenas de prueba

## Responsabilidades
RunState es la autoridad de la partida. NightClock entrega minutos transcurridos desde las 20:00 en el intervalo 0–660. Al adelantar el reloj, procesar los umbrales cruzados en orden. ProfileStore persiste en user:// con copia de respaldo y escritura temporal. Separar configuración, progreso permanente y estado de noche.

El jugador usa CharacterBody3D. Comprobar escaleras, rampas y bordillos con objetos en mano. Cámara con colisión. Los objetos libres usan RigidBody3D. Centralizar las transiciones libre → sostenido → asegurado → entregado. Un objeto solo puede tener un dueño. Al entregarlo, retirarlo del registro antes de conceder el premio.

## Datos mínimos
| Recurso | Campos |
|---|---|
| MissionDef | id, nombre, peligro, prerrequisito, destino, requisitos, recompensa_euros, puntos |
| ItemDef | id, masa, umbral_rotura, etiqueta, escena |
| MinisterDef | id, nombre, cargo, modificador |
| UpgradeDef | id, peso, condición, efecto, duración |
| DecreeDef | id, duración_min, aviso_s, condición, efecto |
| RunSnapshot | id, semilla, minutos, actor, necesidades, mochila, carga en mano, objetivos, recursos, mejoras, decretos |

Cada pieza física lleva un identificador de instancia además del tipo. Validar identificadores únicos y referencias al cargar. Generar secuencias separadas para misiones, amenazas, decretos y cartas a partir de la semilla. Una misma semilla reproduce elecciones con las mismas acciones. No exigir física idéntica entre equipos.

## Eventos y garantías
- item_state_changed(uid, previous, current) vuelve a comprobar objetivos.
- mission_completed(id) acredita una vez y abre una única selección.
- noise_emitted(position, kind, radius) alimenta al Pato.
- decree_changed(id, active) añade o quita el efecto por identificador.
- run_finished(run_id, reason) bloquea controles y escribe el resultado una vez.

Para cooperativo futuro separar las órdenes de interacción de la simulación. La autoridad validará distancia, propiedad de objetos, tiempo y recompensas. Evitar referencias globales a un único jugador en las misiones. Aplazar sincronización, voz y servidores.

## Herramientas de desarrollo
Selector de semilla, salto de hora, aparición de amenaza, activación de decreto y teletransporte a destino. Ocultar en compilación normal. Registrar en el informe de error semilla, hora, misión, último evento y versión.
