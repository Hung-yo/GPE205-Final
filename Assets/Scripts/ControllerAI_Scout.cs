using UnityEngine;

public class ControllerAI_Scout : ControllerAI
{
    public override void MakeDecisions()
    {
        base.MakeDecisions();
        switch(currentState)
        {
            case AIState.Idle:
                DoIdle();
                if (HasTimeElapsed(3f))
                {
                    ChangeState(AIState.Patrol);
                }
                break;
            case AIState.Flee:
                if (target == null)
                {
                    ChangeState(AIState.Patrol);
                }
                else
                {
                    DoFlee();
                    if (!CanSee(target.gameObject) && !CanHear(target.gameObject))
                    {
                        target = null;
                        ChangeState(AIState.Patrol);
                    }
                }
                break;
            case AIState.Patrol:
                DoPatrol();
                if (!CanMoveForward(1))
                {
                    ChangeState(AIState.Unstuck);
                }
                break;
            case AIState.Seek:
                Seek(seekingLocation);
                Debug.Log("Seeking location: " + seekingLocation.ToString());
                if (Vector3.Distance(pawn.transform.position, seekingLocation) <= waypointTolerance)
                    ChangeState(AIState.Idle);
                Transform detected = DetectTargets();
                if (detected != null)
                {
                    target = detected;
                    ChangeState(AIState.Flee);
                }
                break;
            case AIState.Unstuck:
                ChooseRoamDirection();
                ChangeState(AIState.Patrol);
                break;
        }
    }

    public override void DoPatrol()
    {
        Transform[] pts = GetWaypoints();
        if (pts == null || pts.Length == 0)
            return;

        Transform wp = pts[currentWaypoint];

        // Rotate towards waypoint and move forward
        pawn.RotateTowards(wp.position, pawn.turnSpeed);
        pawn.Move(Vector3.forward);

        // Use the GameManager's list of seekers to see if there's one nearby
        Transform detected = DetectTargets();
        if (detected != null)
        {
            target = detected;
            ChangeState(AIState.Flee);
        }

        if (Vector3.Distance(pawn.transform.position, wp.position) <= waypointTolerance)
        {
            currentWaypoint++;
            if (currentWaypoint >= pts.Length)
            {
                if (loopWaypoints)
                    currentWaypoint = 0;
                else
                    currentWaypoint = pts.Length - 1;
            }
        }
    }
}
