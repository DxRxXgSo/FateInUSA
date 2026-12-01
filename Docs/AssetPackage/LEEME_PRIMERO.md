# Fate in USA — Paquete de recursos preparados para Unity 6

**Origen:** `Fate in USA.zip` adjuntado por el usuario. Los PNG de origen se conservan en `Assets/_FateInUSA/Art/Prepared/Source/` sin alteración de bytes.

## Entrega y estado

- La copia portátil del paquete fuente está en `Docs/AssetPackage/FateInUSA_Tilesets_y_Assets_Unity6.zip`. Se sustituyeron las rutas personales de Windows por `%USERPROFILE%`; el ZIP original de OneDrive permanece intacto.
- **93 módulos separados de Logan**, 103 módulos de Ciudad y 88 módulos de Comisaria.
- **10 tiles de material de 64 × 64 píxeles**, con los bordes opuestos idénticos por píxel; sirven para rellenos repetibles, **no** para autorresolver esquinas/plataformas.
- **80 celdas de animación** (4 × 4 por personaje), con canvas uniforme de 314 × 314.
- **17 objetos de armas/props** recortados del archivo RGB con fondo negro; estos son aproximados y exigen revisión manual.
- **391 registros** en `assets_manifest.json` y `Docs/Assets_Manifest.csv`.

**Importante:** Un PNG preparado para Unity no demuestra por sí solo que sea un tile perfectamente continuo, que tenga una hitbox correcta, ni que la animación funcione. Los edificios, toldos, escaleras, vehículos y mobiliario son **sprites modulares** para GameObjects y prefabs; solo `TerrainTiles` se ha procesado para repetirse en mosaico.

## Integración segura con FateInUSA

1. Haz una copia de seguridad o commit local de la carpeta `FateInUSA/`.
2. Copia **la carpeta `Assets/_FateInUSA/Art/Prepared` del ZIP** dentro de la misma ruta en el proyecto existente, sin eliminar tu arte actual.
3. Copia `Assets/_FateInUSA/Editor/FatePreparedArtImporter.cs` a la carpeta Editor equivalente. No sobrescribe `LoganLevelBuilder.cs` ni la escena.
4. Abre Unity **6000.3.23f1** y espera a que compile.
5. Ejecuta **Fate in USA > Assets > Prepare Art Import Settings and Tiles** para configurar Point, Sprite Single, 64 PPU (escenarios) / 128 PPU (personajes y armas), mipmaps off y crear `Tile` assets para las texturas periódicas.
6. Abre `Level01_BarrioLogan.unity` y coloca los sprites `Modules/Logan` como piezas de fachada, comercios, vehículos o prefabs, usando `TerrainTiles/Logan` para superficies de relleno visual.
7. **No sustituyas colliders en bloque**: comprueba cada plataforma y alinea su geometría con el sprite visible. Los tiles generados tienen `ColliderType.None` por seguridad.
8. Verifica la escena en Play Mode, el movimiento, la escala, el final y la cámara antes de borrar cualquier forma de blockout.

## Sistema recomendado para Codex

- `Logan/Buildings`, `Logan/Shops` y `Logan/Structures`: piezas grandes; colocarlas como SpriteRenderers individuales o prefabs, NO como tiles 64x64.
- `Logan/Streets`: módulos de calle y banqueta, alineados manualmente; combinables con `TerrainTiles/Logan` solo como relleno.
- `Logan/Props`, `Logan/Vehicles`: sprites individuales con Collider2D si corresponde.
- `Ciudad`: reservar para Nivel 2. `Comisaria`: reservar para Nivel 3, salvo elementos realmente reutilizables.
- `Characters`: 128 PPU inicial (calibrar contra puertas a 64 PPU); cuadrícula visual 4x4 por personaje; el primer renglón parece Idle, segundo movimiento, tercero salto/variantes y cuarto ataque; verificar antes de generar clips de animación.
- `Weapons`: revisar bordes; RGB negro original no era alfa real.
- Usa el JSON/CSV de catálogo para localizar cada recurso, su rectángulo de origen y su recomendación de colisión.

## Calidad y limitaciones honestas

- El arte original es una lámina generada, **no un tileset técnico uniforme**. Algunos elementos pueden requerir limpieza manual de bordes o encaje visual.
- Los recortes se definieron por posiciones visuales aproximadas: cada elemento tiene etiqueta **`visual_review`**. Las vistas previas de `Docs/Previews` facilitan la revisión.
- Los tiles `TerrainTiles` están adaptados para igualar sus bordes, pero aún puede notarse la repetición de texturas; revísalos sobre Unity y no los uses como sustituto de toda la fachada.
- No se ha validado la compilación dentro de Unity ni el resultado jugable: solo se generaron, analizaron y verificaron los archivos del paquete.
- Coloca personajes como sprites en una escena con gravedad y plataformas; **no** copies el movimiento en vista superior de ShooterDounger.

## Rutas esenciales

- `Assets/_FateInUSA/Art/Prepared/Source`: originales intactos.
- `Assets/_FateInUSA/Art/Prepared/Modules`: módulos por hoja y categoría.
- `Assets/_FateInUSA/Art/Prepared/TerrainTiles`: 64 × 64 repetibles.
- `Assets/_FateInUSA/Art/Prepared/Characters`: celdas de animación.
- `Assets/_FateInUSA/Art/Prepared/Weapons`: recortes preliminares.
- `Assets/_FateInUSA/Art/Prepared/assets_manifest.json`: inventario JSON.
- `Docs/Assets_Manifest.csv`: catálogo para revisión e importación.
- `Docs/Previews`: contact sheets y muestra de tiles repetidos.

## Recomendación de continuidad

Primero integrar el **tramo residencial de Logan** con `Modules/Logan` y calibrar el tamaño de José, una puerta, un coche y una banqueta. Solo después extender a comercios y callejón. Si algún elemento aparece deformado, consulta `assets_manifest.json` y corrige exclusivamente su sprite derivado.
