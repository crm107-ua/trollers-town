# Senderos de Santa Lucía y Sant Miquel

[SenderosIbi.cs](../Trollers%20Town/Assets/Trollers/Runtime/SenderosIbi.cs) contiene dos caminos desde el pueblo, una pista que llega a la escalinata de Santa Lucía y los encuentros con los atrios. Se orientan desde el pie de la ladera hacia cada ermita. **Las cotas IGN se expresan sobre el nivel del mar.** La altura Y del juego es local, con una transición hacia el terreno anterior en la base de cada ladera.

| Itinerario | Longitud del eje | Cotas IGN | Alturas Y del juego | Inclinación máxima de la cara bajo el eje |
| --- | ---: | ---: | ---: | ---: |
| Escaleras y acceso a Santa Lucía | 175,167 m | 770,51 → 812,00 m | 30,641 → 72,185 m | 37,15° |
| Pista lateral de Santa Lucía hasta la unión | 132,334 m | 785,60 → 805,54 m | 38,043 → 64,215 m | 36,72° |
| Camí de Sant Miquel y acceso al pórtico | 482,207 m | 739,47 → 788,65 m | −7,136 → 48,791 m | 42,42° |

El ángulo máximo es una estimación de la inclinación del terreno en cualquier dirección al muestrear el eje cada 10 cm. Puede superar la pendiente de marcha en la dirección del camino. Las longitudes se miden en planta.

## Trazado y referencias

