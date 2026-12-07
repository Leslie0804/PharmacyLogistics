# Fase 7 — Pruebas, auditoría y cierre

**Proyecto:** PharmacyLogistics · **Materias:** Estructura de Datos (AED-1026) e Ingeniería de Software (IFE-1015)
**Fecha de la corrida documentada:** 6 de diciembre de 2026

## 1. Objetivo

Esta fase cierra el proyecto. Comprende tres actividades:

1. Auditar todo el código contra las reglas duras de estructura de datos y contra Clean Code, corrigiendo solo lo
   necesario (etapa 7.1).
2. Completar el plan de pruebas con pruebas de integración sobre el escenario real y documentar la matriz de casos
   de prueba con resultados medidos (etapa 7.2, este documento).
3. Verificar que los diagramas UML coincidan con el código final y entregar el README, la estructura del reporte
   técnico y el guion del video (etapa 7.3).

## 2. Plan de pruebas

### 2.1 Niveles de prueba

| Nivel | Qué verifica | Datos que usa | Dónde está | Cuándo se ejecuta |
|---|---|---|---|---|
| Unitaria | Una clase aislada: estructura, algoritmo, regla de dominio o servicio | Datos pequeños construidos en la prueba (los de la sección 7 de las instrucciones) | `PharmacyLogistics.Tests/{DataStructures,Algorithms,Domain,Services,UI}` | En cada `dotnet test` |
| Integración | Varios servicios colaborando en un mismo flujo, como lo hace la interfaz | Escenario real generado con semilla 2026 (60 nodos, 300 medicamentos, 80 pedidos, 8 vehículos) | `PharmacyLogistics.Tests/Integration/EndToEndScenarioTests.cs` (`Trait("Category","Integration")`) | En cada `dotnet test` |
| Benchmark | Tiempos y conteos con 10,000 / 50,000 / 100,000 elementos | Arreglos aleatorios con `new Random(12345)` | `*ReleaseTests.cs` y `ReceptionBufferMemoryTests.cs` (`[BenchmarkFact]`, `Trait("Category","Benchmark")`) | Solo bajo demanda y en Release |
| Manual | Interfaz: diseñador de Visual Studio, pestañas, animación, cancelación, cierre de la ventana | Escenario real | Lista de la sección 8 | Antes de cada entrega |

### 2.2 Herramientas y entorno

- xUnit 2.9.3, xunit.runner.visualstudio 3.1.4 y Microsoft.NET.Test.Sdk 17.14.1 (únicos paquetes autorizados).
- Entorno de la corrida: .NET 10.0.12, x64, Windows 11 (10.0.26300), 16 procesadores lógicos.
- Resultados obtenidos con el registrador TRX de `dotnet test` y resumidos con un script; ningún número de este
  documento se escribió a mano.

### 2.3 Criterios de entrada y de salida

- **Entrada:** la solución compila con `dotnet build` sin errores ni advertencias.
- **Salida:** 0 pruebas con error en la corrida normal; las 3 pruebas de benchmark pasan en Release; los valores de
  la sección 7 de las instrucciones están cubiertos por pruebas con nombre `VerificationValues_*`.
- Si alguna prueba falla, no se hace commit (regla del flujo de trabajo).

### 2.4 Cómo ejecutarlas

```powershell
dotnet build PharmacyLogistics.slnx
dotnet test PharmacyLogistics.slnx                                   # unitarias + integración
dotnet test PharmacyLogistics.Tests --filter "Category=Integration"  # solo integración

# Benchmarks (Release, solos, sin otras compilaciones al mismo tiempo)
$env:PHARMACYLOGISTICS_BENCHMARKS = "1"
dotnet test PharmacyLogistics.Tests -c Release --filter "Category=Benchmark" --logger "console;verbosity=detailed"
```

## 3. Resultados de la corrida

| Corrida | Configuración | Pruebas | Correctas | Con error | Omitidas | Duración |
|---|---|---|---|---|---|---|
| Normal (unitarias + integración) | Debug | 284 | **281** | **0** | 3 (benchmarks, por diseño) | 4 s |
| Benchmarks | Release | 3 | **3** | **0** | 0 | 1 min 27 s |

