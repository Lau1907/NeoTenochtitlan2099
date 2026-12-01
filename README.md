# Neo-Tenochtitlán 2099

Videojuego educativo y lógico en 2D desarrollado en **Unity 6 (URP 2D)** para la materia de **Creación de Videojuegos (Recuperación 1 — Unidad 2)**.

## Descripción del Juego
En el año 2099, la ciudad cibernética de **Neo-Tenochtitlán** ha sufrido una caída en su red energética de obsidiana. Controlas al **Ciber-Jaguar**, encargado de recorrer los canales de neón, depurar drones corruptos del Firewall y reconectar el reactor lógico de Quetzalcóatl.

### Estructura de Niveles
1. **Nivel 1 — Exploración (*Canales de Neón*):** Tutorial interactivo guiado paso a paso (movimiento, salto, sincronización con terminal holográfica y recolección de Núcleos de Jade) sin penalizaciones.
2. **Nivel 2 — Zona de Fuego (*Cielo de Obsidiana*):** Defensa con munición limitada visible en el HUD. Debes disparar únicamente a los drones con conceptos/amenazas válidas; fallar activa una mini-pausa educativa con pista.
3. **Nivel 3 — Puzzle (*Reactor de Quetzalcóatl*):** Rompecabezas lógico sin presión de tiempo donde debes rotar y alinear las fases de un proceso computacional para que la energía fluya del **Nodo A** al **Nodo B**.

## Controles
- **Movimiento (Nivel 1 y 2):** `A` / `D` o `Flechas Izquierda / Derecha`
- **Salto (Nivel 1):** `Espacio` o `W` / `Flecha Arriba`
- **Interactuar (Nivel 1):** `E`
- **Disparar Pulso de Plasma (Nivel 2):** `Espacio` o `Clic Izquierdo`
- **Rotar Nodos del Circuito (Nivel 3):** `Clic Izquierdo` sobre cada pieza
- **Pausa:** `ESC` o botón superior derecho en pantalla

## Enlace al Build WebGL
- **itch.io:** *(Coloca aquí tu enlace público tras compilar WebGL)*

## Instrucciones para Abrir y Generar las Escenas en Unity
1. Abre tu proyecto **Unity 6 (2D URP)** (`NeoTenochtitlan2099`).
2. Copia la carpeta `Assets/` de este paquete dentro de la raíz de tu proyecto (reemplazando o combinando carpetas).
3. Espera a que Unity compile los scripts. Si aparece la ventana de **TMP Importer**, haz clic en **Import TMP Essentials**.
4. En el menú superior de Unity, ve a:
   `NeoTenochtitlan -> 1. Construir TODO el Juego (Menu + 3 Niveles)`
5. Se generarán y guardarán automáticamente las 4 escenas en `Assets/Scenes/` (`MenuPrincipal`, `Nivel1_Exploracion`, `Nivel2_ZonaFuego`, `Nivel3_Puzzle`) y se registrarán en **Build Profiles / Build Settings**.
6. Abre `Assets/Scenes/MenuPrincipal.unity` y presiona **Play**.

## Créditos y Licencias de Recursos
- **Desarrollo, Diseño y Programación:** Laura Berenice Tapia Cid
- **Motor Gráfico:** Unity 6 (Universal Render Pipeline 2D)
- **Arte Visual (Sprites):** Generados proceduralmente en tiempo de edición/ejecución mediante `Texture2D` en C# (licencia propia / dominio del proyecto).
- **Audio y Música:** Generados proceduralmente mediante síntesis de ondas (`AudioClip.Create`) en `AudioSintetizador.cs` (sin dependencias externas con derechos de autor).
