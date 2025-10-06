using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerSurfState : PlayerState
{
    public PlayerSurfState(PlayerEntity entity, PlayerFiniteStateMachine stateMachine, PlayerStateData stateData, string animBoolName) : base(entity, stateMachine, stateData, animBoolName)
    {

    }

    public override void Enter()
    {
        base.Enter();
        entity.thirdPersonController.canMove = true;
        entity.surfMovement.SetSurfBoard(true);
    }

    public override void Exit()
    {
        entity.ResetRootMotionSpeedMultiplier();
        entity.surfMovement.SetSurfBoard(false);
        base.Exit();
    }

    public override void LogicUpdate()
    {
        base.LogicUpdate();

        entity.surfMovement.AdjustForSlope();
        entity.surfMovement.UpdateSurfRigWeight();

        if (Input.GetMouseButtonDown(1))
        {
            entity.stateMachine.ChangeState(entity.idleState);
        }

       
    }

    public override void PhysicsUpdate()
    {
        base.PhysicsUpdate();
    }
}
