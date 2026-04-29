using UnityEditor.Experimental.GraphView;
using UnityEngine;

public enum AIState
{
    ChooseRoamDirection,
    Unstuck,
    Flee,
    Chase,
    Idle,
    Roam,
    Patrol,
    Seek
}

public abstract class ControllerAI : Controller
{
    public Transform target;
    protected Quaternion roamDirection = Quaternion.identity;
    protected float transitionChangeTime;
    public Vector3 seekingLocation;
    public AIState CurrentState { get { return currentState; } }
    public float fleeDistance = 10f;
    public float visionDistance = 15f;
    public float hearingDistance = 15f;
    public float FOVAngle = 60f;
    protected AIState currentState = AIState.Roam;
    public Transform[] waypoints;
    protected int currentWaypoint = 0;
    public float waypointTolerance = 2f;
    public bool loopWaypoints = true;
    protected Health health;

    public override void Start()
    {
        health = GetComponent<Health>();
        health.OnDamaged += OnDamaged;
        transitionChangeTime = Time.deltaTime;
        ChangeState(AIState.Idle);
    }
    public override void Update()
    {
        MakeDecisions();
    }

    public void ChangeState(AIState newState)
    {
        currentState = newState;
        transitionChangeTime = Time.time;
        if (newState == AIState.ChooseRoamDirection || newState == AIState.Unstuck)
            roamDirection = Quaternion.identity;
        if (pawn != null)
        {
            if (newState == AIState.Idle)
                pawn.SetIdleAnimation();
            else
                pawn.SetAnimationSprint(newState == AIState.Seek);
        }
    }

    public override void MakeDecisions()
    {

    }

    public void DoIdle()
    {
        
    }

    public virtual void ChooseRoamDirection(bool waitUntilAligned = true)
    {
        if (roamDirection == Quaternion.identity)
        {
            float angle = Random.Range(0f, 360f);
            Vector3 dir = Quaternion.Euler(0f, angle, 0f) * Vector3.forward;
            roamDirection = Quaternion.LookRotation(dir);
        }

        Vector3 desiredDir = roamDirection * Vector3.forward;
        Vector3 lookTarget = pawn.transform.position + desiredDir;
        pawn.RotateTowards(lookTarget, pawn.turnSpeed);

        if (!waitUntilAligned)
        {
            ChangeState(AIState.Roam);
            return;
        }

        float angleToDir = Vector3.Angle(pawn.transform.forward, desiredDir);
        const float alignThreshold = 5f; // leeway in degrees
        if (angleToDir <= alignThreshold)
        {
            ChangeState(AIState.Roam);
        }
    }

    public virtual void DoRoam()
    {
        pawn.Move(Vector3.forward);
    }

    public void DoChase()
    {
        pawn.RotateTowards(target.position, pawn.turnSpeed);
        pawn.Move(Vector3.forward);
    }

    public void Seek(Vector3 position)
    {
        Transform detected = DetectTargets();
        if (detected != null)
        {
            target = detected;
            ChangeState(AIState.Flee);
        }
        pawn.RotateTowards(position, pawn.turnSpeed);
        pawn.Move(Vector3.forward);
    }

