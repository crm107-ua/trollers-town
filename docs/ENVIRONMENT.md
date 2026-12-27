# Environment Manager

`EnvironmentManager` es la fuente única de estado ambiental de Trollers Town.
Se crea automáticamente al arrancar `Friday`, permanece con
`DontDestroyOnLoad` y no necesita un objeto adicional en la escena.

## Estado controlado

- Reloj de 24 horas con `gameMinutesPerRealSecond = 1`, que equivale a una hora de juego por minuto real.
- Presets `Clear`, `Cloudy`, `LightRain`, `Thunderstorm`, `DenseFog`, `GoldenHour`, `ClearNight`, `ColdDawn`, `Calima` y `LightSnow`.
- Transiciones de 30 a 120 segundos, humedad, temperatura, viento, niebla, lluvia, humedad del suelo y partículas.
- Predicción automática según hora, con niebla de madrugada y mayor probabilidad de tormenta por la tarde.
- Estado guardado en `PlayerPrefs` con las claves `tt_environment_minutes`, `tt_environment_weather`, `tt_environment_automatic` y `tt_environment_quality`.
- Eventos públicos `OnWeatherChanged`, `OnTimeChanged`, `OnStormStarted` y `OnQualityChanged` para NPCs, tráfico, vegetación y audio.

## Integración

`Friday` aplica los valores del manager a su skybox, sol, fog, farolas, lluvia y volumen URP. El manager crea un `WindZone`, partículas reutilizables para nieve/calima y audio procedural de viento/trueno. El sistema detecta URP, HDRP o Built-in sin referenciar APIs específicas de HDRP.

Pulsa `F1` durante Play para abrir el panel de depuración. El panel permite cambiar hora, velocidad del tiempo, tormenta, noche, amanecer, despejado y modo automático.

## Hooks de reacción

```csharp
var environment = EnvironmentManager.Instance;
environment.OnWeatherChanged += preset => CambiarEstadoDeLosNPC(preset);
environment.OnTimeChanged += minutes => ActualizarHorarios(minutes);
environment.OnStormStarted += () => EncenderRefugiosYTruenos();
```

Los sistemas de tráfico, NPCs y superficies pueden suscribirse sin crear su propio reloj de clima.
