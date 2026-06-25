# MagFlow

MagFlow es una base de software profesional para flujos nodales totalmente local, construida para .NET 10 con clientes MAUI Blazor y Blazor Server. El objetivo es combinar una experiencia visual inspirada en los nodos de Blender/Nuke con automatización tipo n8n, manteniendo un núcleo portable para escritorio, nube privada y despliegues industriales.

## Subproyectos

- `MagFlow.Core`: modelo de grafo, puertos, enlaces, validación y ejecución determinista.
- `MagFlow.Sdk`: contratos públicos para crear paquetes de nodos, manifiestos y definiciones reutilizables.
- `MagFlow.BlazorServer`: interfaz web independiente para correr en nube o servidores internos.
- `MagFlow.MauiBlazor`: shell de escritorio/móvil local basado en MAUI Blazor.
- `MagFlow.Core.Tests`: pruebas del motor de grafo.

## Principios

1. Local-first: los flujos pueden ejecutarse sin depender de servicios externos.
2. Extensible: todo nodo se describe con contratos SDK versionables.
3. Profesional: separación clara entre Core, SDK, GUI y hosts.
4. Multi-dominio: nodos para automatización, composición, datos, IA, media, ingeniería o integraciones.

> Nota: este repositorio define la arquitectura inicial y el núcleo compilable objetivo para .NET 10. En este entorno no está instalado el SDK de .NET, por lo que la compilación se debe ejecutar en una máquina con .NET 10 Preview/GA y workloads MAUI instalados.
