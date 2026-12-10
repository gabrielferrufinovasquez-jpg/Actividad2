# Actividad 02 – Casos de implementación (Patrones de diseño)

**Estudiante:** Juan Gabriel Ferrufino Vásquez · UPDS · Ingeniería de Sistemas
**Materia:** Programación IV (SIS-0124) · Unidad 3: Patrones de diseño · Docente: David Serrudo Terrazas

| Caso | Problema | Patrón | Proyecto |
|---|---|---|---|
| 1. Configuración de la farmacia | `new` disperso: tres copias del estado | Singleton | `Caso1-Singleton` |
| 2. Avisos del consultorio | `if` por canal duplicado; canal desconocido falla en silencio | Strategy (con fábrica de apoyo) | `Caso2-Strategy` |
| 3. Stock de la ferretería | `Producto` acoplado a cada área | Observer | `Caso3-Observer` |

## Cómo ejecutar (requiere .NET 8 SDK)

```
dotnet run --project Caso1-Singleton
dotnet run --project Caso2-Strategy
dotnet run --project Caso3-Observer
```

Los diagramas de clases están en `docs/`.
