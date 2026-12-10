# Guion del video — PharmacyLogistics

**Duración objetivo:** 15 minutos · **Formato:** grabación de pantalla con voz (y cámara opcional en una esquina)
**Materias:** Estructura de Datos (AED-1026) e Ingeniería de Software (IFE-1015)

## Preparación antes de grabar

- Compilar en **Release** y abrir el programa desde Visual Studio con la solución ya cargada.
- Equipo conectado al cargador, plan de energía de máximo rendimiento, notificaciones desactivadas y sin otras
  aplicaciones abiertas (los benchmarks se graban en vivo).
- Tener abiertos en pestañas: el diagrama `docs/diagramas/fase-7-arquitectura-final.png`, el documento
  `docs/fase-1-ingenieria-informatica.md` (matriz de riesgos y Gantt) y el Explorador de pruebas.
- Narran los dos integrantes. Reparto sugerido: Jesus Giovani Moreno Vazquez (Integrante 1) narra las escenas 1,
  2, 3, 8 y 9 (ingeniería de software y calidad); Leslie Sofía Pérez Romo (Integrante 2) narra las escenas 4, 5, 6
  y 7 (estructuras de datos, demostración y benchmarks).
- Ensayar una vez completo con cronómetro. Si una escena se alarga, recortar las frases marcadas como *(opcional)*.
- Plan de respaldo (riesgo R-16): si algo falla en vivo, usar las capturas de `docs/diagramas/` y continuar.

## Resumen de tiempos

| # | Escena | Inicio | Duración |
|---|---|---|---|
| 1 | Presentación y problema | 0:00 | 0:45 |
| 2 | Ingeniería de software: viabilidad, costo/beneficio, riesgos y Gantt | 0:45 | 2:00 |
| 3 | Requerimientos, casos de uso y arquitectura | 2:45 | 1:30 |
| 4 | Pedidos y despacho: cola de prioridad y pila | 4:15 | 2:15 |
| 5 | Catálogo y búsqueda: tabla hash y ABB | 6:30 | 1:45 |
| 6 | Rutas: grafo y Dijkstra | 8:15 | 2:15 |
| 7 | Ordenamiento y benchmarks | 10:30 | 2:15 |
| 8 | Pruebas y calidad del código | 12:45 | 1:30 |
| 9 | Conclusiones y cierre | 14:15 | 0:45 |
| | **Total** | | **15:00** |

---

## Escena 1 — Presentación y problema (0:00–0:45)

**En pantalla:** portada con el título del proyecto y luego la ventana principal con sus cuatro pestañas.

**Narración:**
"Hola, somos Jesus Giovani Moreno Vazquez y Leslie Sofía Pérez Romo, del [Instituto Tecnológico de ...]. Este es
PharmacyLogistics, nuestro proyecto integrador de Estructura de Datos e Ingeniería de Software. Es un sistema para
una cadena de farmacias que surte a sus sucursales desde fábricas y almacenes: tiene que decidir qué pedido sale primero, en qué vehículo cabe, por qué ruta llega y cómo corregir un
error sin perder el control. Está hecho en C# con .NET 10 y Windows Forms, y todas las estructuras de datos las
programamos desde cero, sin las colecciones de .NET ni LINQ."

---

## Escena 2 — Ingeniería de software: viabilidad, costo/beneficio, riesgos y Gantt (0:45–2:45)

**En pantalla:** `docs/fase-1-ingenieria-informatica.md`: tabla del dictamen (§1.6), indicadores (§2.4), matriz de
riesgos y mapa de calor (§3) y diagrama de Gantt (§4.3).

**Narración:**
"Antes de programar hicimos el estudio de viabilidad. Técnicamente es viable porque usamos herramientas gratuitas; en lo
operativo, el operador solo necesita una capacitación breve; en lo legal es viable como prototipo con datos
ficticios, aunque para usarlo con pacientes reales haría falta una revisión formal.

En lo económico planteamos una cadena hipotética. Todas estas cifras son supuestos: con una inversión de unos 39 mil
pesos y un beneficio neto de 84 mil al año, la inversión se recupera en unos 5.6 meses, y aun si los beneficios
fueran la mitad, se recupera en menos de un año.

Esta es la matriz de riesgos: cada riesgo tiene probabilidad e impacto del 1 al 5, y el producto nos da su nivel.
El más alto fue el retraso por la carga de otras materias. Algunos riesgos sí ocurrieron: Smart App Control bloqueó
la compilación al inicio, y los tiempos de los benchmarks variaron por el procesador. Como estaban previstos, ya
tenía la mitigación. Por último, el Gantt reparte 90 horas en siete fases."

---

## Escena 3 — Requerimientos, casos de uso y arquitectura (2:45–4:15)

