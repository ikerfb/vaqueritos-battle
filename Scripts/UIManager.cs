using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{
    [Header("Jugador")]
    public TextMeshProUGUI txtVidasJugador;
    public TextMeshProUGUI txtBalasJugador;
    public TextMeshProUGUI txtEscudoJugador;
    public TextMeshProUGUI txtHackeoJugador;

    [Header("IA")]
    public TextMeshProUGUI txtVidasIA;
    public TextMeshProUGUI txtBalasIA;
    public TextMeshProUGUI txtEscudoIA;
    public TextMeshProUGUI txtHackeoIA;

    [Header("Centro")]
    public TextMeshProUGUI txtLog;
    public TextMeshProUGUI txtControles;

    [Header("Paneles")]
    public GameObject panelHackeoAviso;
    public GameObject panelVictoria;
    public GameObject panelDerrota;

    public void Actualizar(CombatantState jug, CombatantState ia,
                           Dictionary<GameAction, KeyCode> controles, bool hackeado)
    {
        // ── VIDAS ──────────────────────────────────────────────
        // Verde = 3 vidas, Amarillo = 2, Rojo = 1
        txtVidasJugador.text = $"TU  {Corazones(jug.vidas)}";
        txtVidasJugador.color = ColorVidas(jug.vidas);

        txtVidasIA.text = $"IA  {Corazones(ia.vidas)}";
        txtVidasIA.color = ColorVidas(ia.vidas);

        // ── BALAS ──────────────────────────────────────────────
        // Blanco normal, rojo si no tiene balas
        txtBalasJugador.text = $"Balas: {Balas(jug.balas)}";
        txtBalasJugador.color = jug.balas == 0 ? Color.red : Color.white;

        txtBalasIA.text = $"Balas IA: {Balas(ia.balas)}";
        txtBalasIA.color = ia.balas == 0 ? Color.red : Color.white;

        // ── ESCUDO ─────────────────────────────────────────────
        // Azul activo, gris disponible, rojo roto
        txtEscudoJugador.text = EscudoTexto(jug);
        txtEscudoJugador.color = ColorEscudo(jug);

        txtEscudoIA.text = EscudoTextoIA(ia);
        txtEscudoIA.color = ColorEscudo(ia);

        // ── HACKEO ─────────────────────────────────────────────
        // Verde listo, amarillo cargando, rojo hackeado
        txtHackeoJugador.text = HackeoTexto(jug);
        txtHackeoJugador.color = ColorHackeo(jug);

        txtHackeoIA.text = HackeoTextoIA(ia);
        txtHackeoIA.color = ColorHackeo(ia);

        // ── CONTROLES ──────────────────────────────────────────
        if (hackeado)
        {
            txtControles.text = "<color=red>HACKEO ACTIVO\nLos controles no son lo que parecen</color>\n";
            txtControles.color = Color.white;
        }
        else
        {
            string ctrl = "<color=yellow>Controles:</color>\n";
            ctrl += $"  Disparar: <b>Space</b>\n";
            ctrl += $"  Recargar: <b>R</b>\n";
            ctrl += $"  Escudo:   <b>E</b>\n";
            ctrl += $"  Hackeo:   <b>Q</b>";
            txtControles.text = ctrl;
            txtControles.color = Color.white;
        }

        panelHackeoAviso.SetActive(hackeado);
    }

    // ── HELPERS VIDAS ──────────────────────────────────────────
    private string Corazones(int v) => new string('O', v) + new string('X', 3 - v);

    private Color ColorVidas(int v)
    {
        if (v == 3) return Color.green;
        if (v == 2) return Color.yellow;
        return Color.red;
    }

    // ── HELPERS BALAS ──────────────────────────────────────────
    private string Balas(int b) => new string('|', b) + new string('.', 6 - b);

    // ── HELPERS ESCUDO ─────────────────────────────────────────
    private string EscudoTexto(CombatantState s)
    {
        if (!s.EscudoDisponible()) return "Escudo: ROTO";
        if (s.escudoActivo) return $"Escudo: ACTIVO ({4 - s.escudoHits} hits)";
        return $"Escudo: listo ({4 - s.escudoHits} hits)";
    }

    private string EscudoTextoIA(CombatantState s)
    {
        if (!s.EscudoDisponible()) return "Escudo IA: ROTO";
        if (s.escudoActivo) return $"Escudo IA: ACTIVO ({4 - s.escudoHits} hits)";
        return $"Escudo IA: listo ({4 - s.escudoHits} hits)";
    }

    private Color ColorEscudo(CombatantState s)
    {
        if (!s.EscudoDisponible()) return Color.red;
        if (s.escudoActivo) return new Color(0.3f, 0.7f, 1f);  // azul claro
        return Color.gray;
    }

    // ── HELPERS HACKEO ─────────────────────────────────────────
    private string HackeoTexto(CombatantState s)
    {
        if (s.hackeoActivo) return $"HACKEADO! {s.turnosHackeoRestantes} turnos";
        if (s.PuedeHackear()) return "Hackeo [##] LISTO!";
        return $"Hackeo [{new string('#', s.cargaHackeo)}{new string('.', 2 - s.cargaHackeo)}]";
    }

    private string HackeoTextoIA(CombatantState s)
    {
        if (s.hackeoActivo) return $"IA HACKEADA! {s.turnosHackeoRestantes} turnos";
        if (s.PuedeHackear()) return "Hackeo IA [##] LISTO!";
        return $"Hackeo IA [{new string('#', s.cargaHackeo)}{new string('.', 2 - s.cargaHackeo)}]";
    }

    private Color ColorHackeo(CombatantState s)
    {
        if (s.hackeoActivo) return Color.red;
        if (s.PuedeHackear()) return Color.green;
        return Color.yellow;
    }

    // ── FIN ────────────────────────────────────────────────────
    public void Log(string msg) => txtLog.text = msg;

    public void MostrarFin(bool victoria)
    {
        panelVictoria.SetActive(victoria);
        panelDerrota.SetActive(!victoria);
    }
}