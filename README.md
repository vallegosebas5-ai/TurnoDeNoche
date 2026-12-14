# Turno de Noche

Juego en primera persona hecho en **Unity 6 (URP)**. Eres Tomás Arce, un limpiador nocturno de escenas del crimen: un cliente misterioso, «el Relojero», te llama a las 3 de la mañana con un trabajo. Tienes que limpiar la sangre, esconder las pruebas, ordenar todo y llevar los cuerpos a la camioneta **antes de que llegue la policía**.

![Menú](docs/menu_nuevo.png)

## Descargar y jugar (Windows)

Ve a **[Releases](../../releases)**, descarga el `.zip` de la última versión, descomprímelo y abre `Turno de Noche.exe`.
Si Windows muestra «Windows protegió su PC»: *Más información → Ejecutar de todas formas* (el juego no está firmado).

## Niveles

| # | Nivel | Lugar | Tiempo | Cuerpos |
|---|-------|-------|--------|---------|
| 1 | El contador | Departamento 3B, calle Marina 14 | 10 min | 1 |
| 2 | La Gaviota | Restaurante en el muelle 4 | 12 min | 2 |
| 3 | La casa del lago | Casa de dos pisos del comisario Ferrán | 11 min | 3 |

Nivel 3: apagón (tablero de luz), cuerpos que gotean (envolver con **R** o bolsas), huellas de barro (felpudo o cubrebotas), sangre oculta que solo se ve con linterna UV y una caja fuerte con combinación.

![Plano del nivel 3](docs/Nivel3_plano.png)

## Controles

| Tecla | Acción |
|-------|--------|
| WASD / Shift | Moverse / correr |
| Mouse | Mirar |
| 1 / 2 / 3 | Trapeador / esponja / bolsa de pruebas |
| Clic izquierdo (mantener) | Limpiar |
| E | Agarrar, usar, cargar cuerpo |
| R (mantener) | Envolver un cuerpo en una sábana |
| F | Linterna UV (si la compraste) |
| Tab | Tablet: tienda, habilidades y expediente |
| H | Ayuda de controles |
| M | Silenciar |
| Esc | Pausa |

## Progresión

- **Tienda**: linterna UV, carro de transporte, trapeador, esponja de microfibra, bolsas para cadáveres, cubrebotas…
- **Habilidades**: puntos por estrellas en cada nivel (Muñeca firme, Espalda fuerte, Sangre fría…).
- **Historia**: cada nivel esconde un documento secreto que conecta al Relojero, el comisario Ferrán y la hora 3:06.

## Abrir el proyecto en Unity

1. Clona o descarga este repositorio (*Code → Download ZIP*).
2. En **Unity Hub**: *Add → Add project from disk* y elige la carpeta.
3. Ábrelo con **Unity 6** (la primera vez tarda: Unity genera la carpeta `Library`).
4. Menú **Turno de Noche → Construir todos los niveles**.
5. Abre `Assets/TurnoDeNoche/MenuPrincipal.unity` y dale **Play**.

Para exportar: *File → Build Profiles → Windows → Build*.

## Encuesta

¿Jugaste? Califica el juego aquí: **[Encuesta para jugadores](https://docs.google.com/forms/d/e/1FAIpQLScYfNhGSm6n8OmiELJSAiePA_lpw2X_LKQKapjOh7rw1fit7g/viewform)**

## Estructura

```
Assets/TurnoDeNoche/
├── Scripts/     Juego (GameManager, PlayerController, Tienda, Habilidades, mecánicas del nivel 3…)
├── Editor/      LevelBuilder: construye las escenas de los niveles y el menú
├── Modelos/     Modelos FBX hechos en Blender + materiales.txt
└── Resources/   Voces de las llamadas (Piper TTS + filtro de teléfono)
```

Notas de cada versión en [LEEME.txt](LEEME.txt). Versión actual: **alfa 0.26**.