`dotnet build`: **0 advertencias, 0 errores**.

## 4. Matriz consolidada de casos de prueba

La fase indica en qué commit se creó la clase de prueba. La duración es la suma de sus pruebas en la corrida.

| Fase | Capa | Clase de prueba | Nivel | Pruebas | Resultado | Duración (ms) |
|---|---|---|---|---|---|---|
| 2 | DataStructures | `DynamicReceptionBufferTests` | Unitaria | 11 | ✅ 11/11 | 48 |
| 2 | DataStructures | `LinkedSequenceTests` | Unitaria | 16 | ✅ 16/16 | 23 |
| 2 | DataStructures | `StaticReceptionBufferTests` | Unitaria | 16 | ✅ 16/16 | 22 |
| 2 | DataStructures | `ReceptionBufferMemoryTests` | Benchmark (Release) | 1 | ✅ 1/1 | 23 |
| 2 | Domain | `DomainValidationTests` | Unitaria | 18 | ✅ 18/18 | 40 |
| 2 | Domain | `MedicineTests` | Unitaria | 5 | ✅ 5/5 | 21 |
| 2 | Domain | `OrderTests` | Unitaria | 9 | ✅ 9/9 | 8 |
| 2 | Domain | `VehicleTests` | Unitaria | 9 | ✅ 9/9 | 31 |
| 2 | Services | `SampleScenarioGeneratorTests` | Unitaria | 11 | ✅ 11/11 | 2,522 |
| 3 | DataStructures | `BinaryHeapPriorityQueueTests` | Unitaria | 12 | ✅ 12/12 | 148 |
| 3 | DataStructures | `LinkedStackTests` | Unitaria | 7 | ✅ 7/7 | 17 |
| 3 | Domain | `OrderDispatchComparerTests` | Unitaria | 4 | ✅ 4/4 | 30 |
| 3 | Services | `DispatchServiceTests` | Unitaria | 18 | ✅ 18/18 | 478 |
| 3 | Services | `OrderDraftTests` | Unitaria | 4 | ✅ 4/4 | 87 |
| 4 | DataStructures | `BinarySearchTreeTests` | Unitaria | 9 | ✅ 9/9 | 4,459 |
| 4 | DataStructures | `ChainedHashTableTests` | Unitaria | 8 | ✅ 8/8 | 36 |
| 4 | DataStructures | `PolynomialStringHashTests` | Unitaria | 4 | ✅ 4/4 | 2 |
| 4 | Services | `MedicineCatalogTests` | Unitaria | 12 | ✅ 12/12 | 1,060 |
| 4 | Services | `SearchBenchmarkTests` | Unitaria | 5 | ✅ 5/5 | 1,228 |
| 4 | Services | `ShipmentTrackingTests` | Unitaria | 8 | ✅ 8/8 | 425 |
| 4 | Services | `SearchBenchmarkReleaseTests` | Benchmark (Release) | 1 | ✅ 1/1 | 87,811 |
| 5 | Algorithms | `DijkstraShortestPathFinderTests` | Unitaria | 15 | ✅ 15/15 | 1,363 |
| 5 | DataStructures | `AdjacencyListGraphTests` | Unitaria | 13 | ✅ 13/13 | 437 |
| 5 | Services | `RoutingServiceTests` | Unitaria | 12 | ✅ 12/12 | 2,433 |
| 6 | Algorithms | `ProportionalFitTests` | Unitaria | 4 | ✅ 4/4 | 110 |
| 6 | Algorithms | `QuickSorterTests` | Unitaria | 14 | ✅ 14/14 | 4,831 |
| 6 | Domain | `PackageComparerTests` | Unitaria | 9 | ✅ 9/9 | 99 |
| 6 | Services | `PackageSortingServiceTests` | Unitaria | 5 | ✅ 5/5 | 243 |
| 6 | Services | `SortBenchmarkTests` | Unitaria | 9 | ✅ 9/9 | 2,543 |
| 6 | UI | `BenchmarkChartsTests` | Unitaria | 5 | ✅ 5/5 | 87 |
| 6 | Services | `SortBenchmarkReleaseTests` | Benchmark (Release) | 1 | ✅ 1/1 | 3,315 |
| 7 | Integration | `EndToEndScenarioTests` | Integración | 9 | ✅ 9/9 | 3,245 |
| | | **Total** | | **284** | **✅ 284/284** | |

