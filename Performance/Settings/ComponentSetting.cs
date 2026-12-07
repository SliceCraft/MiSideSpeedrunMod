using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;

namespace SpeedrunMod.Performance.Settings;

// Turns off every component of T while the row is off, and back on only the ones it turned off.
internal abstract class ComponentSetting<T> : IPerformanceSetting where T : Behaviour
{
    private readonly List<T> _disabled = new();

    protected abstract bool IsOff { get; }

    // Searched again on every call, never on a timer: a new scene brings new components. Includes inactive objects.
    public void Apply()
    {
        if (!IsOff)
        {
            Restore();
            return;
        }

        // Drop entries whose objects were destroyed, so the list does not grow while the row stays off.
        _disabled.RemoveAll(behaviour => behaviour == null);

        foreach (T behaviour in Object.FindObjectsOfType<T>(true))
        {
            if (!behaviour.enabled) continue;

            behaviour.enabled = false;
            _disabled.Add(behaviour);
        }
    }

    // Turn back on only what this setting turned off and that still exists.
    public void Restore()
    {
        foreach (T behaviour in _disabled)
        {
            if (behaviour != null)
            {
                behaviour.enabled = true;
            }
        }

        _disabled.Clear();
    }
}
