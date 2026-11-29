using System;
using System.Collections.Generic;

namespace SiagaBencana.Core
{
    /// <summary>State utama game sesuai GDD 10.2.</summary>
    public enum GameState { Boot, MainMenu, LevelSelect, Preparation, Disaster, PostDisaster, Debrief }

    /// <summary>State machine generik sederhana.</summary>
    public class StateMachine<T> where T : struct, Enum
    {
        public T Current { get; private set; }
        public event Action<T, T> Changed;
        public StateMachine(T initial) { Current = initial; }
        public void Change(T next)
        {
            if (EqualityComparer<T>.Default.Equals(Current, next)) return;
            var prev = Current; Current = next; Changed?.Invoke(prev, next);
        }
    }
}
