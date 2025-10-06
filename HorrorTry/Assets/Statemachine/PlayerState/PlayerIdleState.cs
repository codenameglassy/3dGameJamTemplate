using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerIdleState : PlayerState
{
    public PlayerIdleState(PlayerEntity entity, PlayerFiniteStateMachine stateMachine, PlayerStateData stateData, string animBoolName) : base(entity, stateMachine, stateData, animBoolName)
    {

    }

    public override void Enter()
    {
        base.Enter();
        entity.thirdPersonController.canMove = true;
    }

    public override void Exit()
    {
    
        base.Exit();
    }

    public override void LogicUpdate()
    {
        base.LogicUpdate();

        if (Input.GetMouseButtonDown(1))
        {
            entity.stateMachine.ChangeState(entity.surfState);
        }
    }

    public override void PhysicsUpdate()
    {
        base.PhysicsUpdate();
    }
}