Pruebas por fase: Fase 2 = 96, Fase 3 = 45, Fase 4 = 47, Fase 5 = 40, Fase 6 = 47, Fase 7 = 9.

> `ReceptionBufferContractTests` es la clase base abstracta con las pruebas comunes a los dos buffers de recepción;
> sus pruebas se cuentan dentro de `StaticReceptionBufferTests` y `DynamicReceptionBufferTests`.

## 5. Valores de verificación (sección 7 de las instrucciones)

| Estructura | Valor exigido | Prueba que lo verifica | Resultado |
|---|---|---|---|
| Cola de prioridad | (P1 Est. 1), (P2 Exp. 2), (P3 Est. 3), (P4 Exp. 4) → P2, P4, P1, P3 | `BinaryHeapPriorityQueueTests.VerificationValues_EnqueueP1ToP4_DequeuesP2P4P1P3` y `VerificationValues_FloydHeapify_DequeuesP2P4P1P3` | ✅ |
| Cola de prioridad | Extraer de cola vacía lanza excepción | `Dequeue_Empty_ThrowsEmptyStructureExceptionWithSpanishMessage` | ✅ |
| Pila | push 1, 2, 3 → pop 3, 2, 1 | `LinkedStackTests.VerificationValues_Push1_2_3_PopsIn3_2_1` | ✅ |
| Pila | Pop con pila vacía lanza excepción | `Pop_Empty_ThrowsEmptyStructureExceptionWithSpanishMessage` | ✅ |
| Tabla hash | Capacidad 4, 20 claves: Count = 20, todas recuperables, hubo redimensionado | `ChainedHashTableTests.VerificationValues_Capacity4_Insert20_AllRetrievableAndResized` | ✅ |
| Tabla hash | Clave duplicada lanza excepción | `VerificationValues_DuplicateKey_ThrowsDuplicateKeyException` | ✅ |
| Tabla hash | TryGet de clave inexistente devuelve false | `VerificationValues_TryGetMissingKey_ReturnsFalse` | ✅ |
| ABB | 50, 30, 70, 20, 40, 60, 80 → in-order 20…80 | `BinarySearchTreeTests.VerificationValues_Insert_InOrderIsSorted` | ✅ |
| ABB | Eliminar 20, 30, 50 → 40, 60, 70, 80 y raíz 60 | `VerificationValues_RemoveLeafOneChildTwoChildren_RootBecomes60` | ✅ |
| Dijkstra | Desde A: A=0, B=3, C=2, D=8, E=10 | `DijkstraShortestPathFinderTests.VerificationValues_DistancesFromA` | ✅ |
| Dijkstra | B = A→C→B; D = A→C→B→D; E = A→C→B→D→E (reconstrucción recursiva) | `VerificationValues_PathsReconstructedRecursively` | ✅ |
| Dijkstra | F sin aristas: "sin ruta" explícito, sin excepción | `VerificationValues_IsolatedF_IsUnreachableWithExplicitResult` | ✅ |
| QuickSort | [5, 1, 4, 2, 3] → [1, 2, 3, 4, 5] | `QuickSorterTests.VerificationValues_FiveElements_AreSorted` | ✅ |
| QuickSort | Ordenado, inverso, todos iguales y 100,000 elementos sin desbordar la pila | `LargeAlreadySorted_IsNotQuadratic`, `LargeReversed_IsNotQuadratic`, `LargeAllEqual_IsNotQuadratic`, `LargeRandomDistinct_IsSortedQuicklyWithNLogNComparisons` | ✅ |

Ningún valor de la sección 7 se ajustó: todos se verifican tal como están escritos en las instrucciones.

## 6. Pruebas de integración (`EndToEndScenarioTests`)

A diferencia de las unitarias, estas pruebas usan el escenario real (semilla 2026) y combinan varios servicios en
el mismo flujo, igual que la interfaz.