**En pantalla:** tabla de requerimientos (§5.2), matriz de trazabilidad (§5.4), diagrama de casos de uso (§6.1) y
después `fase-7-arquitectura-final.png`.

**Narración:**
"Los requerimientos siguen el estándar IEEE 830: 29 funcionales vigentes y 14 no funcionales, cada uno con un criterio de
aceptación que se puede probar. Por ejemplo, el RF-04 dice que P2, P4, P1, P3 es el orden de salida esperado, y ese
valor es literalmente una prueba automática. La matriz de trazabilidad liga cada requerimiento con uno de los 16
casos de uso.

La arquitectura es por capas. Las estructuras de datos son genéricas y no dependen de nada; los algoritmos solo
dependen de ellas; el dominio tiene las entidades, y los servicios tienen la lógica. El formulario está repartido en
un archivo por pestaña, pero es una sola clase: lo que lo mantiene simple es que solo llama a los servicios y
muestra resultados."

---

## Escena 4 — Pedidos y despacho: cola de prioridad y pila (4:15–6:30)

**En pantalla:** pestaña "Pedidos y Despacho" (la cola arranca vacía). Registrar un pedido Express de una
farmacia, importar `datos/pedidos.json` (ver los 6 rechazos), clasificar, despachar, marcar como entregado, ver la
flota (Disponible/En ruta), mostrar la bitácora y deshacer la entrega y el despacho. Después, `fase-3-clases.png` o la prueba de escritorio del heap.

**Narración:**
"Al registrar un pedido entra a un buffer de recepción, que es una cola en orden de llegada. Al clasificar, pasa a
la cola de prioridad. Esta cola es un heap binario guardado en un arreglo: el hijo izquierdo del nodo i está en
2i + 1 y el derecho en 2i + 2, así que no necesitamos referencias. Insertar y extraer cuestan O(log n) porque solo se
recorre una rama del árbol.

La prioridad la decide un comparador: primero Express, luego controlados, refrigerados y estándar; si empatan, sale
el que llegó antes.
Por eso P1 Estándar, P2 Express, P3 Estándar y P4 Express salen como P2, P4, P1, P3.

Cada operación se guarda en una pila enlazada. Cada nodo apunta al de abajo y el tope es el último. Deshacer es
hacer pop y ejecutar la operación inversa: el pedido vuelve a la cola con su prioridad original y el vehículo se
descarga y vuelve a "Disponible"; deshacer un registro devuelve las piezas a sus lotes. Al registrar, cada renglón se
surte por FEFO: primero el lote que caduca antes y nunca uno caducado. Push y pop son O(1), y al hacer pop libero la referencia del nodo para que el recolector de basura lo
pueda eliminar."

---

## Escena 5 — Catálogo y búsqueda: tabla hash y ABB (6:30–8:15)

**En pantalla:** pestaña "Catálogo y Búsqueda": buscar `MED-0001`, ver el listado alfabético, dar de alta y de baja
un medicamento. Después, la prueba de escritorio de la eliminación en el ABB (`fase-4` §4.3).

**Narración:**
"El catálogo tiene dos índices sobre los mismos 55 medicamentos. Para buscar por código usamos una tabla hash con
encadenamiento: nuestra función hash polinomial convierte el código en un número y lo reducimos al tamaño del arreglo. Si
dos claves caen en la misma cubeta, se encadenan en una lista. Cuando el factor de carga pasa de 0.75, el arreglo
crece al doble más uno y redistribuye todas las claves; así las cadenas se mantienen cortas y buscar es O(1) en
promedio.

Para el listado alfabético usamos un árbol binario de búsqueda: a la izquierda los menores y a la derecha los mayores.
El recorrido in-order los da ya ordenados. La eliminación tiene tres casos: una hoja se quita; un nodo con un hijo
se reemplaza por ese hijo; y uno con dos hijos se reemplaza por su sucesor, el menor del subárbol derecho. Con 50,
30, 70, 20, 40, 60, 80, al eliminar 20, 30 y 50, la raíz pasa a ser 60. Inserto los nombres en orden aleatorio
para que el árbol no se degenere en una lista."

---

## Escena 6 — Rutas: grafo y Dijkstra (8:15–10:30)

**En pantalla:** pestaña "Rutas": ruta de `FAB-01` a una farmacia, hoja de ruta, animación de la traza; luego
cerrar todos los tramos de una farmacia para mostrar "sin ruta" y reabrirlos.

**Narración:**
"La red tiene 37 nodos (2 fábricas, 10 almacenes y 25 farmacias de Monterrey, jerarquía Fábrica → Almacén → Farmacia) y la guardamos como un grafo no dirigido con listas de adyacencia: cada nodo tiene una lista
enlazada de sus vecinos con la distancia en kilómetros. Ocupa O(V + E) memoria, mucho menos que una matriz.

