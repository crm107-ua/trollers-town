# 10 · Plan de producción y aceptación

## Orden de construcción
| Fase | Entrega que se puede probar | Criterio para avanzar |
|---|---|---|
| 0 | Abrir proyecto, escena principal y controles | Arranca sin recursos ausentes |
| 1 | Calle, mochila, banco y fuente | Caminar, beber, descansar, cargar el pedido y volver |
| 2 | Kansas, reloj, puntos y cierre | Cobrar 30 puntos y conservarlos al reiniciar |
| 3 | Vodafone, parque, cartas y personajes | Completar el recorrido entero con los tres ministros |
| 4 | Pato, Suplente, decretos y desfase | Reconocer y contrarrestar cada amenaza |
| 5 | Ambiente, audio, interfaz y exportación | Probar una compilación de Windows fuera del editor |

Usar formas simples durante las fases 0–2. Mantener un registro de avances con archivos cambiados, cómo ejecutar, pruebas reales, limitaciones y próxima tarea. La primera entrega útil es la fase 2. El objetivo completo llega hasta la 5.

## Pruebas de aceptación
| Caso | Acción | Resultado esperado |
|---|---|---|
| A01 | Repetir semilla y decisiones | Mismo pedido, cartas y decretos |
| A02 | Salir del kebab con vaso incorrecto | Aviso, sin dar por completada la misión |
| A03 | Romper un vaso y pedir reposición | Se puede seguir sin dinero |
| A04 | Guardar una cuarta pieza | Tres huecos ocupados y cuarta pieza en mano |
| A05 | Reentrar tres veces en la zona de entrega | Un único premio y una selección |
| A06 | Atascar una máquina y soltar producto | Un cargo de 2 € y una unidad |
| A07 | Parar la música 20 s con 60 s de progreso | Quedan 55 s acumulados |
| A08 | Iluminar al doble durante 2 s | Desaparece sin pérdida de cordura |
| A09 | Acercarse a 1 m del doble | Se pierden 20 de cordura una vez |
| A10 | Romper visión con el Pato y alejarse | Abandona la persecución |
| A11 | Mantener una infracción 45 s | Una sola sanción hasta corregirla |
| A12 | Terminar Austeridad con R3 | Ritmo de sed vuelve a ×0,65 |
| A13 | Regresar con tres proyectos y altavoz sin cartas de puntos | Se cobran 205 puntos una vez |
| A14 | Alcanzar las 07:00 con E2 | Derrota, sin alterar prestigio anterior |
| A15 | Empezar un segundo viernes | Sin amenazas, cartas o efectos heredados |
| A16 | Reiniciar tras cobrar y cargar perfil | Conserva puntos y desbloqueos |
| A17 | Probar a 30 y 60 imágenes/s | Reloj y contador usan tiempo real equivalente |
| A18 | Jugar sin escenas de vehículos | Poder completar y cobrar los tres proyectos a pie |
| A19 | Esperar 10 minutos reales sin correr ni consumir | Hambre 60, sed 70, cansancio 50 y vejiga 35 sin modificadores |
| A20 | Beber en A19 y descansar en banco | Sed inferior a 40, vejiga superior a 50 y cansancio inferior a 25 |
| A21 | Agotar provisiones y efectivo | Fuente, banco y aseo gratuitos siguen accesibles y la sede permite comer |

Automatizar primero reloj, economía, modificadores y cierre. Verificar desplazamiento a pie, legibilidad y persecuciones jugando. Hacer una partida sin atajos por personaje. Medir duración, primer error de carga, frecuencia de vuelta anticipada y causas de muerte. Si los jugadores pasan más tiempo peleándose con la mochila que eligiendo rutas, ajustar la interacción antes de añadir más encargos.

## Material que puede llegar después
Anécdotas aprobadas, fotos de referencia, voces, música propia, nombres definitivos y preferencias de multijugador. Ninguno bloquea el prototipo. No presentar funciones previstas como implementadas.
