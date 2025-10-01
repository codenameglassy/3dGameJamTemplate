using UnityEngine;

public static class GameFeel
{
    public static void Play(FeedbackProfile profile, Transform tf = null)
    {
        if (profile == null || GameFeelManager.Instance == null) return;

        if (profile.useShake)
            GameFeelManager.Instance.Shake(profile.shakeStrength, profile.shakeDuration);

        if (profile.useHitstop)
            GameFeelManager.Instance.Hitstop(profile.hitstopDuration);

        if (profile.usePunch && tf != null)
            GameFeelManager.Instance.PunchScale(tf, profile.punchScaleAmount, profile.punchDuration);
    }
}
