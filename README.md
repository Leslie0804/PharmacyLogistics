# PharmacyLogistics

Sistema de gestión logística y ruteo dinámico de envíos para una cadena de farmacias: pedidos de medicamentos,
inventario de almacén, despacho priorizado y rutas óptimas entre el almacén central, los centros de acopio y los
domicilios de entrega.

Proyecto integrador del TecNM (Ingeniería Informática, 3er semestre) para las materias
**Estructura de Datos (AED-1026)** e **Ingeniería de Software (IFE-1015)**.

## Tecnologías

| Elemento | Versión |
|---|---|
| Lenguaje | C# 14 |
| Plataforma | .NET 10 (`net10.0-windows`) |
| Interfaz | Windows Forms |
| Pruebas | xUnit (proyecto `PharmacyLogistics.Tests`) |
| IDE | Visual Studio 2026 |

Restricciones: sin paquetes NuGet en el proyecto principal, datos solo en memoria y estructuras de datos
implementadas desde cero (sin colecciones de .NET ni LINQ en el código de producción).

## Estructura de la solución

```
PharmacyLogistics/                 (raíz del repositorio)
├─ PharmacyLogistics.slnx          Solución
├─ README.md
├─ docs/                           Documentación técnica por fase
│  └─ diagramas/                   Diagramas PlantUML (.puml) y su exportación (.png)
├─ PharmacyLogistics/              Aplicación Windows Forms
│  ├─ Program.cs
│  ├─ MainForm.cs / MainForm.Designer.cs / MainForm.resx
│  ├─ Domain/                      Entidades del negocio (se crea en su fase)
│  ├─ DataStructures/              Estructuras propias (se crea en su fase)
│  ├─ Algorithms/                  Dijkstra, QuickSort (se crea en su fase)
│  ├─ Services/                    Lógica de aplicación y benchmarks (se crea en su fase)
│  └─ UI/                          Controles propios dibujados con GDI+ y textos de la interfaz
└─ PharmacyLogistics.Tests/        Pruebas unitarias xUnit
```

## Compilar, probar y ejecutar

```powershell
dotnet build PharmacyLogistics.slnx
dotnet test PharmacyLogistics.slnx
dotnet run --project PharmacyLogistics
```

También puede abrirse `PharmacyLogistics.slnx` en Visual Studio 2026 y ejecutar con F5.

## Avance por fases

| Fase | Contenido | Estado | Documento |
|---|---|---|---|
| 0 | Preparación de la solución, proyecto de pruebas y documentación | ✅ | [docs/fase-0-preparacion.md](docs/fase-0-preparacion.md) |
| 1 | Ingeniería Informática (viabilidad, costo/beneficio, riesgos, Gantt, requerimientos y casos de uso) | ✅ | [docs/fase-1-ingenieria-informatica.md](docs/fase-1-ingenieria-informatica.md) |
| 2 | Arquitectura y TDAs | ✅ | [docs/fase-2-arquitectura-y-tdas.md](docs/fase-2-arquitectura-y-tdas.md) |
| 3 | Despacho priorizado y auditoría | ✅ | [docs/fase-3-despacho-y-auditoria.md](docs/fase-3-despacho-y-auditoria.md) |
| 4 | Catálogo e indexación | ✅ | [docs/fase-4-catalogo-e-indexacion.md](docs/fase-4-catalogo-e-indexacion.md) |
| 5 | Red logística y ruteo | ✅ | [docs/fase-5-red-logistica-y-ruteo.md](docs/fase-5-red-logistica-y-ruteo.md) |
| 6 | Ordenamiento masivo y benchmarks | ✅ | [docs/fase-6-ordenamiento-y-benchmarks.md](docs/fase-6-ordenamiento-y-benchmarks.md) |
| 7 | Pruebas, refactorización y cierre | ⏳ | — |

Cada fase cerrada se marca en el repositorio con el tag `fase-N`.
