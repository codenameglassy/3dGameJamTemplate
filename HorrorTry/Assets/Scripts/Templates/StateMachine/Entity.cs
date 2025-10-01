using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Entity : MonoBehaviour
{
    [Header("Components")]
    public FiniteStateMachine stateMachine;
    public Animator anim { get; private set; }

    private void Awake()
    {
        anim = GetComponent<Animator>();

        stateMachine = new FiniteStateMachine();
    }

    public virtual void Start()
    {
        
    }

    public virtual void Update()
    {
        stateMachine.currentState.LogicUpdate();
    }

    public virtual void FixedUpdate()
    {
        stateMachine.currentState.PhysicsUpdate();
    }
}
