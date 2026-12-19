# Relevo de desarrollo · 0.7.0

**Punto de entrada** · Abre `Trollers Town` con Unity 6000.7.1f1 y selecciona **Trollers → Abrir el viernes**. Usa la semilla **2712**. En un equipo nuevo consulta [Montaje](MONTAJE.md). Para continuar con un asistente, empieza por [AGENTS.md](../AGENTS.md).

## Estado que se puede reproducir

| Área | Qué hay | Dónde comprobarlo |
| --- | --- | --- |
| Partida | De 20:00 a 07:00, tres encargos, mejoras, decretos, dos amenazas y cobro único | [Guía de juego](../LEEME.md) y [reglas](../Trollers%20Town/Assets/Trollers/Editor/RulesTests.cs) |
| Personajes | 18 avatares, doble correspondiente, habilidades, vista previa y relevo durante la partida | [Ensayo A19](../Trollers%20Town/Assets/Trollers/Editor/CastCheck.cs) |
| Ibi | 1.141 trazados, 6.171 contornos simplificados y ocho rutas a pie | [Estado del mapa](../ESTADO.md) y [StreetChecks](../Trollers%20Town/Assets/Trollers/Editor/StreetChecks.cs) |
| Entrega | Mac universal, Windows x64 y Windows ARM64 | [Aplicaciones](../Builds/README.md) y [sumas de integridad](../Builds/Paquetes/SHA256SUMS) |

En un clon descargado por HTTPS desde GitHub, el editor completó las 758 comprobaciones de reglas con un perfil temporal. En una segunda copia se generó Windows ARM64 sin errores y se verificó la arquitectura del ejecutable. La ejecución en Windows sigue pendiente. La validación en Play del hito incluyó 108 poses y 18 cambios con carga. Las simulaciones de recorrido largo desactivaron la IA y dirigieron la cámara automáticamente. La guía de [pruebas](PRUEBAS.md) separa estos ensayos de una partida humana.

## Próximas tareas propuestas

Estas prioridades son una propuesta para el equipo. Elige una y registra su alcance antes de implementar.

| Prioridad | Tarea | Evidencia para cerrarla |
| --- | --- | --- |
| 1 | Probar las aplicaciones fuera del Mac de desarrollo | Registrar versión del sistema y arquitectura, abrir los ZIP en Windows x64, Windows ARM64 y Mac Intel, iniciar una partida, cambiar de personaje con carga y regresar al menú. |
| 2 | Jugar una noche completa con IA | Registrar semilla, personaje, hora de cada entrega, amenazas, saldo y cobro. Verificar el recibo tras volver a abrir. |
| 3 | Comparar el casco urbano con referencias autorizadas | Contrastar fachada, posición, desnivel y accesos en la Palla, la iglesia, la Tartana, Reis Catòlics y el Derramador. Repetir StreetChecks y comprobar el portavasos. |
| 4 | Refinar siluetas y movimiento | Comparar perfil y espalda de los 18 avatares con material suficiente. Revisar hombros, agarre, pelo, ropa y apoyos en pendientes a 30 y 60 fps. |
| 5 | Medir rendimiento en el centro y el parque | Registrar resolución, GPU, tiempo de fotograma y memoria con la misma ruta de día y noche. Comparar tras cada optimización. |

El mapa cubre el entorno urbano seleccionado. Existen aproximaciones en fachadas, interiores, mobiliario, servicios y portales de misión. El coche y el cooperativo siguen como propuestas del diseño histórico.

## Plantilla de relevo para la siguiente sesión

```text
Rama y commit
Objetivo y criterio de cierre
Escena, plataforma, semilla, personaje y cámara
Archivos modificados y razón
Pruebas ejecutadas, resultado y evidencia
Riesgo o bloqueo pendiente
Siguiente acción concreta
```

Incluye el relevo en la propuesta de cambio. Reserva esta página para el último estado integrado y las siguientes prioridades.
