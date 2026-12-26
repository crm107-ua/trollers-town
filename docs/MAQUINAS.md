# Máquinas de Ibi · kit para el mapa

Si recibes el ZIP, usa la versión de Trollers Town con las fases 4A–4C de Provisiones. Copia la carpeta `Assets` dentro del proyecto Unity conservando todos los .meta. El ZIP incluye únicamente el kit y la documentación, sin escenas ni ajustes del proyecto.

En Unity, abre `Assets/Trollers/Vending` y filtra por `t:Prefab`. Elige **un conjunto o sus módulos por separado**. No hay colocación automática. Los cinco puntos son referencias aportadas por el grupo en WGS84. Las medidas y los surtidos son propuestas para el juego.

![Conjuntos por orden de la tabla y máquina mixta suelta](Maquinas.png)

| Referencia | Prefab | Pin de referencia | Composición | Ancho aprox. |
|---|---|---|---|---|
| Pica Pica | PicaPica | [38.6269000, -0.5763405](https://maps.google.com/?q=38.6269000,-0.5763405) | Aperitivos, mixta y bebidas. Franja naranja según el [modelo de la cadena](https://picapica24h.com/tienda-vending-24-horas/). Distribución estimada. | 3,32 m |
| Arriba de Vodafone | DiaYNoche | [38.6231944, -0.5783889](https://maps.google.com/?q=38.6231944,-0.5783889) | Mixta y bebidas bajo toldo rojo. Sol, luna y cartel amarillo de las fotos 1 y 2. | 2,38 m |
| Mil Sabores | MilSabores | [38.623515, -0.575532](https://maps.google.com/?q=38.623515,-0.575532) | Dos máquinas blancas, toldo granate y panel lateral según fotos 3 y 4. | 2,68 m |
| Carnicería | Carniceria | [38.6217222, -0.5781111](https://maps.google.com/?q=38.6217222,-0.5781111) | Hueco naranja de la foto 5. El interior está tapado. Bebidas es una opción sustituible. | 1,32 m |
| Polígono | Poligono | [38.6158333, -0.5858889](https://maps.google.com/?q=38.6158333,-0.5858889) | Tres máquinas oscuras bajo banda azul y una de agua exterior a la derecha según foto 6. | 4,43 m |

## Colocación manual

1. Arrastra el prefab a la zona de trabajo. Usa **Pivot / Local**, escala 1 y rotación solo en Y. El pivote está a ras de suelo en el centro de la línea de venta principal. **El frente mira hacia −Z local**. El armario ocupa unos 0,83 m hacia +Z. Deja 1,5 m libres delante y verifica que el muro no tape el frontal.
2. Reserva hasta 3,27 m de altura con toldo y 2,79 m sin él. Los toldos sobresalen 1,15 m hacia la calle. En Poligono la máquina de agua se adelanta 34 cm. Ajusta la altura al pavimento en las cuestas.
3. Cada conjunto contiene prefabs anidados. Para cambiar el surtido, selecciona una máquina hija y edita **Stock** como modificación local. Para una fachada ya modelada usa directamente Mixta, Bebidas, Aperitivos o Agua. Cada módulo mide 0,98 × 2,05 × 0,86 m.
4. **Vodafone ya tiene dos máquinas del encargo** en `Stalls.Vending`. Antes de integrar esta variante, coordina la sustitución visual con quien gestiona el mapa. Evita duplicar sólidos, mover los puntos de interacción o tapar el paso central. Prueba la entrega y los atascos del encargo.
5. Comprueba desde ambas cámaras el acceso, las colisiones laterales y el paso peatonal. Los puntos GPS solo identifican la zona. La orientación final requiere comprobar la fachada.

## Integración de la venta

Los armarios incluyen `TT.VendingMachine` y un BoxCollider. No hay búsquedas globales, Update ni controles nuevos. El controlador de interacción deberá comprobar distancia, línea de visión, lado frontal y prioridad de los encargos antes de abrir la selección. Usa el collider de la máquina, no el del marco.

- `Front` devuelve el punto de atención en coordenadas mundiales. `Count` y `Offer(i)` exponen los productos y precios de Provisiones.
- Llama una vez a `TryBuy(night, i, out mensaje)` al confirmar. Ya descuenta el precio y entrega el producto en el bolsillo. Conserva la reserva para encargos, el límite de capacidad y la cantimplora única. Agua vende la cantimplora si falta. Las fuentes y la sede conservan la recarga.
- El surtido de cada máquina es editable. Los locales no tienen menú de compra activo hasta integrarlos con el controlador. Los envases, el consumo y los efectos los gestiona Provisiones.

Cada máquina tiene 86 triángulos. Los conjuntos completos tienen entre 160 y 418. Comparten material URP y un atlas de 1024 × 1024 con mipmaps. Mantén juntos los archivos y sus .meta. El kit está fuera de Resources, sin referencias desde la escena.