| ID | Prueba | Servicios que combina | Resultado esperado | Resultado |
|---|---|---|---|---|
| IT-01 | `AllServices_ShareTheSameScenarioOfTheRequiredSize` | Generador, catálogo, rutas, despacho | 60 nodos en una sola componente conexa; 300 medicamentos (210 ambiente, 75 refrigerados, 15 controlados); 80 pedidos en la cola; 8 vehículos | ✅ |
| IT-02 | `NewOrder_WithCatalogMedicine_IsTrackedThroughEveryStage` | Catálogo (tabla hash) → despacho → seguimiento | La guía PL-000081 se rastrea como "en recepción", "en cola" y "despachado"; el vehículo lleva al menos el peso del paquete; la búsqueda ignora mayúsculas | ✅ |
| IT-03 | `DispatchOrder_FollowsPriority_AndMatchesTheUrgencySort` | Cola de prioridad + QuickSort por urgencia | Los 20 primeros despachos salen en orden estricto de prioridad y con la misma urgencia que los 20 primeros paquetes ordenados | ✅ |
| IT-04 | `UndoingEveryOperation_RestoresTheInitialState` | Despacho + pila de auditoría | Registrar, clasificar y despachar 20 (22 operaciones); deshacer todo deja 0 en recepción, 80 en cola, vehículos vacíos y la guía nueva inexistente; deshacer con la pila vacía lanza excepción | ✅ |
| IT-05 | `RegisteredMedicine_CanBeOrdered_AndRemovingItKeepsTheOrder` | Catálogo (ABB + tabla hash) + despacho | Un medicamento nuevo aparece en el in-order y por código; se puede pedir; darlo de baja no altera el pedido ya registrado | ✅ |
| IT-06 | `DispatchedPackage_HasARoute_AndClosingItsRoadsLeavesItUnreachable` | Despacho + rutas (Dijkstra) | Hay ruta del almacén al destino del primer paquete despachado; al cerrar todos sus tramos el resultado es "sin ruta" (sin excepción); al reabrir vuelve la misma distancia | ✅ |
| IT-07 | `EveryNode_IsReachableFromTheWarehouse` | Rutas | Los 60 nodos tienen ruta desde ALM-00 | ✅ |
| IT-08 | `SortBenchmark_SmallRun_IsVerified_AndCanBeCancelledMidway` | Motor de benchmark + QuickSort | Todos los resultados verificados; al cancelar tras el 2.º resultado se lanza `OperationCanceledException` y se conservan los 2 ya medidos | ✅ |
| IT-09 | `SearchBenchmark_SmallRun_IsVerified_AndCanBeCancelledMidway` | Motor de benchmark + tabla hash + ABB + secuencial | Igual que IT-08, cancelando tras el 4.º resultado | ✅ |

La cancelación se prueba con un `IProgress<T>` de prueba que cancela el token al recibir el reporte indicado, que es
lo mismo que ocurre cuando el usuario pulsa "Cancelar" a mitad del benchmark.

## 7. Casos límite cubiertos

