using System;
using System.Collections.Generic;
using UnityEngine;

public class ActiveModifier
{
    public ModifierType Type;
    public float Multiplier;
    public float EndTime;
    public string Label;
}

public class ModifierSystem : MonoBehaviour
{
    private readonly List<ActiveModifier> _active = new();

    public IReadOnlyList<ActiveModifier> ActiveModifiers => _active;
    public event Action OnModifiersChanged;

    public void AddModifier(ModifierType type, float multiplier, float duration, string label)
    {
        var existing = _active.Find(m  => m.Type == type);
        if (existing != null)
        {
            existing.Multiplier = multiplier;
            existing.EndTime = Time.time + duration;
            existing.Label = label;
        }
        else
        {
            _active.Add(new ActiveModifier
            {
                Type = type,
                Multiplier = multiplier,
                EndTime = Time.time + duration,
                Label = label
            });
        }
        OnModifiersChanged?.Invoke();
    }

    void Update()
    {
        bool changed = false;
        for (int i = _active.Count - 1; i >= 0; i--)
        {
            if (Time.time >= _active[i].EndTime)
            {
                _active.RemoveAt(i);
                changed = true;
            }
        }
        if (changed) OnModifiersChanged?.Invoke();
    }

    public float GetMultiplier(ModifierType type)
    {
        float m = 1f;
        foreach (var mod in _active)
            if (mod.Type == type) m *= mod.Multiplier;
        return m;
    }
}
