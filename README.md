# MetroRunner3D (v1.1.2)

Prototipo jugable de un juego móvil 3D *endless runner* estilo Subway Surfers desarrollado en **Unity 6 LTS (`6000.7.1f1`)** con **C#**, orientado a **Android (Portrait)**.

## Características principales (v1.1.2)
- **Corredor 3D articulado:** Movimiento fluido en 3 carriles, salto con gravedad, deslizamiento/rodada y animaciones de brazos/piernas.
- **Controles duales:** Gestos táctiles (*swipes* arriba/abajo/izquierda/derecha) en Android y teclado (`WASD` / `Flechas` / `Espacio`) en PC.
- **Pista infinita optimizada:** *Object Pooling* (`TileSpawner.cs`) con rieles metálicos, edificios laterales, niebla atmosférica, barreras bajas/altas, trenes con faros y monedas giratorias.
- **Power-ups:**
  - **Imán:** Atrae monedas cercanas.
  - **Escudo:** Absorbe un choque contra obstáculos.
  - **Multiplicador x2:** Duplica la puntuación de distancia.
- **UI moderna y persistencia:** Pantalla de inicio con récord y monedas totales (`PlayerPrefs`), menú de **Pausa**, formulario de **Ajustes** (sonido procedural y sensibilidad de *swipe*), y pantalla de **Game Over** con insignia de nuevo récord.

## Estructura del proyecto
- `Assets/Scripts/` — Lógica de jugador, cámara, *pooling*, power-ups, audio y UI.
- `Assets/Prefabs/` — Monedas, barreras, trenes y power-ups.
- `Assets/Resources/Tiles/` — Bloques de pista modulares para *Object Pooling*.
- `Assets/Materials/` — Materiales URP diferenciados.
- `Assets/Scenes/MainScene.unity` — Escena principal lista para jugar.
- `Assets/Editor/MetroRunnerSetup.cs` — Herramienta de Editor (`MetroRunner > Build Scene and Prefabs` y `Build Android APK`).
