using UnityEngine;

public class ControllerAI_Seeker : ControllerAI
{
    private float _savedMoveSpeed = -1f;
    private const float ChaseMoveSpeed = 5f;

    public override void MakeDecisions()
    {
        base.MakeDecisions();
        // Save base move speed
        if (_savedMoveSpeed < 0f && pawn != null)
            _savedMoveSpeed = pawn.moveSpeed;
        switch(currentState)
        {
            case AIState.Idle:
                DoIdle();
                // return to normal movespeed
                if (pawn != null) pawn.moveSpeed = _savedMoveSpeed < 0f ? pawn.moveSpeed : _savedMoveSpeed;
                if (HasTimeElapsed(3f))
                {
                    ChangeState(AIState.Patrol);
                }
                break;
            case AIState.Chase:
                if (target == null)
                {
                    ChangeState(AIState.Patrol);
                }
                else
                {
                    // increase movespeed while in chase
                    if (pawn != null) pawn.moveSpeed = ChaseMoveSpeed;
                    DoChase();
                    if (!CanSee(target.gameObject) && !CanHear(target.gameObject))
                    {
                        target = null;
                        ChangeState(AIState.Patrol);
                    }
                }
                break;
            case AIState.Patrol:
                DoPatrol();
                if (pawn != null) pawn.moveSpeed = _savedMoveSpeed < 0f ? pawn.moveSpeed : _savedMoveSpeed;
                if (!CanMoveForward(1))
                {
                    ChangeState(AIState.Unstuck);
                }
                break;
            case AIState.Unstuck:
                ChooseRoamDirection();
                if (pawn != null) pawn.moveSpeed = _savedMoveSpeed < 0f ? pawn.moveSpeed : _savedMoveSpeed;
                ChangeState(AIState.Patrol);
                break;
        }
    }
}
