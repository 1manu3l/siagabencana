using System.Collections;
using SiagaBencana.Core;
using SiagaBencana.Data;
using UnityEngine;

namespace SiagaBencana.Gameplay
{
    /// <summary>Menjadwalkan tips Kak Siaga (tutorial) dari tips.json berdasarkan kejadian bencana.</summary>
    public class TipDirector : MonoBehaviour
    {
        private System.Collections.Generic.List<TipModel> _tips;
        public void Init(int levelId, DatabaseManager db) { _tips = db.Contents.TipsFor(levelId); EventBus.Subscribe<DisasterEventRaised>(OnEvent); }
        private void OnDestroy() { EventBus.Unsubscribe<DisasterEventRaised>(OnEvent); }
        private void OnEvent(DisasterEventRaised e) { foreach (var t in _tips) if (t.event_name == e.Name) StartCoroutine(Show(t)); }
        private IEnumerator Show(TipModel t) { if (t.delay_sec > 0f) yield return new WaitForSeconds(t.delay_sec); EventBus.Publish(new TipRequested { Text = t.text, Duration = 5f }); }
    }
}
