using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FeedbackPlayer : MonoBehaviour
{
    public FeedbackProfile profile;

    public void Play()
    {
        if (profile == null || GameFeelManager.Instance == null) return;

        if (profile.useShake)
            GameFeelManager.Instance.Shake(profile.shakeStrength, profile.shakeDuration);

        if (profile.useHitstop)
            GameFeelManager.Instance.Hitstop(profile.hitstopDuration);

        if (profile.usePunch)
            GameFeelManager.Instance.PunchScale(transform, profile.punchScaleAmount, profile.punchDuration);
    }
}
