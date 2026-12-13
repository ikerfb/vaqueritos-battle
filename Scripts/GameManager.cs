using System.Collections;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [Header("Referencias")]
    public UIManager ui;
    public AIController ai;
    public InputHandler input;
    public CharacterFeedback feedbackJugador;
    public CharacterFeedback feedbackIA;

    private CombatantState jugador = new CombatantState();
    private CombatantState ia = new CombatantState();
    private bool esperando = false;
    private bool terminado = false;

    void Start()
    {
        RefrescarUI();
        ui.Log("¡VAQUERITOS BATTLE!\nAmbos empiezan sin balas.\nElige tu accion.");
        esperando = true;
    }

    void Update()
    {
        if (terminado || !esperando) return;

        GameAction? accion = input.ObtenerAccion();
        if (accion == null) return;

        if (!AccionValida(accion.Value, jugador))
        {
            ui.Log($"No puedes hacer eso. ({accion.Value} no disponible)");
            return;
        }

        esperando = false;
        GameAction accionIA = ai.ElegirAccion(ia, jugador);
        StartCoroutine(ResolverTurno(accion.Value, accionIA));
    }

    private IEnumerator ResolverTurno(GameAction accionJugador, GameAction accionIA)
    {
        bool jugadorYaEstabaHackeado = jugador.hackeoActivo;
        bool iaYaEstabaHackeada = ia.hackeoActivo;

        // FIX: el escudo solo dura 1 turno — se desactiva al inicio del siguiente
        // pero NO pierde hits, solo se desactiva
        jugador.escudoActivo = false;
        ia.escudoActivo = false;

        // Activar escudo solo si el jugador lo eligió este turno
        if (accionJugador == GameAction.Escudo && jugador.EscudoDisponible())
        {
            jugador.escudoActivo = true;
            feedbackJugador?.MostrarEscudo();
        }
        if (accionIA == GameAction.Escudo && ia.EscudoDisponible())
        {
            ia.escudoActivo = true;
            feedbackIA?.MostrarEscudo();
        }

        // Resolver acciones
        string logJ = ResolverAccion(accionJugador, jugador, ia, feedbackJugador, feedbackIA);
        string logIA = ResolverAccion(accionIA, ia, jugador, feedbackIA, feedbackJugador);

        // Aplicar hackeo
        if (accionJugador == GameAction.Hackeo && jugador.PuedeHackear())
        {
            ia.hackeoActivo = true;
            ia.turnosHackeoRestantes = 2;
            jugador.cargaHackeo = 0;
            feedbackJugador?.MostrarHackeo();
            feedbackIA?.MostrarHackeo();
        }
        if (accionIA == GameAction.Hackeo && ia.PuedeHackear())
        {
            jugador.hackeoActivo = true;
            jugador.turnosHackeoRestantes = 2;
            ia.cargaHackeo = 0;
            input.ActivarHackeo();
            feedbackIA?.MostrarHackeo();
            feedbackJugador?.MostrarHackeo();
        }

        // Decrementar hackeo solo si ya estaba activo
        if (jugadorYaEstabaHackeado)
        {
            jugador.turnosHackeoRestantes--;
            if (jugador.turnosHackeoRestantes <= 0)
            {
                jugador.hackeoActivo = false;
                input.RestaurarControles();
            }
        }
        if (iaYaEstabaHackeada)
        {
            ia.turnosHackeoRestantes--;
            if (ia.turnosHackeoRestantes <= 0)
                ia.hackeoActivo = false;
        }

        RefrescarUI();
        ui.Log($"Tu: {logJ}\nIA: {logIA}");
        yield return new WaitForSeconds(1f);

        if (VerificarFin()) yield break;

        ui.Log($"Tu: {logJ}\nIA: {logIA}\n\nTu turno.");
        esperando = true;
    }

    private string ResolverAccion(GameAction accion, CombatantState atacante,
                                   CombatantState defensor,
                                   CharacterFeedback fbA, CharacterFeedback fbD)
    {
        switch (accion)
        {
            case GameAction.Disparar:
                if (atacante.balas <= 0)
                    return "intento disparar sin balas.";

                atacante.balas--;
                atacante.cargaHackeo = Mathf.Min(atacante.cargaHackeo + 1, 2);
                fbA?.MostrarDisparo();

                if (defensor.escudoActivo)
                {
                    // Solo resta hit si el escudo está activo este turno
                    defensor.escudoHits++;
                    fbD?.MostrarEscudo();
                    if (defensor.escudoHits >= 4)
                    {
                        defensor.escudoActivo = false;
                        return "disparo bloqueado. Escudo ROTO.";
                    }
                    return $"disparo bloqueado. ({4 - defensor.escudoHits} hits restantes al escudo)";
                }

                // Sin escudo activo este turno — recibe daño directo
                defensor.vidas = Mathf.Max(defensor.vidas - 1, 0);
                defensor.cargaHackeo = 0;
                fbD?.MostrarDisparo();
                if (defensor.vidas <= 0) fbD?.MostrarMuerte();
                return $"disparo exitoso. ({defensor.vidas} vidas restantes)";

            case GameAction.Recargar:
                atacante.balas = Mathf.Min(atacante.balas + 1, 6);
                fbA?.MostrarRecarga();
                return $"recargo. Balas: {atacante.balas}";

            case GameAction.Escudo:
                return $"activo escudo. ({4 - jugador.escudoHits} hits restantes)";

            case GameAction.Hackeo:
                if (!atacante.PuedeHackear())
                    return "intento hackear sin carga.";
                return "HACKEO activado. Controles rivales mezclados 2 turnos.";
        }
        return "";
    }

    private bool AccionValida(GameAction accion, CombatantState estado)
    {
        return accion switch
        {
            GameAction.Disparar => estado.balas > 0,
            GameAction.Recargar => true,
            GameAction.Escudo => estado.EscudoDisponible(),
            GameAction.Hackeo => estado.PuedeHackear(),
            _ => false
        };
    }

    private bool VerificarFin()
    {
        if (jugador.vidas <= 0)
        {
            ui.Log("DERROTA. La IA gano.");
            ui.MostrarFin(false);
            terminado = true; return true;
        }
        if (ia.vidas <= 0)
        {
            ui.Log("VICTORIA. Derrotaste a la IA.");
            ui.MostrarFin(true);
            terminado = true; return true;
        }
        return false;
    }

    private void RefrescarUI() =>
        ui.Actualizar(jugador, ia, input.Controles(), input.EstaHackeado());
}