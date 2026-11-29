using System;
using System.Collections.Generic;

namespace SiagaBencana.Data
{
    // Field publik snake_case = nama kolom database (GDD 11.1), agar JsonUtility memetakan langsung.
    [Serializable] public class PlayerModel { public int player_id; public string username; public string password_hash; public string created_at; public int total_stars; }
    [Serializable] public class DisasterModel { public int disaster_id; public string name; public string description; }
    [Serializable] public class LevelModel { public int level_id, disaster_id, chapter_no, level_no; public string name; public int time_limit_sec, difficulty, unlock_requirement; }
    [Serializable] public class ProgressModel { public int progress_id, player_id, level_id, best_stars, best_time_sec, attempts, is_completed; }
    [Serializable] public class ItemModel { public int item_id; public string name; public int weight; public string category; public int score_value; public string educational_note; }
    [Serializable] public class LevelItemModel { public int level_id, item_id, is_recommended; }
    [Serializable] public class NpcModel { public int npc_id; public string type; public float speed_modifier; public int rescue_points; }
    [Serializable] public class LevelNpcModel { public int level_npc_id, level_id, npc_id; public string spawn_position; }
    [Serializable] public class DecisionPointModel { public int decision_id, level_id; public string scenario_text, trigger_type, trigger_value; }
    [Serializable] public class DecisionOptionModel { public int option_id, decision_id; public string option_text; public int is_correct, hp_effect, time_effect, score_effect; public string feedback_text; }
    [Serializable] public class PlaySessionModel
    {
        public int session_id, player_id, level_id; public string mode, started_at, ended_at;
        public int final_hp, npcs_saved, final_score, stars_earned; public string result;
        public float peak_panic; // kolom tambahan (GDD_CELAH #3) untuk badge "Tenang Dalam Tekanan"
    }
    [Serializable] public class SessionDecisionModel { public int session_decision_id, session_id, option_id, answered_at_sec; }
    [Serializable] public class SessionItemModel { public int session_id, item_id; }
    [Serializable] public class BadgeModel { public int badge_id; public string name, description, requirement; }
    [Serializable] public class PlayerBadgeModel { public int player_id, badge_id; public string earned_at; }
    [Serializable] public class EncyclopediaEntryModel { public int entry_id, disaster_id; public string title, content, source; }
    [Serializable] public class PlayerEntryModel { public int player_id, entry_id; public string unlocked_at; }

    // Konten pendukung di luar 17 tabel (briefing/parameter level dan tips Kak Siaga).
    [Serializable] public class LevelExtraModel
    {
        public int level_id; public string title, situation, location, goal;
        public float intro_delay_sec; public float[] aftershock_at_sec; public float quake_duration_sec;
        public int night, rain; public float flood_rise_sec, flood_peak_m;
    }
    [Serializable] public class TipModel { public int level_id; public string event_name; public float delay_sec; public string text; }

    [Serializable] public class Wrap<T> { public List<T> items = new List<T>(); }

    /// <summary>Isi file simpan (tabel data pemain).</summary>
    [Serializable]
    public class SaveFile
    {
        public int version = 1;
        public int next_progress_id = 1, next_session_id = 1, next_session_decision_id = 1;
        public List<PlayerModel> players = new List<PlayerModel>();
        public List<ProgressModel> player_progress = new List<ProgressModel>();
        public List<PlaySessionModel> play_sessions = new List<PlaySessionModel>();
        public List<SessionDecisionModel> session_decisions = new List<SessionDecisionModel>();
        public List<SessionItemModel> session_items = new List<SessionItemModel>();
        public List<PlayerBadgeModel> player_badges = new List<PlayerBadgeModel>();
        public List<PlayerEntryModel> player_entries = new List<PlayerEntryModel>();
    }
}
