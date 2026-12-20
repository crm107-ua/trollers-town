# Hotel Plata · Plaza de la Palla y Sant Roc

El [hotel](https://www.hotel-plata.com/) y la [ficha de Turisme Comunitat Valenciana](https://www.comunitatvalenciana.com/es/alacant-alicante/ibi/alojamientos/hoteles/plata) sitúan el establecimiento en San Roque 1, Ibi. La [imagen oficial de la recepción](https://www.hotel-plata.com/wp-content/uploads/2025/01/portada.jpg) muestra «Plaza de la Palla Nº 10» en el acceso que da a la plaza. Corresponden a dos lados de la misma esquina.

## Evidencia y alcance

- [Fachada catastral de San Roque 1, 1282023YH1718S](https://ovc.catastro.meh.es/OVCServWeb/OVCWcfLibres/OVCFotoFachada.svc/RecuperarFotoFachadaGet?ReferenciaCatastral=1282023YH1718S). Se distinguen cuatro filas de ventanas sobre una base de doble altura, acristalamiento de esquina, persianas de distinta apertura, una franja clara retranqueada arriba y dos aletas con letras verticales. La malla reproduce esos volúmenes, el contraste del panelado oscuro, la carpintería y los focos.
- [Vista oficial de la entrada](https://www.hotel-plata.com/wp-content/uploads/2025/01/portada.jpg). Se han diferenciado el portón, la entrada principal, la vitrina, la puerta lateral y los módulos iluminados de la visera. El [rótulo del establecimiento](https://www.hotel-plata.com/wp-content/uploads/2025/03/newportada1-768x461.jpg) sirve de referencia para las inscripciones. Las fotografías se consultan como referencia visual. No se distribuyen en las texturas.
- [Fachada catastral de San Roque 3, 1282022YH1718S](https://ovc.catastro.meh.es/OVCServWeb/OVCWcfLibres/OVCFotoFachada.svc/RecuperarFotoFachadaGet?ReferenciaCatastral=1282022YH1718S) y [aparcamiento del hotel](https://www.hotel-plata.com/wp-content/uploads/2025/08/Parking.jpg). La primera muestra el patio abierto, la escalera y el tendido. La segunda permite identificar las hojas cerradas, los tiradores y «Aparcamiento». Se representa el estado cerrado. El patio conserva su colisión preexistente y carece de recorrido interior.
- [Direcciones](https://www.catastro.hacienda.gob.es/INSPIRE/Addresses/03/03079-IBI/A.ES.SDGC.AD.03079.zip) y [edificios de Ibi](https://www.catastro.hacienda.gob.es/INSPIRE/Buildings/03/03079-IBI/A.ES.SDGC.BU.03079.zip) de la Dirección General del Catastro. La tabla describe los extremos **del mapa jugable**, en metros locales X/Z. Las referencias de parcela se emplean para identificar accesos.

| Sólido y paño | Inicio X/Z | Final X/Z | Alcance |
|---|---|---|---|
| 3561 · 7 | −13,11 / 32,81 | −0,29 / 33,49 | Plaza de la Palla |
| 3561 · 6 | −15,11 / 46,89 | −13,11 / 32,81 | Sant Roc |
| 3560 · 5 | −16,44 / 53,36 | −15,40 / 46,90 | Portón contiguo |
| 3560 · 1 | 1,65 / 46,50 | 1,50 / 53,77 | Cierre posterior del sólido bajo |

## Integración y comprobación

[HotelPlata.cs](../Trollers%20Town/Assets/Trollers/Runtime/HotelPlata.cs) emplea los extremos de [IbiCartografia.bytes](../Trollers%20Town/Assets/Trollers/Editor/IbiCartografia.bytes). `EnHotel` retira la carpintería automática de los cuatro paños. `CoronarParking` reconoce los seis vértices superiores del volumen de aparcamiento por X, Z e Y y reduce su altura visual de Y 6,092 a 2,91. El hotel conserva la cubierta del mapa en Y 18,896. `HotelPlata` construye la envolvente y resuelve el encuentro de los dos vuelos por intersección. Cada umbral se apoya en el máximo de tres muestras de `Town.Ground`. Las placas usan las entradas `plata`, `plataH` y `plataP` del atlas.

Para revisar en web, mirar desde la plaza hacia el sur, recorrer la esquina hacia el número 3 y comprobar la lectura de las dos aletas desde el lado norte. Revisar de noche los cristales, la visera y la ausencia de huecos luminosos superpuestos. Si cambia la cartografía, volver a comparar los extremos y las alturas antes de activar la sustitución.

Las medidas de los huecos, vuelos, focos, perfiles, paneles y la nueva altura del portón se han estimado a partir de las fotos. Quedan sin medición la cara este del patio, la distribución completa del costado, textos secundarios, árboles y mobiliario. El cierre posterior simplifica la continuidad del sólido y evita que aparezcan ventanas suspendidas. No se ha certificado una equivalencia 1:1 ni se ha modificado la colisión del servidor.

En **Paseo libre** las paradas 15 y 16 de **J** miran a la plaza y a la calle lateral. El vidrio delantero deja ver un vestíbulo escénico con mostrador y luminarias. Su interior y la distribución del mobiliario son interpretaciones y el edificio sigue cerrado al jugador.
