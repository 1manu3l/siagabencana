using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace SiagaBencana.Data
{
    /// <summary>Tabel konten (diisi dari JSON seed di StreamingAssets/Seed pada setiap peluncuran; idempoten).</summary>
    public class ContentStore
    {
        public List<DisasterModel> Disasters = new List<DisasterModel>();
        public List<LevelModel> Levels = new List<LevelModel>();
        public List<ItemModel> Items = new List<ItemModel>();
        public List<LevelItemModel> LevelItems = new List<LevelItemModel>();
        public List<NpcModel> Npcs = new List<NpcModel>();
        public List<LevelNpcModel> LevelNpcs = new List<LevelNpcModel>();
        public List<DecisionPointModel> DecisionPoints = new List<DecisionPointModel>();
        public List<DecisionOptionModel> DecisionOptions = new List<DecisionOptionModel>();
        public List<BadgeModel> Badges = new List<BadgeModel>();
        public List<EncyclopediaEntryModel> Entries = new List<EncyclopediaEntryModel>();
        public List<LevelExtraModel> Extras = new List<LevelExtraModel>();
        public List<TipModel> Tips = new List<TipModel>();
    }

    public static class Seeder
    {
        public static ContentStore Seed()
        {
            var c = new ContentStore();
            c.Disasters = Read<DisasterModel>("disasters.json");
            c.Levels = Read<LevelModel>("levels.json");
            c.Items = Read<ItemModel>("items.json");
            c.LevelItems = Read<LevelItemModel>("level_items.json");
            c.Npcs = Read<NpcModel>("npcs.json");
            c.LevelNpcs = Read<LevelNpcModel>("level_npcs.json");
            c.DecisionPoints = Read<DecisionPointModel>("decision_points.json");
            c.DecisionOptions = Read<DecisionOptionModel>("decision_options.json");
            c.Badges = Read<BadgeModel>("badges.json");
            c.Entries = Read<EncyclopediaEntryModel>("encyclopedia_entries.json");
            c.Extras = Read<LevelExtraModel>("level_extras.json");
            c.Tips = Read<TipModel>("tips.json");
            return c;
        }

        private static List<T> Read<T>(string file)
        {
            try
            {
                var path = Path.Combine(Application.streamingAssetsPath, "Seed", file);
                if (!File.Exists(path)) { Debug.LogError("[Siaga] Seed hilang: " + path); return new List<T>(); }
                var w = JsonUtility.FromJson<Wrap<T>>(File.ReadAllText(path));
                return w != null && w.items != null ? w.items : new List<T>();
            }
            catch (Exception e) { Debug.LogError("[Siaga] Gagal seed " + file + ": " + e.Message); return new List<T>(); }
        }
    }
}
