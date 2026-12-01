# Fate in USA

Proyecto de plataformas 2D en Unity `6000.3.23f1`. El Nivel 1 usa recursos pixel art preparados del Barrio de Logan.

## Descargar para compañeros

```bash
git clone https://github.com/DxRxXgSo/FateInUSA.git
```

La copia portátil del paquete de recursos está disponible en [FateInUSA_Tilesets_y_Assets_Unity6.zip](Docs/AssetPackage/FateInUSA_Tilesets_y_Assets_Unity6.zip). Los recursos gráficos ya están integrados también en `Assets/_FateInUSA/Art/Prepared/`.

## Abrir

Abre la carpeta del repositorio con Unity `6000.3.23f1` y la escena `Assets/_FateInUSA/Scenes/Level01_BarrioLogan.unity`.

## Controles

- `A/D` o flechas izquierda/derecha: caminar.
- `Espacio`: saltar.

## Herramientas del Editor

- `Fate in USA > Assets > Prepare Art Import Settings and Tiles`: aplica configuración Sprite/Point y crea los Tile assets repetibles de `TerrainTiles`.
- `Fate in USA > Build Level 01 - Barrio de Logan`: refresca solo la rama visual administrada de la escena existente; conserva física, personajes, salida y escena. Ejecutarlo fuera de Play Mode.

## Estado actual

El proyecto y la escena del Nivel 1 están en revisión. Las pruebas P0 A01–A07 pasaron antes del último rediseño; A08–A20 y el recorrido completo desde el spawn aún no se han ejecutado sobre el estado actual. La tabla QA histórica no constituye aprobación de esta versión. Carlos aparece con Idle. Enemigos, combate y audio no están implementados.

Consulta [documentación del Nivel 1](Assets/_FateInUSA/LEVEL01_DOCUMENTATION.md), [informe de integración](Docs/ASSET_INTEGRATION_REPORT.md) y [QA T01–T20](Docs/LEVEL01_QA.md). Las capturas de Unity están en `Docs/Screenshots/`.
