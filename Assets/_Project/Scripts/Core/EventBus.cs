using System;
using System.Collections.Generic;
using UnityEngine;

namespace SiagaBencana.Core
{
    /// <summary>EventBus statis bertipe. Event berupa struct agar tanpa alokasi per publish.</summary>
    public static class EventBus
    {
        private static readonly Dictionary<Type, Delegate> _map = new Dictionary<Type, Delegate>();

        public static void Subscribe<T>(Action<T> handler) where T : struct
        {
            var t = typeof(T);
            _map.TryGetValue(t, out var d);
            _map[t] = Delegate.Combine(d, handler);
        }

        public static void Unsubscribe<T>(Action<T> handler) where T : struct
        {
            var t = typeof(T);
            if (!_map.TryGetValue(t, out var d)) return;
            d = Delegate.Remove(d, handler);
            if (d == null) _map.Remove(t); else _map[t] = d;
        }

        public static void Publish<T>(T evt) where T : struct
        {
            if (_map.TryGetValue(typeof(T), out var d)) (d as Action<T>)?.Invoke(evt);
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetOnLoad() { _map.Clear(); }
    }
}
