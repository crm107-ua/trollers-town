# Vehículos conducibles

La flota de Les Hortes se genera desde `LesHortes.Equipamiento()` y se
instancia como entidades dinámicas en `Runtime/Vehicles.cs`. El bake ya no
renderiza los 45 coches decorativos ni crea sus `BoxCollider` estáticos. Cada
vehículo dinámico tiene un `Rigidbody` cinemático, collider de chasis, cuatro
ruedas, pintura URP Lit metálica, cristales, cromados, pilotos emisivos y luces
delanteras que sólo se activan en el vehículo ocupado.

## Controles

- `W` / `S` aceleran y hacen marcha atrás.
- `A` / `D` giran, `Espacio` frena, `G` sube o baja y `R` cambia de emisora.
- En touch, el joystick conserva el movimiento proporcional. Los botones
  `ARMA` y `REC` pasan a mostrar `BAJAR` y `RADIO` mientras se conduce.
- Dos acompañantes visuales se crean bajo demanda y permanecen parentados a
  sus asientos durante todo el desplazamiento. Al bajar se ocultan sin dejar
  objetos sueltos en el mapa.

El jugador se mantiene sincronizado con el asiento y la cámara reutiliza el
rig de `Friday`. El suelo se consulta en cada paso con `Town.Ground`, se limita
la inclinación y existe una posición segura para impedir que el vehículo caiga
fuera del terreno.

## Multijugador

El protocolo de sala añade el campo booleano `Vehicle` al comando y al estado.
El servidor concede un presupuesto de movimiento de vehículo, conserva los
límites del término y mantiene las colisiones. Los clientes representan a un
jugador remoto montado con el mismo modelo dinámico y ocultan su figura a pie.
El audio no se replica por red, sólo el estado de ocupación.

## Radio

`VehicleRadio` crea tres loops PCM originales de bajo bitrate y los comparte
entre todos los coches. Las emisoras se llaman `Radio Palla`, `Ibi FM` y `Noche
Levante`. No se incrustan streams comerciales ni música de terceros. Un stream
externo requeriría autorización, CORS y un reproductor nativo con fallback para
WebGL, por lo que la build funciona sin red y sin dejar una fuente de audio por
coche.

## Rendimiento y comprobación

Los renderers lejanos se desactivan a 190 metros, los pasajeros se crean sólo
al subir y las emisoras se precargan una sola vez. Ejecutar antes de publicar

```bash
python3 scripts/check.py --ci
python3 scripts/check.py --packages
python3 scripts/unity.py rules
python3 scripts/unity.py web
python3 scripts/unity.py ubuntu
(cd server && go test ./... && go vet ./...)
```

La build Linux se mantiene obligatoriamente en `Builds/Ubuntu/Trollers Town.x86_64`.
