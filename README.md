# Vaqueritos Battle

Duelo de vaqueros por turnos en 3D, hecho en **Unity 6** con C#. El jugador se enfrenta a una IA que decide su jugada con **minimax con poda alfa-beta**: simula los siguientes turnos de los dos y elige la acción con mejor resultado.

![Inicio de la partida](docs/inicio.png)

## Cómo se juega

Los dos empiezan con **3 vidas y sin balas**. Cada turno, el jugador y la IA eligen una acción al mismo tiempo, sin saber la del otro:

| Acción   | Tecla   | Efecto                                                                 |
|----------|---------|------------------------------------------------------------------------|
| Recargar | `R`     | Suma una bala                                                          |
| Disparar | `Space` | Gasta una bala; si el rival no se cubrió, pierde una vida              |
| Escudo   | `E`     | Bloquea los disparos de ese turno; se rompe después de 4 golpes        |
| Hackeo   | `Q`     | Se carga al disparar (2 cargas); al rival le intercambia las teclas por unos turnos |

Gana quien deje al otro sin vidas.

![Jugador hackeado: los controles se intercambian](docs/hackeo.png)

## La IA: minimax con poda alfa-beta

`IAControler.cs` clona el estado de los dos vaqueros, prueba cada acción válida y explora los turnos siguientes alternando entre maximizar (IA) y minimizar (jugador). La poda alfa-beta descarta las ramas que ya no pueden mejorar el resultado, y una función de evaluación puntúa vidas, balas, escudo y carga de hackeo.

## Código

| Script                 | Qué hace                                                        |
|------------------------|-----------------------------------------------------------------|
| `GameManager.cs`       | Flujo de turnos y resolución simultánea de acciones             |
| `GameState.cs`         | Estado de cada vaquero: vidas, balas, escudo y hackeo           |
| `IAControler.cs`       | IA con minimax y poda alfa-beta                                 |
| `InputHandler.cs`      | Controles normales y controles intercambiados por el hackeo     |
| `UIManager.cs`         | Interfaz: vidas, balas, escudo y registro de cada turno         |
| `CharacterFeedback.cs` | Efectos visuales de cada acción (destellos de color, sacudida, muerte) |
| `BartenderNPC.cs`      | NPC del cantinero con rutina de animaciones                     |
| `RestartButton.cs`     | Reiniciar la partida                                            |

## Sobre este repositorio

Aquí está **el código del juego**. El proyecto completo de Unity no es público porque usa los paquetes **POLYGON Western** y **POLYGON Generic** de [Synty Studios](https://syntystore.com), cuya licencia no permite redistribuirlos. Los personajes y las animaciones son de [Mixamo](https://www.mixamo.com).