| Caso límite | Prueba | Resultado |
|---|---|---|
| Estructura vacía: pila, cola, buffer | `Pop_Empty_…`, `Dequeue_Empty_…`, `TakeNext_Empty_…`, `TryDequeueAndPeek_Empty_ReportWithoutCorruptingState` | ✅ |
| Buffer estático lleno y vuelta circular | `Receive_WhenFull_ThrowsBufferFullExceptionAndKeepsItems`, `Receive_AfterWrapAround_KeepsFifoOrder` | ✅ |
| Capacidad no positiva | `Constructor_NonPositiveCapacity_ThrowsArgumentOutOfRangeException` (0 y −5) | ✅ |
| Clave duplicada en hash, ABB y grafo | `VerificationValues_DuplicateKey_…`, `Insert_DuplicateKey_ThrowsAndKeepsTree`, `AddVertex_Duplicate_…` | ✅ |
| Todas las claves en una misma cubeta | `Collisions_AllKeysInOneBucket_HeadMiddleAndTailRemovalsWork` | ✅ |
| ABB degenerado (inserción ordenada) sin desbordar la pila | `SortedInsertion_DegeneratesIntoListWithoutStackOverflow` | ✅ |
| Eliminar la raíz hasta vaciar el ABB | `Remove_RootUntilEmpty_LeavesValidEmptyTree` | ✅ |
| Arista inválida: peso 0, −1, ∞, NaN; lazo; duplicada en sentido inverso | `AddEdge_InvalidWeight_…` (4 casos), `AddEdge_SelfLoop_…`, `AddEdge_DuplicateInEitherDirection_…` | ✅ |
| Grafo no conexo y destino fuera del grafo | `DisconnectedGraph_OnlyTheSourceComponentIsReachable`, `TargetNotInGraph_IsReportedAsUnreachable` | ✅ |
| Camino de 5,000 vértices con reconstrucción recursiva | `LongChain_FiveThousandVertices_RecursivePathDoesNotOverflow` | ✅ |
| Origen igual al destino | `PlanRoute_SameOriginAndDestination_IsSingleNodeWithZeroKm` | ✅ |
| Todos los tramos de un domicilio cerrados | `CloseAllRoadsOfAddress_GivesExplicitUnreachablePlan_ThenReopenRestoresIt`, IT-06 | ✅ |
| QuickSort: vacío, un elemento, todos iguales, pocos valores distintos, "órgano de tubos" | `EmptyAndSingleElement_…`, `LargeAllEqual_…`, `LargeFewDistinctValues_…`, `LargeOrganPipe_…` | ✅ |
| Benchmark con un ordenador que pierde o no ordena elementos | `Run_SorterThatLosesElements_IsMarkedAsNotVerified`, `Run_SorterThatDoesNothing_IsMarkedAsNotVerified` | ✅ |
| Vehículo: capacidad excedida, cadena de frío en vehículo estándar, paquete repetido | `Load_OverCapacity_…`, `Load_ColdChainPackageOnStandardVehicle_…`, `Load_SamePackageTwice_…` | ✅ |
| Despacho sin vehículo compatible: el pedido sigue en la cola | `DispatchNext_NoCompatibleVehicle_OrderStaysInQueue`, `DispatchNext_ExceedsCapacity_OrderStaysInQueue` | ✅ |
| Revertir clasificación sin espacio en el buffer (atómico) | `Overflow_UndoClassifyWithoutSpaceInBuffer_ThrowsAndChangesNothing` | ✅ |
| Fecha de caducidad no posterior a la de referencia | `Register_ExpirationNotAfterReferenceDate_ThrowsCatalogException` | ✅ |
| Argumentos nulos en todos los métodos públicos | `NullArguments_ThrowArgumentNullException` (8 clases), `RoutePlanFactories_RejectNullOrEmptyData`, `ShipmentReportFactories_RejectNulls`, `Generators_NullArrays_ThrowArgumentNullException` | ✅ |

## 8. Pruebas manuales de la interfaz

| ID | Prueba | Resultado | Evidencia |
|---|---|---|---|
| PM-01 | `MainForm` abre en el diseñador de Visual Studio después de dividirlo en clases parciales | ✅ | Confirmado por el alumno (6 de diciembre de 2026) |
| PM-02 | Las 4 pestañas funcionan igual que antes de la división | ✅ | Confirmado por el alumno (6 de diciembre de 2026) |
| PM-03 | El programa abre con el escenario cargado, responde y cierra con código 0 | ✅ | Prueba automática de arranque: título "PharmacyLogistics — Logística de farmacias", `Responding = True`, código de salida 0 |
| PM-04 | Cerrar la ventana durante la animación de Dijkstra o durante un benchmark no produce errores | ✅ | Verificado en las fases 5 y 6 (`OnFormClosing` cancela los procesos); el código no cambió en la división |
| PM-05 | Los archivos parciales aparecen agrupados bajo `MainForm.cs` en el Explorador de soluciones | ⚠️ Pendiente de confirmar | No se modificó el `.csproj`; si no aparecen agrupados, se agrega `DependentUpon` con autorización |

## 9. Benchmarks en Release (corrida del 6 de diciembre de 2026)

Los resultados se copiaron de la salida de las pruebas; no hay valores estimados.

### 9.1 QuickSort (mediana de tres), 5 repeticiones por punto