Los ejes proceden de [© colaboradores de OpenStreetMap](https://www.openstreetmap.org/copyright), disponibles bajo ODbL. La adaptación usa X positivo al este, Z positivo al sur y coordenadas locales redondeadas al milímetro. La unidad de almacenamiento no representa la precisión geográfica.

- **Santa Lucía.** El recorrido comienza en la escalera de [la primera serie de giros](https://www.openstreetmap.org/way/167794276), continúa con [el tramo entre la ladera y la pista](https://www.openstreetmap.org/way/167794274) y termina sobre [la vía de acceso](https://www.openstreetmap.org/way/167794273). La parte restante de esta vía se dibuja como ramal continuo hasta la unión en X 234,759 y Z −404,343. El [acceso descrito por Turismo Ibi](https://turismoibi.net/visitar/ermita-de-santa-lucia/) y la [vista catastral](https://ovc.catastro.meh.es/OVCServWeb/OVCWcfLibres/OVCFotoFachada.svc/RecuperarFotoFachadaGet?ReferenciaCatastral=1386054YH1718N) orientan la interpretación del firme cálido, la piedra irregular, los pilares encalados y las barandas blancas. El acceso termina frente a la primera huella del atrio en X 222,70 y Z −420,12. Se desplazó el extremo unos 77 cm hacia el sur para no invadir la colisión del edificio 3884. Queda una distancia en planta de 0,416 m desde el borde del sendero hasta la antigua planta.
- **Sant Miquel.** Desde el [camino de subida](https://www.openstreetmap.org/way/556461073) se usan los últimos cuatro nodos de [la pista de enlace](https://www.openstreetmap.org/way/556460620), [la escalinata](https://www.openstreetmap.org/way/1298838743) y [el camino superior](https://www.openstreetmap.org/way/782691348). En los índices 21 a 25 de la polilínea del juego se ha apartado el trazado de la esquina de la parcela 1760. El borde queda al menos a 0,662 m de su contorno. El acceso final llega a X −633,92 y Z −154,61. El [boletín municipal, página 22](https://ibi.es/wp-content/uploads/2024/07/masibi4.pdf#page=22) documenta trabajos en la escalera y la instalación de barandillas. La [imagen de Turismo Ibi](https://turismoibi.net/wp-content/uploads/2020/12/ibi-234.jpg) y la [vista del Catastro](https://ovc.catastro.meh.es/OVCServWeb/OVCWcfLibres/OVCFotoFachada.svc/RecuperarFotoFachadaGet?ReferenciaCatastral=0482502YH1708S) respaldan la diferencia de acabados entre fachada y acceso.

## Geometría jugable

[CotaCasco.cs](../Trollers%20Town/Assets/Trollers/Runtime/CotaCasco.cs) mezcla el [MDT05 del IGN](https://servicios.idee.es/wcs-inspire/mdt?SERVICE=WCS&VERSION=2.0.1&REQUEST=GetCapabilities) con el relieve horneado. Santa Lucía tiene un núcleo de 18 m de radio con transición hasta los 68 m. En Sant Miquel son 21 m y 108 m. En ambos casos la malla de representación es de 4 m y el MDT de origen tiene paso de 5 m. No resuelve escalones, muros ni descansillos individuales.

El firme se recorta contra las celdas y las diagonales de esa malla. La elevación de cada peldaño se limita a 67 mm sobre una base de 24 mm. Así se conserva la colisión continua de la ladera y se limita a 91 mm el suplemento visual de los vértices. Cuando el desnivel local supera ese margen, las huellas siguen parte de la inclinación. El número de peldaños y descansillos, las barandillas y las anchuras son decisiones de modelado pendientes de medición. Los anchos de trabajo son 1,56 m en Santa Lucía, 2,10 m en la pista y 1,64 m en Sant Miquel. Los pasamanos pertenecen a la malla de detalle y carecen de colisión propia.

## Prueba y puntos de observación

Ejecuta `python3 -B verificar_senderos.py` desde [Tools/Cartografia](../Trollers%20Town/Tools/Cartografia). El ensayo lee los puntos del código, comprueba los encuentros de borde, calcula las pendientes a partir del terreno y verifica la distancia a 1760 y 3884. Compara los ángulos con el límite del controlador de personaje. No ejecuta Unity ni comprueba árboles, objetos dinámicos o el paso de un jugador conectado.

| Vista | X | Z | Rumbo Y de Unity |
| --- | ---: | ---: | ---: |
| Santa Lucía, pie | 250,10 | −329,94 | 162,0° |
| Santa Lucía, mitad | 241,23 | −383,20 | −163,0° |
| Sant Miquel, pie | −448,93 | −145,24 | −143,2° |
| Sant Miquel, mitad | −660,99 | −96,82 | −66,2° |

En una prueba web recorre cada ruta en ambos sentidos, entra por el ramal, atraviesa las curvas a pie y corriendo y revisa los accesos a los porches. Hay que comprobar el contacto de los pies con las huellas, la cámara en los giros y que ningún obstáculo heredado interrumpa la marcha.

### Prueba del controlador en Unity

[AccesosIbiQA.cs](../Trollers%20Town/Assets/Trollers/Editor/AccesosIbiQA.cs) se ejecuta en una **copia aislada** de la carpeta de proyecto con la versión de [ProjectVersion.txt](../Trollers%20Town/ProjectSettings/ProjectVersion.txt). El método abre una escena vacía en memoria y carga el prefab real de Ibi. No guarda cambios en el prefab ni genera una compilación del juego.

```sh
"$UNITY_EDITOR" -batchmode -quit -nographics \
  -projectPath "$COPIA_UNITY" \
  -executeMethod TT.AccesosIbiQA.Run \
  -logFile "$PWD/accesos-ibi.log"
```

El ensayo simula la cápsula del personaje a 60 Hz en ambos sentidos, caminando y corriendo, con inercia, gravedad y límite de pendiente del juego. En las pasadas rápidas frena a velocidad de marcha antes de los giros mayores de 55°. Recorre los tres itinerarios, comprueba el paso junto a la parcela 1760, extrae el tablero y la reja del modelo y acerca la cápsula hasta las dos puertas cerradas. Para aprobar, el proceso debe devolver 0 y el registro debe contener `[AccesosIbiQA] APTO`.

El ensayo detectó que en la puerta de Santa Lucía el último peldaño tapaba hasta 97,4 cm de la parte inferior del personaje. La rampa de colisión `AlinearAccesoLucia` ocupa el ancho libre de la portada y acompaña los cinco escalones finales. Se monta en la capa 8 después de ajustar las cotas. No tiene renderizador y no entra en la exportación de paredes de la capa 0. Su huella excluye los dos puntos que usa la ermita para calcular la altura de los escalones. La prueba falla si el firme del atrio llega a cubrir más de 14,5 cm de la cápsula en cualquiera de las puertas.

La prueba no representa el control manual ni el comportamiento de otros jugadores. Bajando a máxima velocidad sin frenar al aproximarse a las curvas de Santa Lucía se midió un desvío de hasta 1,41 m. La inercia puede llevar al jugador fuera del firme en las lazadas.
