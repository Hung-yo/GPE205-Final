using UnityEngine;

public class SeekerAnimation : MonoBehaviour, ICharacterAnimator
{
    [Header("Movement")]
    public float SprintSpeed = 5f;
    [Range(0.0f, 0.3f)]
    public float RotationSmoothTime = 0.12f;
    public float SpeedChangeRate = 10.0f;
    [Tooltip("Animator damping time for Speed parameter (prevents flicker between idle/move)")]
    public float animatorSpeedDampTime = 0.12f;

    [Header("Attack")]
    public float attackRange = 1.5f;
    public float attackCooldown = 1.0f;

    // AI/animation inputs (set from Pawn.UpdateAnimator via ICharacterAnimator)
    public Vector2 MoveInput = Vector2.zero;
    public bool Sprint = false;

    // internal state
    private float _speed;
    private float _animationBlend;
    private float _lastBaseSpeed;
    private float _lastTargetSpeed;

    // animation IDs
    private int _animIDSpeed;
    private int _animIDMotionSpeed;
    private int _animIDAttack;

    private Animator _animator;
    private Pawn _pawn;

    private const float _threshold = 0.01f;
    private bool _hasAnimator;

    private float _lastAttackTime = -100f;
    private float _debugTimer = 0f;
    public float debugLogInterval = 1f;

    private void Start()
    {
        _hasAnimator = TryGetComponent(out _animator);
        // Animator often lives on a child mesh; find the Pawn on parent if necessary
        _pawn = GetComponent<Pawn>() ?? GetComponentInParent<Pawn>();

        AssignAnimationIDs();
    }

    private void Update()
    {
        _hasAnimator = TryGetComponent(out _animator);

        Move();
        CheckForAttack();
        if (debugAnimator)
        {
            _debugTimer += Time.deltaTime;
            if (_debugTimer >= debugLogInterval)
            {
                LogAnimatorInfo();
                LogAnimatorParameters();
                LogCurrentState();
                LogInternalState();
                _debugTimer = 0f;
            }
        }
    }

    private void AssignAnimationIDs()
    {
        _animIDSpeed = Animator.StringToHash("Speed");
        _animIDMotionSpeed = Animator.StringToHash("MotionSpeed");
        _animIDAttack = Animator.StringToHash("Attack");
    }

    private void Move()
    {
        float baseSpeed = (_pawn != null) ? _pawn.moveSpeed : 3f;
        float inputMagnitude = MoveInput == Vector2.zero ? 0f : (MoveInput.magnitude);
        float targetSpeed = (MoveInput == Vector2.zero) ? 0f : (Sprint ? SprintSpeed : baseSpeed) * inputMagnitude;

        // store for debug
        _lastBaseSpeed = baseSpeed;
        _lastTargetSpeed = targetSpeed;

        _speed = Mathf.Lerp(_speed, targetSpeed, Time.deltaTime * SpeedChangeRate);
        _animationBlend = Mathf.Lerp(_animationBlend, targetSpeed, Time.deltaTime * SpeedChangeRate);

        if (_hasAnimator)
        {
            // send raw movement speed (meters/sec) so Blend Tree thresholds can match 0..5
            _animator.SetFloat("Speed", _animationBlend, animatorSpeedDampTime, Time.deltaTime);
            _animator.SetFloat(_animIDMotionSpeed, inputMagnitude);
        }
    }

    private void LogInternalState()
    {
        Debug.Log($"InternalState - MoveInput={MoveInput}, baseSpeed={_lastBaseSpeed}, targetSpeed={_lastTargetSpeed}, animationBlend={_animationBlend}");
    }

    private void CheckForAttack()
    {
        if (_pawn == null || _pawn.controller == null) return;

        ControllerAI ai = _pawn.controller as ControllerAI;
        if (ai == null) return;

        Transform target = ai.target;
        if (target == null) return;

        float dist = Vector3.Distance(target.position, _pawn.transform.position);
        if (dist <= attackRange && Time.time - _lastAttackTime >= attackCooldown)
        {
            TriggerAttack();
            _lastAttackTime = Time.time;
        }
    }

    private void TriggerAttack()
    {
        Debug.Log("Triggered Attack");
        if (!_hasAnimator) return;
        Debug.Log("Has animator");
        _animator.SetTrigger(_animIDAttack);
    }

    // Debug helpers -------------------------------------------------
    [Header("Debug")]
    public bool debugAnimator = false;
    public string attackStateName = "Attack";

    private void LogAnimatorInfo()
    {
        if (_animator == null)
        {
            Debug.Log("SeekerAnimation: Animator is null on " + gameObject.name);
            return;
        }

        var controller = _animator.runtimeAnimatorController;
        Debug.Log($"Animator controller: {(controller != null ? controller.name : "None")} on {gameObject.name}");
        Debug.Log($"Animator avatar: {(_animator.avatar != null ? _animator.avatar.name : "None")} ");
        Debug.Log($"CullingMode: {_animator.cullingMode}, UpdateMode: {_animator.updateMode}");

        // list any child animators that could conflict
        var childAnimators = GetComponentsInChildren<Animator>(true);
        Debug.Log($"Found {childAnimators.Length} Animator components in children (including root)");
        foreach (var a in childAnimators)
        {
            Debug.Log($" - Animator on {a.gameObject.name}, controller={(a.runtimeAnimatorController!=null ? a.runtimeAnimatorController.name : "None")}, avatar={(a.avatar!=null? a.avatar.name : "None")}");
        }
    }

    private void LogAnimatorParameters()
    {
        if (_animator == null) return;
        var parameters = _animator.parameters;
        if (parameters == null || parameters.Length == 0)
        {
            Debug.Log("Animator has no parameters");
            return;
        }
        Debug.Log("Animator parameters:");
        foreach (var p in parameters)
        {
            switch (p.type)
            {
                case AnimatorControllerParameterType.Float:
                    Debug.Log($" - {p.name} (Float) = {_animator.GetFloat(p.name)}");
                    break;
                case AnimatorControllerParameterType.Int:
                    Debug.Log($" - {p.name} (Int) = {_animator.GetInteger(p.name)}");
                    break;
                case AnimatorControllerParameterType.Bool:
                    Debug.Log($" - {p.name} (Bool) = {_animator.GetBool(p.name)}");
                    break;
                case AnimatorControllerParameterType.Trigger:
                    Debug.Log($" - {p.name} (Trigger) — cannot read trigger state directly");
                    break;
            }
        }
    }

    private void LogCurrentState()
    {
        if (_animator == null) return;
        var state = _animator.GetCurrentAnimatorStateInfo(0);
        Debug.Log("Layer0 State: fullPathHash=" + state.fullPathHash + ", nameHash=" + state.shortNameHash + ", normalizedTime=" + state.normalizedTime + ", isTag(Attack)=" + state.IsTag("Attack"));
        Debug.Log("IsInTransition(0)=" + _animator.IsInTransition(0));
    }

    // Force-play attack state (useful while debugging controller state names)
    public void ForcePlayAttack()
    {
        if (_animator == null) { Debug.Log("No Animator to play Attack"); return; }
        // Try Play by state name on layer 0
        _animator.Play(attackStateName, 0, 0f);
        Debug.Log("Force-played attack state: " + attackStateName);
    }

    // ICharacterAnimator implementation
    public void SetMoveInput(Vector2 moveInput)
    {
        MoveInput = moveInput;
    }

    public void SetSprint(bool sprint)
    {
        Sprint = sprint;
    }
}