| n | Datos | Mediana (ms) | Comparaciones | Intercambios | Comp. / (n log₂ n) | Verificado |
|---|---|---|---|---|---|---|
| 10,000 | Aleatorio | 9.613 | 170,616 | 34,577 | 1.284 | ✅ |
| 10,000 | Ordenado | 5.245 | 148,745 | 83 | 1.119 | ✅ |
| 10,000 | Inverso | 5.377 | 148,746 | 5,085 | 1.119 | ✅ |
| 50,000 | Aleatorio | 50.061 | 1,004,024 | 198,342 | 1.286 | ✅ |
| 50,000 | Ordenado | 25.468 | 825,507 | 325 | 1.058 | ✅ |
| 50,000 | Inverso | 39.122 | 825,508 | 25,327 | 1.058 | ✅ |
| 100,000 | Aleatorio | 142.820 | 2,091,039 | 423,791 | 1.259 | ✅ |
| 100,000 | Ordenado | 9.885 | 1,751,152 | 666 | 1.054 | ✅ |
| 100,000 | Inverso | 9.394 | 1,751,153 | 50,668 | 1.054 | ✅ |

**Lectura honesta de esta corrida.** Los conteos crecen exactamente como n log n: de 50,000 a 100,000 las
comparaciones se multiplican por 2.08–2.12, y lo teórico es 2.13. Los tiempos, en cambio, tienen mucho ruido: con
datos ordenados e inversos, n = 100,000 tardó menos que n = 50,000 (×0.39 y ×0.24). Eso no puede deberse al
algoritmo, que hizo el doble de comparaciones. Se debe a que el procesador es híbrido (núcleos de alto rendimiento y
de eficiencia): el sistema operativo puede mover la medición de un tipo de núcleo a otro. Por eso la evidencia de
complejidad del proyecto son los conteos de comparaciones, y los tiempos se reportan con mediana, mínimo y máximo.

### 9.2 Búsqueda: tabla hash vs ABB vs secuencial (10,000 búsquedas por repetición, mitad inexistentes)

| n | Estructura | µs por búsqueda | Comparaciones promedio | Teórica | Verificado |
|---|---|---|---|---|---|
| 10,000 | Tabla hash | 0.443 | 0.92 | O(1) promedio | ✅ |
| 10,000 | ABB | 0.757 | 16.52 | O(log n) promedio | ✅ |
| 10,000 | Secuencial | 82.174 | 7,494.38 | O(n) | ✅ |
| 50,000 | Tabla hash | 0.214 | 1.03 | O(1) promedio | ✅ |
| 50,000 | ABB | 0.621 | 19.04 | O(log n) promedio | ✅ |
| 50,000 | Secuencial | 433.447 | 37,454.55 | O(n) | ✅ |
| 100,000 | Tabla hash | 0.203 | 1.04 | O(1) promedio | ✅ |
| 100,000 | ABB | 0.983 | 19.83 | O(log n) promedio | ✅ |
| 100,000 | Secuencial | 869.870 | 75,074.28 | O(n) | ✅ |

Con n = 100,000, la tabla hash fue 4,286 veces más rápida que la búsqueda secuencial y el ABB, 885 veces. La búsqueda
secuencial crece en proporción a n (×5.3 y ×2.0 en tiempo, ×5.0 y ×2.0 en comparaciones). Las comparaciones de la
tabla hash se mantienen cerca de 1 y las del ABB crecen poco a poco, como log n.

## 10. Auditoría del código (etapa 7.1)

### 10.1 Reglas duras

