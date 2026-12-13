using System;
using UnityEngine;

public class AIController : MonoBehaviour
{
    private const int PROFUNDIDAD = 4;

    public GameAction ElegirAccion(CombatantState ia, CombatantState jugador)
    {
        if (ia.PuedeHackear()) return GameAction.Hackeo;

        GameAction mejor = GameAction.Recargar;
        int mejorPuntaje = int.MinValue;

        foreach (GameAction accion in Enum.GetValues(typeof(GameAction)))
        {
            if (!AccionValida(accion, ia)) continue;

            var iaC = ia.Clonar();
            var jC = jugador.Clonar();
            AplicarAccion(accion, iaC, jC);

            int p = AlphaBeta(iaC, jC, PROFUNDIDAD - 1, int.MinValue, int.MaxValue, false);
            if (p > mejorPuntaje) { mejorPuntaje = p; mejor = accion; }
        }
        return mejor;
    }

    private int AlphaBeta(CombatantState ia, CombatantState jug, int prof, int alpha, int beta, bool maxim)
    {
        if (prof == 0 || ia.vidas <= 0 || jug.vidas <= 0) return Evaluar(ia, jug);

        if (maxim)
        {
            int max = int.MinValue;
            foreach (GameAction a in Enum.GetValues(typeof(GameAction)))
            {
                if (!AccionValida(a, ia)) continue;
                var iaC = ia.Clonar(); var jC = jug.Clonar();
                AplicarAccion(a, iaC, jC);
                int e = AlphaBeta(iaC, jC, prof - 1, alpha, beta, false);
                max = Mathf.Max(max, e); alpha = Mathf.Max(alpha, e);
                if (beta <= alpha) break;
            }
            return max;
        }
        else
        {
            int min = int.MaxValue;
            foreach (GameAction a in Enum.GetValues(typeof(GameAction)))
            {
                if (!AccionValida(a, jug)) continue;
                var iaC = ia.Clonar(); var jC = jug.Clonar();
                AplicarAccion(a, jC, iaC);
                int e = AlphaBeta(iaC, jC, prof - 1, alpha, beta, true);
                min = Mathf.Min(min, e); beta = Mathf.Min(beta, e);
                if (beta <= alpha) break;
            }
            return min;
        }
    }

    private int Evaluar(CombatantState ia, CombatantState jug)
    {
        if (ia.vidas <= 0) return -10000;
        if (jug.vidas <= 0) return 10000;

        int p = 0;

        p += (ia.vidas - jug.vidas) * 500;
        if (jug.vidas == 1) p += 300;
        if (ia.vidas == 1) p -= 300;

        p += (ia.balas - jug.balas) * 30;
        if (ia.balas > 0) p += 40;
        if (jug.balas > 0) p -= 40;
        if (ia.balas >= 3) p += 50;
        if (jug.balas >= 3) p -= 50;

        if (ia.escudoActivo) p += 80;
        if (jug.escudoActivo) p -= 80;
        if (ia.escudoHits >= 3) p -= 40;
        if (jug.escudoHits >= 3) p += 40;
        if (!ia.EscudoDisponible()) p -= 60;
        if (!jug.EscudoDisponible()) p += 60;

        if (ia.PuedeHackear()) p += 500;
        if (jug.PuedeHackear()) p -= 500;
        p += ia.cargaHackeo * 15;
        p -= jug.cargaHackeo * 15;

        if (jug.hackeoActivo)
        {
            p += 80;
            p += jug.turnosHackeoRestantes * 30;
        }
        if (ia.hackeoActivo)
        {
            p -= 80;
            p -= ia.turnosHackeoRestantes * 30;
        }

        if (ia.balas > 0 && !jug.escudoActivo && jug.vidas == 1) p += 400;
        if (jug.balas > 0 && !ia.escudoActivo && ia.vidas == 1) p -= 400;
        if (ia.vidas == 1 && jug.balas > 0 && ia.EscudoDisponible()) p += 150;
        if (ia.vidas == 1 && jug.vidas == 1 && ia.balas > 0) p += 200;

        return p;
    }

    public bool AccionValida(GameAction a, CombatantState s) => a switch
    {
        GameAction.Disparar => s.PuedeDisparar(),
        GameAction.Recargar => true,
        GameAction.Escudo => s.EscudoDisponible(),
        GameAction.Hackeo => s.PuedeHackear(),
        _ => false
    };

    public void AplicarAccion(GameAction accion, CombatantState atacante, CombatantState defensor)
    {
        if (atacante.turnosHackeoRestantes > 0)
        {
            atacante.turnosHackeoRestantes--;
            if (atacante.turnosHackeoRestantes <= 0) atacante.hackeoActivo = false;
        }

        switch (accion)
        {
            case GameAction.Disparar:
                atacante.balas--;
                atacante.cargaHackeo = Mathf.Min(atacante.cargaHackeo + 1, 2);
                if (defensor.escudoActivo)
                {
                    defensor.escudoHits++;
                    if (defensor.escudoHits >= 4) defensor.escudoActivo = false;
                }
                else
                {
                    defensor.vidas--;
                    defensor.cargaHackeo = 0;
                }
                break;

            case GameAction.Recargar:
                atacante.balas = Mathf.Min(atacante.balas + 1, 6);
                break;

            case GameAction.Escudo:
                atacante.escudoActivo = true;
                break;

            case GameAction.Hackeo:
                defensor.hackeoActivo = true;
                defensor.turnosHackeoRestantes = 2;
                atacante.cargaHackeo = 0;
                break;
        }
    }
}