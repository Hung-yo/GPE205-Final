using UnityEngine;

public class ScoutAnimation : MonoBehaviour, ICharacterAnimator
{
    [Header("Movement")]
    public float SprintSpeed = 5f;
    [Range(0.0f, 0.3f)]
    public float RotationSmoothTime = 0.12f;
    public float SpeedChangeRate = 10.0f;
    public bool analogMovement = true;

    [Header("AI Inputs (set from AI/behavior)")]
    [Tooltip("X = left/right, Y = forward/back (world-relative)")]
    public Vector2 MoveInput = Vector2.zero;
    public bool Sprint = false;

    // ICharacterAnimator implementation
    public void SetMoveInput(Vector2 moveInput)
    {
        MoveInput = moveInput;
    }

    public void SetSprint(bool sprint)
    {
        Sprint = sprint;
    }

    // internal state
    private float _speed;
    private float _animationBlend;
    

    // animation IDs
    private int _animIDSpeed;
    private int _animIDMotionSpeed;

    private Animator _animator;
    private Pawn _pawn;

    private const float _threshold = 0.01f;
    private bool _hasAnimator;

    private void Start()
    {
        _hasAnimator = TryGetComponent(out _animator);
        _pawn = GetComponent<Pawn>();

        AssignAnimationIDs();
    }

    private void Update()
    {
        _hasAnimator = TryGetComponent(out _animator);

        Move();
    }

    private void AssignAnimationIDs()
    {
        _animIDSpeed = Animator.StringToHash("Speed");
        _animIDMotionSpeed = Animator.StringToHash("MotionSpeed");
    }

    private void Move()
    {
        float baseSpeed = (_pawn != null) ? _pawn.moveSpeed : 3f;
        float inputMagnitude = analogMovement ? MoveInput.magnitude : 1f;
        float targetSpeed = (MoveInput == Vector2.zero) ? 0f : (Sprint ? SprintSpeed : baseSpeed) * inputMagnitude;

        _speed = Mathf.Lerp(_speed, targetSpeed, Time.deltaTime * SpeedChangeRate);
        _animationBlend = Mathf.Lerp(_animationBlend, targetSpeed, Time.deltaTime * SpeedChangeRate);

        // animation only: rotation/visuals handled here if desired, but do NOT change transform.position or orientation
        if (_hasAnimator)
        {
            _animator.SetFloat(_animIDSpeed, _animationBlend);
            _animator.SetFloat(_animIDMotionSpeed, inputMagnitude);
        }
    }
    
}