Dijkstra encuentra la ruta más corta. Empieza con distancia cero en el origen e infinito en los demás; saca del
min-heap el nodo más cercano, lo fija y trata de mejorar a sus vecinos: eso es relajar. En la traza se ve cada
paso: qué nodo se fija, qué vecino mejora y cuál no. El costo es O((V + E) log V).

Para reconstruir el camino, cada nodo recuerda a su predecesor. La función recursiva va del destino hacia atrás;
al llegar al origen, que no tiene predecesor, ya sabe cuántos nodos tiene el camino y crea el arreglo exacto. Al
regresar de cada llamada escribe su nodo en la casilla que le toca, y así el camino queda de origen a destino. En el grafo de prueba, la ruta a
E es A, C, B, D, E con 10 kilómetros.

Si cerramos todos los tramos de una farmacia, Dijkstra nunca lo alcanza: su distancia se queda en infinito y el
sistema responde 'sin ruta', sin ningún error."

---

## Escena 7 — Ordenamiento y benchmarks (10:30–12:45)

**En pantalla:** pestaña "Ordenamiento y Benchmarks": ordenar los paquetes por urgencia, luego iniciar el benchmark,
mover la ventana mientras corre, cancelar, volver a iniciar y mostrar la tabla y las gráficas.

**Narración:**
"Los paquetes se ordenan con nuestro QuickSort, al que le pasamos un comparador distinto según el criterio: peso, código
postal o urgencia. Para elegir el pivote usamos la mediana de tres; así, con datos ya ordenados no cae en el peor caso
cuadrático. Además, hacemos recursión solo sobre la parte más pequeña y la grande la procesamos con un ciclo; así la
profundidad de la recursión es como máximo log n y no se desborda la pila, ni con 100,000 elementos.

El benchmark corre en otro hilo con Task.Run; por eso puedo mover la ventana y presionar Cancelar sin que se congele.
Todas las pruebas reciben copias idénticas del mismo arreglo, hay un calentamiento que no cuenta y se verifica que
el resultado quede ordenado.

Lo más importante son los conteos, porque no dependen de la computadora. QuickSort hace alrededor de 1.26 por
n log n comparaciones en todos los tamaños: ese cociente constante es la prueba de que es O(n log n). En la búsqueda,
con 100,000 elementos, la tabla hash hace una comparación, el ABB unas 20 y la búsqueda secuencial 75 mil. En
tiempo: una búsqueda tarda 0.03 microsegundos en la tabla hash, 0.16 en el ABB y 136 en forma secuencial; la tabla
hash es unas 4,700 veces más rápida.

*(Mostrar `fase-7-grafica-quicksort.png`.)* En esta gráfica, los puntos son la mediana de cinco corridas y la línea
punteada es c por n log n ajustada: pasa prácticamente por los puntos. En la tabla hash y el ABB, el tiempo crece un
poco más de lo que dice la teoría, aunque las comparaciones no. Lo más probable es que sea la memoria caché: con
100,000 elementos las estructuras ya no caben en ella. Por eso nos apoyamos en los conteos, que no dependen de la
computadora."

---

## Escena 8 — Pruebas y calidad del código (12:45–14:15)

**En pantalla:** Explorador de pruebas con las 330 pruebas (327 en verde y 3 benchmarks omitidos por diseño); abrir `VerificationValues_DistancesFromA` y
`EndToEndScenarioTests`; mostrar la matriz de `docs/fase-7-pruebas-y-cierre.md`.

**Narración:**
"El proyecto tiene 330 pruebas automáticas. Las unitarias prueban cada estructura con los valores de verificación;
por ejemplo, esta prueba comprueba que desde A las distancias son 0, 3, 2, 8 y 10. Las de integración usan los datos
reales y combinan servicios: por ejemplo, despachamos 20 pedidos, deshacemos las 22 operaciones con la pila y comprobamos
que el sistema vuelve exactamente al estado inicial.

Al final auditamos el código con scripts: funciones de máximo 20 líneas, máximo tres argumentos y ninguna colección
prohibida. La auditoría encontró 18 métodos públicos que no validaban valores nulos; los corregimos y agregamos pruebas
para ellos."

---

## Escena 9 — Conclusiones y cierre (14:15–15:00)

**En pantalla:** la ventana principal y, al final, la URL del repositorio.

**Narración:**
"Lo que más aprendimos es que la estructura correcta depende de la operación que más se repite: un heap para la
prioridad, una pila para deshacer, una tabla hash para buscar al instante, un árbol para mantener el orden y un
grafo para las rutas. También aprendimos a medir con honestidad y a planear los riesgos antes de que ocurran. El código
y la documentación están en el repositorio. Gracias por ver el video."
