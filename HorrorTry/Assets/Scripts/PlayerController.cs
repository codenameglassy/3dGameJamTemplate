using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using StarterAssets;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private Animator anim;

    private ThirdPersonController thirdPersonController;
    private float startingRootMotionSpeedMultiplier;
    // Start is called before the first frame update
    void Start()
    {
        thirdPersonController = GetComponent<ThirdPersonController>();
        startingRootMotionSpeedMultiplier = thirdPersonController.rootMotionSpeedMultiplier;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButtonDown(1))
        {
            anim.SetBool("Surf", true);
           // thirdPersonController.rootMotionSpeedMultiplier = 4f;
        }
        else
        {
            //anim.SetBool("Surf", false);
           // thirdPersonController.rootMotionSpeedMultiplier = startingRootMotionSpeedMultiplier;
        }
    }
}
