namespace SiagaBencana.Core
{
    public struct GameStateChanged { public GameState From; public GameState To; }
    /// <summary>Kejadian bencana bernama: gempa_mulai, gempa_berhenti, aftershock, air_masuk, air_puncak, level_start.</summary>
    public struct DisasterEventRaised { public string Name; }
    public struct ZoneEntered { public string Name; }
    public struct DecisionPresented { public int DecisionId; }
    public struct DecisionAnswered { public int DecisionId; public int OptionId; public bool Correct; }
    public struct PlayerDamaged { public float Amount; public string Source; }
    public struct UtilityTurnedOff { public string Kind; }
    public struct LevelFinished { public string Result; }
    public struct TipRequested { public string Text; public float Duration; }
}