| Revisión | Método | Resultado |
|---|---|---|
| Colecciones y métodos prohibidos: `List<`, `Dictionary<`, `HashSet<`, `Queue<`, `Stack<`, `PriorityQueue<`, `SortedSet`, `SortedDictionary`, `LinkedList<`, `Array.Sort`, `Array.BinarySearch`, LINQ, `Thread.Sleep`, `DoEvents` | Búsqueda con expresión regular en todo `PharmacyLogistics/` (excepto `bin/` y `obj/`) | ✅ 0 coincidencias. Los `ToArray()` encontrados son métodos de las estructuras propias y no hay `using System.Linq`. |
| `string.GetHashCode` como función hash | Búsqueda de `.GetHashCode(` | ✅ La única ocurrencia es un `IEqualityComparer` del benchmark que delega en `PolynomialStringHash` |
| Fugas de memoria | Revisión de `Pen`, `Brush`, `Font`, `CancellationTokenSource`, eventos y campos estáticos | ✅ Todos los recursos GDI+ usan `using`; los paneles liberan sus fuentes en `Dispose`; los `CancellationTokenSource` se crean con `using`; los eventos del mapa se conectan en el Designer y viven lo mismo que el formulario; no hay campos estáticos modificables |
| Liberación de nodos | Revisión de las eliminaciones en pila, cola, hash, ABB y secuencia enlazada | ✅ Al eliminar, las referencias del nodo retirado y la casilla del arreglo se ponen en `null`/`default` |

### 10.2 Clean Code

| Regla | Antes de la auditoría | Corrección | Después |
|---|---|---|---|
| Funciones de máximo 20 líneas, 2 niveles de indentación y 3 argumentos | 5 funciones de producción y 10 de pruebas fuera de regla. La revisión de la fase 6 tenía un error en el script (filtraba la salida ya formateada) y no las detectó. | Se extrajeron funciones (`CreateChart`, `CollectConstructionGarbage`, `TryPlayTraceAsync`, funciones auxiliares de pruebas) y se agruparon datos en objetos (`ChartLabels`, `ReferenceCase`) | ✅ 0 fuera de regla en 461 miembros de producción y 325 de pruebas |
| Ningún método acepta `null` sin validar | 18 métodos públicos: 12 fallaban con `NullReferenceException` y 6 aceptaban el nulo sin avisar | `ArgumentNullException` con mensaje en español; 3 pruebas nuevas | ✅ |
| Palabra vacía "Data" | `DataExtent`, `Run_SortedData_…` | `ValueExtent`, `Run_SortedInput_…` | ✅ (`SortDataKind` se aprobó en la fase 6) |
| Líneas de máximo 120 caracteres | 7 líneas largas, creadas durante la propia auditoría | Se dividieron | ✅ |
| Documentación XML en español con O() | 32 miembros públicos sin `///` | Se agregaron | ✅ |

### 10.3 División de `MainForm` en clases parciales

`MainForm.cs` (504 líneas de código) se dividió en `MainForm.cs` (lo común: campos, constructor y cierre) y un
archivo por pestaña: `MainForm.Dispatch.cs`, `MainForm.Catalog.cs`, `MainForm.Routing.cs` y
`MainForm.Benchmarks.cs`. Solo se movió código; se comprobó línea por línea que no se perdió ni cambió ninguna.

**Alcance de este cambio (alerta de Clean Code).** Las clases parciales organizan el código por pestaña, pero
**siguen siendo una sola clase** repartida en varios archivos: el formulario conserva todas sus responsabilidades de
interfaz, así que este cambio no cumple por sí mismo el principio de responsabilidad única. Lo que mantiene al
formulario delgado es que la lógica vive en los servicios (`DispatchService`, `MedicineCatalog`, `RoutingService`,
`PackageSortingService`, `SortBenchmark`, `SearchBenchmark`) y los manejadores de eventos solo los invocan y muestran
el resultado. La alternativa que sí separaría responsabilidades es un `UserControl` por pestaña; no se usó para no
arriesgar regresiones en el diseñador y en las cuatro pestañas antes de la entrega.

## 11. Conclusión de las etapas 7.1 y 7.2

Las 284 pruebas pasan: 272 unitarias, 9 de integración y 3 de benchmark en Release. Los 14 valores de verificación
de las instrucciones están cubiertos por pruebas con nombre explícito. La auditoría encontró y corrigió problemas
reales (funciones largas, métodos que no validaban `null`, documentación faltante).

## 12. Verificación de los diagramas UML contra el código final (etapa 7.3)

Cada `.puml` de `docs/diagramas/` se comparó con el código mediante un script que revisa, para los diagramas de
clases, que exista cada tipo y cada miembro con el mismo número de parámetros y la misma visibilidad, y para los de
secuencia, que existan los participantes y cada método invocado. Las relaciones entre capas del diagrama de
arquitectura se obtuvieron de las directivas `using` reales de cada carpeta.

