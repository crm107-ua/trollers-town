# Residuos e infracciones · El viernes

## Probar sin modificar la ciudad

1. Inicia El viernes y mantén C hasta agotar el bocadillo. Queda el papel en la mano. F lo guarda. Para volver a sacarlo usa I → Bolsillo → Sacar en la mano.
2. Pulsa brevemente el botón izquierdo para soltarlo. Apunta al objeto cerca del suelo y haz clic para recuperarlo. En pantalla táctil usa SOLTAR y COGER.
3. Mantén el botón y suéltalo al nivel de fuerza deseado. El cansancio reduce el alcance y la borrachera afecta a la puntería. Las latas rebotan, el cristal puede romperse y un vaso inclinado al caer derrama el contenido.
4. Consulta Tab → Efectos → Infracciones. Comprueba el saldo antes y después. Los avisos y la sospecha nunca cobran dinero. El historial conserva las últimas 100 acciones de la noche.
5. Con un envase vacío en el bolsillo, en la sede puedes reciclarlo desde Provisiones. La cantimplora se rellena y nunca cuenta como residuo.

## Para quien prepara el mapa

![Vista de los seis modelos en Unity](imagenes/Papeleras.png)

Arrastra los prefabs de `Assets/Trollers/Bins` desde el panel Project antes de iniciar la partida. Deja la raíz activa, a escala 1 y con la base al nivel de la acera. No marques el modelo como estático. Deja sitio libre delante y evita cortar las rutas peatonales. El componente StreetBin ya incluye el tipo y el collider. No hay que registrar coordenadas ni cambiar scripts. Ninguno está colocado en la escena compartida.

| Prefab | Admite |
| --- | --- |
| Urbana, Plaza, General | Cualquier residuo |
| Envases | Latas, vasos, bolsas y papel de aluminio |
| Carton | Caja de pizza y paquete de chicles |
| Vidrio | Botellas |

Para comprobarlo, coloca una instancia en una copia de la escena. En historia acércate a menos de 2,2 m con el residuo en la mano, mira al contenedor y pulsa E o USA. El tipo equivocado conserva el objeto. En Paseo comprueba que la papelera no se ve ni bloquea el paso.

## Límites y continuación

- Máximo de 100 objetos en el suelo y 12 en movimiento. Cuando descansan se desactiva la colisión. Pasados 30 m se conservan los datos y se reutiliza el cuerpo. Regresan al acercarse a 26 m. Los restos de cristal y los charcos tienen cinco representaciones cada uno. Todo se reinicia al terminar la partida.
- Se consideran hasta seis peatones próximos por incidente. Oír un ruido permite reaccionar. Solo ver la acción aumenta la sospecha. Recoger el residuo reduce parte del incremento. Los daños se registran para impactos fuertes contra StreetBin. No hay destrucción de mobiliario.
- StreetRecord ofrece Reported, Cleaned y Noise para sistemas posteriores. ReferenceFine es un dato de diseño. La futura policía tendrá que detener al personaje antes de imponer una multa. No hay deuda por acciones anteriores ni persecución policial.
- Provision.Actions describe guardar, soltar, lanzar, consumir y desechar. Es la base del futuro menú de uso de objetos. La interacción actual mantiene los controles de provisiones.
