using System.Collections.Generic;
using SiagaBencana.Core;
using SiagaBencana.Data;

namespace SiagaBencana.Gameplay
{
    /// <summary>Tas siaga: kapasitas berbobot, efek item (config), konsumsi item saat bermain, dan evaluasi untuk skor/debrief.</summary>
    public class BagInventory
    {
        public readonly List<ItemModel> Items = new List<ItemModel>();
        public readonly List<ItemModel> CarriedAtStart = new List<ItemModel>();
        public int Capacity { get; }
        private readonly GameConfig _cfg;
        public BagInventory(GameConfig cfg) { _cfg = cfg; Capacity = cfg.player.bagCapacity; }

        public int Weight { get { int w = 0; foreach (var i in Items) w += i.weight; return w; } }
        public bool CanAdd(ItemModel it) => Weight + it.weight <= Capacity && !Items.Exists(x => x.item_id == it.item_id);
        public bool Add(ItemModel it) { if (!CanAdd(it)) return false; Items.Add(it); return true; }
        public void Remove(ItemModel it) { Items.RemoveAll(x => x.item_id == it.item_id); }
        public bool Has(int itemId) => Items.Exists(x => x.item_id == itemId);
        public void Snapshot() { CarriedAtStart.Clear(); CarriedAtStart.AddRange(Items); }
        public float Slowdown(float perWeight) => 1f - perWeight * Weight;

        public ItemEffectCfg EffectOf(int itemId) { foreach (var e in _cfg.itemEffects) if (e.itemId == itemId) return e; return null; }
        public bool HasEffect(string type) { foreach (var it in Items) { var e = EffectOf(it.item_id); if (e != null && e.type == type) return true; } return false; }
        public float EffectValue(string type, float fallback) { foreach (var it in Items) { var e = EffectOf(it.item_id); if (e != null && e.type == type) return e.value; } return fallback; }

        public int Score() { int s = 0; foreach (var i in CarriedAtStart) s += i.score_value; return s; }
        public int DecoyCount() { int c = 0; foreach (var i in CarriedAtStart) if (i.category == "pengecoh") c++; return c; }

        public List<ItemModel> MissingEssentials(List<LevelItemView> pool)
        {
            var m = new List<ItemModel>();
            foreach (var v in pool) if (v.Item.category == "esensial" && !CarriedAtStart.Exists(x => x.item_id == v.Item.item_id)) m.Add(v.Item);
            return m;
        }
        public bool IsPerfect(List<LevelItemView> pool) => DecoyCount() == 0 && MissingEssentials(pool).Count == 0;

        /// <summary>Skor tas maksimum (knapsack 0/1) untuk menentukan skor maksimum level.</summary>
        public static int MaxBagScore(List<LevelItemView> pool, int capacity)
        {
            var dp = new int[capacity + 1];
            foreach (var v in pool)
            {
                if (v.Item.score_value <= 0) continue;
                for (int c = capacity; c >= v.Item.weight; c--) dp[c] = System.Math.Max(dp[c], dp[c - v.Item.weight] + v.Item.score_value);
            }
            return dp[capacity];
        }
    }
}
