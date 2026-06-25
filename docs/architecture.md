# Arquitectura de MagFlow

## Capas

```text
MagFlow.Core        Motor local: grafo, scheduler, ejecución, serialización.
MagFlow.Sdk         API pública para autores de nodos y paquetes.
MagFlow.BlazorServer GUI web para nube privada, intranet o SaaS autohospedado.
MagFlow.MauiBlazor GUI local desktop/mobile con el mismo canvas Blazor.
```

## Modelo nodal

El grafo usa nodos con puertos de entrada y salida. Cada enlace conecta exactamente una salida con una entrada. El validador evita enlaces inválidos y el ejecutor calcula los nodos siguiendo orden topológico.

## GUI

La GUI debe evolucionar hacia un canvas con estética tipo Blender: sockets laterales, enlaces curvos, atajos de teclado, búsqueda rápida de nodos, grupos, minimapa, zoom, pan y edición no destructiva.
