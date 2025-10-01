using UnityEngine;

[CreateAssetMenu(menuName = "GameFeel/FeedbackProfile")]
public class FeedbackProfile : ScriptableObject
{
    [Header("Camera Shake")]
    public bool useShake;
    public float shakeStrength = 0.5f;
    public float shakeDuration = 0.2f;

    [Header("Hitstop")]
    public bool useHitstop;
    public float hitstopDuration = 0.1f;

    [Header("Punch Scale")]
    public bool usePunch;
    public float punchScaleAmount = 0.2f;
    public float punchDuration = 0.2f;
}