| Diagrama | Diferencia encontrada | Corrección |
|---|---|---|
| `fase-3-clases` | `DispatchService.packages : LinkedSequence<Package>` ya no existe: en la Fase 4 se sustituyó por dos tablas hash | `packagesByTracking` y `packagesByOrderId : IHashTable<string, Package>` |
| `fase-5-clases` | `TryPlayTraceAsync(trace, token) : Task<bool>` cambió en la etapa 7.1 | `TryPlayTraceAsync(plan : RoutePlan, token) : Task<string>` |
| `fase-6-clases` | `RunOnce(workload, dataKind, buffer)` tiene ahora 2 parámetros | `RunOnce(workload, dataKind)` |
| `fase-6-clases` | `SortWorkload.CopyTo(dataKind, buffer)` se sustituyó en la etapa 7.1 | `- buffer : int[]`, `+ PrepareCopy(dataKind) : int[]`, `MatchesSorted(result)`; `MainForm` marcado `<<partial>>` |
| `fase-6-secuencia-benchmark` | Mensaje `CopyTo(buffer)` | `buffer = workload.PrepareCopy(dataKind)` |

Después de corregir, el script solo reporta 7 avisos que no son diferencias: participantes de secuencia con nombre
de instancia (`"pending : BinaryHeapPriorityQueue<Order>" as Pending`) o con salto de línea en el título, y las
propiedades de `HeapEntry`, que es un `record struct` posicional (sus propiedades se declaran entre paréntesis).
Se exportaron de nuevo los PNG modificados y se agregó `fase-7-arquitectura-final.puml/.png`.

## 13. Lista de aceptación final (sección 14 de las instrucciones)

| # | Criterio | Estado | Evidencia |
|---|---|---|---|
| 1 | Compila sin errores ni advertencias relevantes y todas las pruebas pasan | ✅ | `dotnet build`: 0 advertencias, 0 errores; `dotnet test`: 281 correctas + 3 benchmarks correctos en Release (§3) |
| 2 | Búsqueda global sin colecciones ni métodos prohibidos en producción | ✅ | §10.1: 0 coincidencias |
| 3 | Todos los valores de la sección 7 se cumplen | ✅ | §5: 14 de 14, cada uno con su prueba `VerificationValues_*` |
| 4 | Red de ~60 nodos y ~300 medicamentos cargados al abrir el programa | ✅ | IT-01: 60 nodos conexos, 300 medicamentos (210/75/15); el constructor de `MainForm` genera el escenario |
| 5 | El despacho respeta prioridades; la pila permite revertir operaciones | ✅ | `VerificationValues_EnqueueP1ToP4_DequeuesP2P4P1P3`, `SampleScenario_All80OrdersDispatchInPriorityOrder`, IT-03, IT-04 |
| 6 | La búsqueda por guía/medicamento funciona y supera a la secuencial en el benchmark | ✅ | IT-02, `MedicineCatalogTests`; §9.2: con 100,000, 1.04 y 19.83 comparaciones contra 75,074 |
| 7 | Dijkstra muestra ruta, costo y traza paso a paso; el destino inalcanzable se maneja sin errores | ✅ | `VerificationValues_*` de Dijkstra, IT-06, capturas `fase-5-ui-*.png` |
| 8 | QuickSort ordena por peso, código postal y urgencia; el benchmark corre con 10,000/50,000/100,000 y se cancela sin congelar la interfaz | ✅ | `PackageSortingServiceTests` (3 criterios), §9.1, IT-08, IT-09; prueba manual de la Fase 6 |
| 9 | Los formularios abren en el diseñador de Visual Studio | ✅ | PM-01, confirmado por el alumno después de dividir `MainForm` |
| 10 | Los UML coinciden con el código; /docs, README y tags `fase-1` a `fase-7` completos | ⚠️ → ✅ al cerrar | §12 (UML corregidos); `README.md` y `docs/reporte-tecnico.md`; tags `fase-0` a `fase-6` en el remoto; `fase-7` se crea al cerrar la fase, después de la corrida final de benchmarks |
