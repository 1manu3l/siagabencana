using System.Collections.Generic;
using SiagaBencana.Core;
using UnityEngine;

namespace SiagaBencana.Gameplay
{
    public interface IInteractable
    {
        string Prompt { get; }
        Vector3 Position { get; }
        bool CanInteract(PlayerController p);
        void Interact(PlayerController p);
    }

    public static class InteractableRegistry
    {
        public static readonly List<IInteractable> All = new List<IInteractable>();
        public static void Clear() { All.Clear(); }
        public static IInteractable Nearest(Vector3 pos, float range, PlayerController p)
        {
            IInteractable best = null; float bd = range * range;
            for (int i = 0; i < All.Count; i++)
            {
                var it = All[i]; if (it == null || !it.CanInteract(p)) continue;
                var d = it.Position - pos; d.y = 0f; float sq = d.sqrMagnitude;
                if (sq < bd) { bd = sq; best = it; }
            }
            return best;
        }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] private static void Init() { All.Clear(); }
    }

    /// <summary>Saklar listrik/MCB atau katup gas. Mematikan listrik menetralkan zona bahaya listrik banjir.</summary>
    public class SwitchInteractable : MonoBehaviour, IInteractable
    {
        public string Kind = "listrik"; public bool IsOff { get; private set; }
        public Renderer Lamp;
        public string Prompt => Kind == "gas" ? "E  Tutup katup gas" : "E  Matikan listrik (MCB)";
        public Vector3 Position => transform.position;
        private void OnEnable() { InteractableRegistry.All.Add(this); }
        private void OnDisable() { InteractableRegistry.All.Remove(this); }
        public bool CanInteract(PlayerController p) => !IsOff;
        public void Interact(PlayerController p)
        {
            IsOff = true;
            if (Lamp != null) Lamp.sharedMaterial = MaterialLibrary.Toon(Palette.Safe, 0.2f, Palette.Safe * 0.6f);
            AudioManager.Instance.PlayAt(Sfx.Click, transform.position);
            EventBus.Publish(new UtilityTurnedOff { Kind = Kind });
            p.Stats.ReducePanic(5f);
        }
    }

    /// <summary>Barang berharga (pengecoh) yang menggoda pemain mengambilnya (dilema L1).</summary>
    public class PickupInteractable : MonoBehaviour, IInteractable
    {
        public Data.ItemModel Item; public bool Taken;
        public string Prompt => "E  Ambil barang berharga";
        public Vector3 Position => transform.position;
        private void OnEnable() { InteractableRegistry.All.Add(this); }
        private void OnDisable() { InteractableRegistry.All.Remove(this); }
        public bool CanInteract(PlayerController p) => !Taken;
        public void Interact(PlayerController p)
        {
            Taken = true; gameObject.SetActive(false);
            if (Item != null && p.Bag.CanAdd(Item)) p.Bag.Add(Item);
            if (Item != null) p.Bag.CarriedAtStart.Add(Item);
            LevelManager.Instance?.AddTimePenalty(10f);
            AudioManager.Instance.Play(Sfx.Pickup);
            EventBus.Publish(new TipRequested { Text = "Barang bisa diganti, nyawa tidak. Waktumu terbuang!", Duration = 4f });
        }
    }

    /// <summary>Lift: berbahaya saat gempa (LO4). Memakainya menghentikan lift dan melukai pemain.</summary>
    public class LiftInteractable : MonoBehaviour, IInteractable
    {
        public bool Used;
        public string Prompt => "E  Naik lift";
        public Vector3 Position => transform.position;
        private void OnEnable() { InteractableRegistry.All.Add(this); }
        private void OnDisable() { InteractableRegistry.All.Remove(this); }
        public bool CanInteract(PlayerController p) => !Used;
        public void Interact(PlayerController p)
        {
            Used = true;
            p.Stats.Damage(25f * p.Stats.DamageMult, "lift"); p.Stats.AddPanic(20f);
            LevelManager.Instance?.AddTimePenalty(15f);
            AudioManager.Instance.Play(Sfx.Impact);
            EventBus.Publish(new TipRequested { Text = "Lift berhenti mendadak! Jangan pakai lift saat gempa. Gunakan tangga darurat.", Duration = 5f });
        }
    }

    /// <summary>Volume perlindungan (kolong meja kokoh) untuk Drop, Cover, Hold On.</summary>
    public class CoverVolume : MonoBehaviour
    {
        public Bounds Area; public Collider Top;
        public static readonly List<CoverVolume> All = new List<CoverVolume>();
        private void OnEnable() { All.Add(this); }
        private void OnDisable() { All.Remove(this); }
        public static bool IsCovered(Vector3 pos) { for (int i = 0; i < All.Count; i++) if (All[i].Area.Contains(new Vector3(pos.x, All[i].Area.center.y, pos.z)) && Mathf.Abs(pos.y - (All[i].Area.center.y - All[i].Area.extents.y)) < 1.2f) return true; return false; }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] private static void Init() { All.Clear(); }
    }
}
