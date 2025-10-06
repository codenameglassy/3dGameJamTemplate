using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using StarterAssets;
using DG.Tweening;
using Cinemachine;
using UnityEngine.VFX;
public class PlayerEntity : MonoBehaviour
{
    //Components
    public ThirdPersonController thirdPersonController { get; private set; }
    public SurfMovement surfMovement { get; private set; }
    public Animator anim { get; private set; }
    public PlayerFiniteStateMachine stateMachine { get; private set; }

    //States
    #region Player States
    public PlayerIdleState idleState { get; private set; }
    public PlayerSurfState surfState { get; private set; }

  
    #endregion

    [Header("Components")]
    [SerializeField] private PlayerStateData stateData;
    public PlayerEntityData entityData;


    private float startingRootMotionSpeedMultiplier;

 
   
    private void Awake()
    {
        anim = GetComponent<Animator>();

        stateMachine = new PlayerFiniteStateMachine();
        idleState = new PlayerIdleState(this, stateMachine, stateData, "idle");
        surfState = new PlayerSurfState(this, stateMachine, stateData, "Surf");
    }

    // Start is called before the first frame update
    void Start()
    {

        thirdPersonController = GetComponent<ThirdPersonController>();
        surfMovement = GetComponent<SurfMovement>();

        startingRootMotionSpeedMultiplier = thirdPersonController.rootMotionSpeedMultiplier;

        stateMachine.Initialize(idleState);

       

    }

    // Update is called once per frame
    void Update()
    {
        stateMachine.currentState.LogicUpdate();   
    }

    private void FixedUpdate()
    {
        stateMachine.currentState.PhysicsUpdate();
    }

 
    public void ResetRootMotionSpeedMultiplier()
    {
        thirdPersonController.rootMotionSpeedMultiplier = startingRootMotionSpeedMultiplier;
    }
 

 

   
  
   

 
}
