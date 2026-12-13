using UnityEngine;

public enum GameAction { Disparar, Recargar, Escudo, Hackeo }

[System.Serializable]
public class CombatantState
{
    public int vidas = 3;
    public int balas = 0;
    public int escudoHits = 0;       // cuántas veces ha sido golpeado el escudo (max 4)
    public bool escudoActivo = false; // solo true el turno que lo activas
    public int cargaHackeo = 0;       // 0, 1 o 2. Al llegar a 2 puede hackear
    public bool hackeoActivo = false;
    public int turnosHackeoRestantes = 0;

    public bool PuedeDisparar() => balas > 0;
    public bool PuedeHackear() => cargaHackeo >= 2;
    public bool EscudoDisponible() => escudoHits < 4;  // se rompe tras 4 golpes

    public CombatantState Clonar() => new CombatantState
    {
        vidas = vidas,
        balas = balas,
        escudoHits = escudoHits,
        escudoActivo = escudoActivo,
        cargaHackeo = cargaHackeo,
        hackeoActivo = hackeoActivo,
        turnosHackeoRestantes = turnosHackeoRestantes
    };
}