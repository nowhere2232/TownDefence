using UnityEngine;

[CreateAssetMenu(fileName = "randomEventConfig", menuName = "Game/RandomEventConfig")]
public class RandomEventConfig : ScriptableObject
{
    [Header("Identity")]
    public EventType Type;
    public string DisplayName = "";
    public string Description = "";
    public float Weight = 1f;

    [Header("Instant effect")]
    public int Magnitude = 0;
    public float PercentOfWheat = 0f;

    [Header("Timed effect (0 = instant)")]
    public float DurationSeconds = 0f;
    public ModifierType ModifierType;
    public float Multiplier = 1f;
}