    public virtual void DoPatrol()
    {
        Transform[] pts = GetWaypoints();
        if (pts == null || pts.Length == 0)
            return;

        Transform wp = pts[currentWaypoint];

        // Rotate towards waypoint and move forward
        pawn.RotateTowards(wp.position, pawn.turnSpeed);
        pawn.Move(Vector3.forward);

        // Use GameManager lists to find nearby targets
        Transform detected = DetectTargets();
        if (detected != null)
        {
            target = detected;
            ChangeState(AIState.Chase);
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

    protected Transform[] GetWaypoints()
    {
        if (waypoints != null && waypoints.Length > 0)
            return waypoints;
        return null;
    }

    public virtual void DoFlee()
    {
        // Calculate a vector to the target and move in the opposite direction
        Vector3 vectorToTarget = pawn.transform.position - target.position;
        vectorToTarget.y = 0f;
        float distanceToPlayer = vectorToTarget.magnitude;
        if (distanceToPlayer <= 0.0001f) return;

        Vector3 dir = vectorToTarget.normalized;

        float percentOfFleeDistance = distanceToPlayer / fleeDistance;
        percentOfFleeDistance = Mathf.Clamp01(percentOfFleeDistance);
        float flippedPercentOfFleeDistance = 1f - percentOfFleeDistance;
        float newFleeDistance = flippedPercentOfFleeDistance * fleeDistance;

        Vector3 targetPosition = pawn.transform.position + (dir * newFleeDistance);
        targetPosition.y = pawn.transform.position.y;
        Seek(targetPosition);
    }

    public bool CanSee(GameObject target)
    {
        RaycastHit hit;
        Vector3 vectorToTarget = target.transform.position - pawn.transform.position;
        // FOV check
        float angleToTarget = Vector3.Angle(vectorToTarget, pawn.transform.forward);
        if (angleToTarget > FOVAngle)
            return false;

        // LOS check
        if (Physics.Raycast(pawn.transform.position, vectorToTarget, out hit, visionDistance))
        {
            if (hit.collider.gameObject == target)
                return true;
        }
        return false;
        
    }

    public bool CanHear(GameObject target)
    {
        NoiseMaker targetNoiseMaker = target.GetComponent<NoiseMaker>();
        if (targetNoiseMaker == null)
            return false;
        if (targetNoiseMaker.noiseVolume > 0)
        {
            float totalDistance = Vector3.Distance(target.transform.position, pawn.transform.position);
            if (totalDistance <= targetNoiseMaker.noiseVolume + hearingDistance)
                return true;
        }
        return false;
    }

    public Transform DetectTargets()
    {
        var gm = GameManager.gameManager;
        if (gm == null)
            return null;

        Transform best = null;
        float bestDist = float.MaxValue;

        bool isSeekerPawn = pawn.GetComponent<Seeker>() != null;
        bool isScoutPawn = pawn.GetComponent<Scout>() != null;

        if (isSeekerPawn)
        {
            var list = gm.scouts;
            if (list == null) return null;
            foreach (var s in list)
            {
                if (s == null || s.gameObject == pawn.gameObject) continue;
                if (CanSee(s.gameObject) || CanHear(s.gameObject))
                {
                    float d = Vector3.Distance(pawn.transform.position, s.transform.position);
                    if (d < bestDist) { bestDist = d; best = s.transform; }
                }
            }
            return best;
        }

        if (isScoutPawn)
        {
            var list = gm.seekers;
            if (list == null) return null;
            foreach (var s in list)
            {
                if (s == null || s.gameObject == pawn.gameObject) continue;
                if (CanSee(s.gameObject) || CanHear(s.gameObject))
                {
                    float d = Vector3.Distance(pawn.transform.position, s.transform.position);
                    if (d < bestDist) { bestDist = d; best = s.transform; }
                }
            }
            return best;
        }

        if (gm.scouts != null)
        {
            foreach (var s in gm.scouts)
            {
                if (s == null || s.gameObject == pawn.gameObject) continue;
                if (CanSee(s.gameObject) || CanHear(s.gameObject))
                {
                    float d = Vector3.Distance(pawn.transform.position, s.transform.position);
                    if (d < bestDist) { bestDist = d; best = s.transform; }
                }
            }
        }

        if (gm.seekers != null)
        {
            foreach (var s in gm.seekers)
            {
                if (s == null || s.gameObject == pawn.gameObject) continue;
                if (CanSee(s.gameObject) || CanHear(s.gameObject))
                {
                    float d = Vector3.Distance(pawn.transform.position, s.transform.position);
                    if (d < bestDist) { bestDist = d; best = s.transform; }
                }
            }
        }

        return best;
    }

    public bool CanMoveForward(float distance)
    {
        // Raycast forward the distance to move in a frame draw
        // If that hits something, return false
        // Otherwise return true
        RaycastHit hit;
        Vector3 origin = pawn.transform.position + Vector3.up * 0.5f;
        Vector3 direction = pawn.transform.forward;
        float sphereRadius = 0.5f;

        // SphereCast forward to detect obstacles slightly off-center.
        if (Physics.SphereCast(origin, sphereRadius, direction, out hit, distance))
        {
            if (hit.collider != null && hit.collider.gameObject != pawn.gameObject)
            {
                return false;
            }
        }

        return true;
    }

    public bool IsObjectInRange(Transform objectToCheck, float range)
    {
        // Find the distance between the pawn and the object to check
        // Compare to allowed 'range'
        if (Vector3.Distance(objectToCheck.position, pawn.transform.position) < range)
        {
            return true;
        }
        
        return false;
    }

    public bool IsRoamDirection()
    {
        if (roamDirection != Quaternion.identity)
        {
            return true;
        }

        return false;
    }

    public bool HasTimeElapsed(float seconds)
    {
        if (Time.time - transitionChangeTime >= seconds)
            return true;
        return false;
    }

    public virtual void OnDamaged(float amount, GameObject damageSource)
    {
        target = damageSource.transform;
        ChangeState(AIState.Flee);
    }
}
