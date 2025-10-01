using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using Cinemachine;

public class GameFeelManager : MonoBehaviour
{
    public static GameFeelManager Instance { get; private set; }

    [Header("Camera")]
    public Transform playerCameraRoot; // Usually Cinemachine VCam root
    private Vector3 camDefaultPos;

    void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        if (playerCameraRoot == null && Camera.main != null)
            playerCameraRoot = Camera.main.transform;

        if (playerCameraRoot != null)
            camDefaultPos = playerCameraRoot.localPosition;
    }

    // 🔥 Punchy DOTween camera shake
    public void Shake(float strength = 0.5f, float duration = 0.2f)
    {
        if (playerCameraRoot == null) return;

        playerCameraRoot.DOKill(); // stop previous shake
        playerCameraRoot.localPosition = camDefaultPos; // reset position
        playerCameraRoot.DOShakePosition(duration, strength, 10, 90, false, true)
            .OnComplete(() => playerCameraRoot.localPosition = camDefaultPos);
    }

    // 📌 Hitstop
    public void Hitstop(float duration)
    {
        Time.timeScale = 0.05f;
        DOVirtual.DelayedCall(duration, () => Time.timeScale = 1f)
            .SetUpdate(true); // ignore timescale
    }

    // 📌 Punch scale
    public void PunchScale(Transform target, float scaleAmount = 0.2f, float duration = 0.2f)
    {
        if (target == null) return;
        target.DOPunchScale(Vector3.one * scaleAmount, duration, 5, 0.5f);
    }
}
