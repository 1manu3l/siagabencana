using SiagaBencana.Core;
using SiagaBencana.Data;
using UnityEngine;

namespace SiagaBencana.Gameplay
{
    public abstract class DisasterBase : MonoBehaviour
    {
        protected LevelContext Ctx; protected GameConfig Cfg; protected DifficultyCfg Diff; protected LevelExtraModel Extra; protected PlayerController Player;
        public bool Running { get; protected set; }

        public virtual void Init(LevelContext ctx, GameConfig cfg, DifficultyCfg diff, LevelExtraModel extra, PlayerController player)
        { Ctx = ctx; Cfg = cfg; Diff = diff; Extra = extra; Player = player; }
        public abstract void Begin();
        protected void Raise(string name) { EventBus.Publish(new DisasterEventRaised { Name = name }); }
        protected void AlertNpcs() { foreach (var n in NpcController.All) if (n != null) n.Alert(); }
    }
}
