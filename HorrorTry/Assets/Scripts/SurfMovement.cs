using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using StarterAssets;
using System.Linq;
using UnityEngine.Animations.Rigging;
public class SurfMovement : MonoBehaviour
{
    [Header("Surf Settings")]
    public float downhillBoost = 3f;     // How strong the downhill boost is
    public float uphillPenalty = 0.5f;   // How slow uphill movement becomes
    public float smoothTime = 3f;        // How fast to blend changes
    public LayerMask terrainLayer;

    [Header("Boost Timing")]
    public float boostDuration = 2f;     // How long boost stays active after leaving slope
    public float boostCooldown = 1f;     // Optional: cooldown before next boost

    [Header("Debug Info")]
    public float slopeAngle;
    public bool isDownhill;
    public float currentMultiplier;

    [Header("Boost Info")]
    [SerializeField]private float baseMultiplier;
    private float boostTimer = 0f;
    private bool boostActive = false;
    private float cooldownTimer = 0f;

    [Header("Components")]
    private ThirdPersonController controller;
    public GameObject surfBoard { get; private set; }

    [Header("Surf Rig")]
    public float maxSurfSpeed;
    [Range(0f, 1f)] public float maxRigWeight = 1f;
    public Rig spineRig { get; private set; }            // Weighted Rig to blend surf speed pose
    public Rig headRig { get; private set; }            // Weighted Rig to blend surf speed pose
 
   

    private void Start()
    {
        surfBoard  = transform.GetComponentsInChildren<Transform>(true).FirstOrDefault(t => t.name == "Surfboard").gameObject;
        spineRig = transform.GetComponentsInChildren<Transform>(true).FirstOrDefault(t => t.name == "SpineRig").GetComponent<Rig>();
        headRig = transform.GetComponentsInChildren<Transform>(true).FirstOrDefault(t => t.name == "HeadRig").GetComponent<Rig>();

        controller = GetComponent<ThirdPersonController>();
       
  

        currentMultiplier = baseMultiplier;
    }

    public void SetSurfBoard(bool state_)
    {
        surfBoard.SetActive(state_);
    }
    
    public void AdjustForSlope()
    {
        if (!controller.Grounded)
        {
            slopeAngle = 0f;
            return;
        }

        if (cooldownTimer > 0f)
            cooldownTimer -= Time.deltaTime;

        if (Physics.Raycast(transform.position + Vector3.up * 0.5f, Vector3.down, out RaycastHit hit, 2f, terrainLayer))
        {
            Vector3 slopeNormal = hit.normal;
            slopeAngle = Vector3.Angle(slopeNormal, Vector3.up);
            Vector3 moveDir = transform.forward;

            Vector3 slopeDir = Vector3.Cross(Vector3.Cross(slopeNormal, Vector3.down), slopeNormal);
            float directionDot = Vector3.Dot(moveDir.normalized, slopeDir.normalized);
            isDownhill = directionDot > 0f;

            // If on slope and moving downhill → activate boost timer
            if (isDownhill && slopeAngle > 5f && cooldownTimer <= 0f)
            {
                boostTimer = boostDuration;
                boostActive = true;
            }

            float targetMultiplier = baseMultiplier;

            if (boostActive)
            {
                targetMultiplier = Mathf.Lerp(baseMultiplier, baseMultiplier * downhillBoost, slopeAngle / 45f);
                boostTimer -= Time.deltaTime;

                if (boostTimer <= 0f)
                {
                    boostActive = false;
                    cooldownTimer = boostCooldown;
                }
            }
            else if (slopeAngle > 5f && !isDownhill)
            {
                // Uphill
                targetMultiplier = Mathf.Lerp(baseMultiplier, baseMultiplier * uphillPenalty, slopeAngle / 45f);
            }

            // Smooth transition
            currentMultiplier = Mathf.Lerp(currentMultiplier, targetMultiplier, Time.deltaTime * smoothTime);
            controller.rootMotionSpeedMultiplier = currentMultiplier;

            // Debug draw
            Debug.DrawRay(hit.point, slopeNormal * 2f, Color.green);
            Debug.DrawRay(hit.point, slopeDir.normalized * 2f, Color.yellow);
        }
    }

    public void UpdateSurfRigWeight()
    {
        if (spineRig == null) return;

        // Use horizontal velocity magnitude from CharacterController
        Vector3 surfVelocity = controller._controller.velocity;
        //Debug.Log(surfVelocity + " surf velocity");
        
        surfVelocity.y = 0f; // ignore vertical speed
        float speedNormalized = Mathf.Clamp(surfVelocity.magnitude / maxSurfSpeed, 0f, 1f);
        Debug.Log(speedNormalized + " speedNormalized");

        if(speedNormalized <= 0.55f)
        {
            spineRig.weight = Mathf.Lerp(spineRig.weight, 0, Time.deltaTime * 5f);
            return;
        }

        // Smooth the blend for organic feel
        spineRig.weight = Mathf.Lerp(spineRig.weight, 1, Time.deltaTime * 5f);
    }

    private void OnGUI()
    {
        GUI.color = Color.white;
        GUI.Label(new Rect(20, 20, 300, 20), $"Slope: {slopeAngle:F1}°");
        GUI.Label(new Rect(20, 40, 300, 20), $"Downhill: {isDownhill}");
        GUI.Label(new Rect(20, 60, 300, 20), $"Multiplier: {currentMultiplier:F2}");
        GUI.Label(new Rect(20, 80, 300, 20), $"Boost Active: {boostActive}");
        GUI.Label(new Rect(20, 100, 300, 20), $"Boost Timer: {boostTimer:F2}");
    }
}

