# QA del Nivel 1 — Barrio de Logan

Proyecto: `FateInUSA/` · Unity `6000.3.23f1` · Fecha: 2026-11-06.

> Registro histórico. Sus estados describen la sesión del 2026-11-06 y no aprueban el rediseño publicado después. Consulta el README para el estado de validación actual.

| ID | Prueba | Estado | Evidencia / límite |
|---|---|---|---|
| T01 | Unity abre FateInUSA | PASS | Editor abierto con la escena `Level01_BarrioLogan`. |
| T02 | Sin errores de compilación | PASS | Unity recompiló los scripts modificados; no se detectaron errores C# actuales en la consola/log. |
| T03 | Assets preparados dentro de Assets | PASS | 391 PNG preparados y 10 imágenes Source bajo `Assets/_FateInUSA/Art/Prepared/`. |
| T04 | Sprites importados correctamente | PASS | Importador aplicado; imagen y animación visibles en Game View. |
| T05 | Fachadas visibles | PASS | Fachadas modulares de Logan visibles en zonas residenciales, comerciales y callejón. |
| T06 | Proporciones de vehículos | PASS | Inspección visual en Game View: auto y camioneta a escala aparente coherente con José. Sin medición dimensional completa. |
| T07 | José en posición inicial | PASS | Inspector/escena: posición inicial `(1, 1.8, 0)`. |
| T08 | José camina | PASS | Movimiento con flechas/A-D observado en Play Mode. |
| T09 | José salta y aterriza | PASS | Salto con Espacio, caída por gravedad y regreso al piso observados. |
| T10 | José no atraviesa el piso | PASS | No atravesó el piso en el ciclo observado; no equivale a probar cada collider. |
| T11 | Alcanza las plataformas previstas | NO VERIFICADO | No se probó cada salto ni cada descanso. |
| T12 | Cámara sigue al jugador | PASS | Seguimiento observado durante movimiento horizontal y vertical dentro de la prueba. |
| T13 | Zona residencial recorrible | NO VERIFICADO | Vista y colisiones iniciales comprobadas, pero no se recorrió el tramo entero. |
| T14 | Zona comercial recorrible | NO VERIFICADO | La zona se visualiza; no se validó la ruta caminando/saltando. |
| T15 | Callejón recorrible | NO VERIFICADO | La zona se visualiza; no se probaron todos los saltos de techo. |
| T16 | Jugador llega a la salida | NO VERIFICADO | La activación se ensayó colocando a José en x=54 desde el Inspector; no caminó desde el inicio. |
| T17 | Aparece el mensaje de nivel completado | PASS | Unity registró `completion label bound: True; intro found: True`; captura 06 muestra el texto limpio. |
| T18 | La escena guarda | PASS | El generador guardó `Level01_BarrioLogan.unity`; log de éxito y archivo persistente comprobados. |
| T19 | Reabrir escena sin referencias faltantes | PASS | Se reabrió mediante Unity; jerarquía y arte cargaron, sin errores Missing Script/Reference observados. |
| T20 | Repetir importación sin duplicados | PASS | Segunda ejecución: 0 imports actualizados, 0 Tile assets creados y 0 actualizados. |

## Capturas reales de Unity

- `Docs/Screenshots/01_Logan_Residential_Scene.png`
- `Docs/Screenshots/02_Logan_Residential_Game.png`
- `Docs/Screenshots/03_Logan_Commercial.png`
- `Docs/Screenshots/04_Logan_Alley.png`
- `Docs/Screenshots/05_Jose_Gameplay.png`
- `Docs/Screenshots/06_Logan_LevelComplete.png`

La captura 06 es la prueba visual de la etiqueta final. La llegada desde el spawn mediante el recorrido jugable permanece sin verificar, por lo que este QA no declara el nivel completamente transitable.

## Alcance que falta

- Completar la ruta de principio a fin sin mover al jugador desde el Inspector.
- Probar todas las plataformas, bordes, saltos y aterrizajes.
- Ejecutar Unity Test Framework y un build independiente.
- Revisar la consola después de una sesión de juego completa y probar otras resoluciones.
