using System.Collections.Generic;
using UnityEngine;

public class InputHandler : MonoBehaviour
{
    // Controles normales
    private static readonly Dictionary<GameAction, KeyCode> normales = new()
    {
        { GameAction.Disparar, KeyCode.Space },
        { GameAction.Recargar, KeyCode.R },
        { GameAction.Escudo,   KeyCode.E },
        { GameAction.Hackeo,   KeyCode.Q }
    };

    // Durante hackeo — mismas teclas pero acciones intercambiadas
    // Space → Recargar, R → Hackeo, E → Disparar, Q → Escudo
    private static readonly Dictionary<GameAction, KeyCode> hackeados = new()
    {
        { GameAction.Disparar, KeyCode.E },      // E ahora dispara
        { GameAction.Recargar, KeyCode.Space },  // Space ahora recarga
        { GameAction.Escudo,   KeyCode.Q },      // Q ahora escuda
        { GameAction.Hackeo,   KeyCode.R }       // R ahora hackea
    };

    private bool hackeado = false;

    void Awake() => RestaurarControles();

    public void ActivarHackeo()
    {
        hackeado = true;
    }

    public void RestaurarControles()
    {
        hackeado = false;
    }

    public GameAction? ObtenerAccion()
    {
        // Lee con el mapa activo (normal o hackeado)
        var mapa = hackeado ? hackeados : normales;
        foreach (var par in mapa)
            if (Input.GetKeyDown(par.Value)) return par.Key;
        return null;
    }

    // La UI siempre muestra los controles NORMALES aunque estén hackeados
    // Así el jugador ve Space=Disparar pero en realidad dispara con E
    public Dictionary<GameAction, KeyCode> Controles() => normales;

    public bool EstaHackeado() => hackeado;
}