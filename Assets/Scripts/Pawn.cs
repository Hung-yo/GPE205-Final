using UnityEngine;

public abstract class Pawn : MonoBehaviour
{
    protected Mover mover;
    public Controller controller;
    public Health health;
    public float moveSpeed = 3f;
    public float turnSpeed = 250;
    private ICharacterAnimator[] _animDrivers;
    public bool animationSprint = false;
    
    public abstract void Move(UnityEngine.Vector3 directionToMove);
    public abstract void Rotate(UnityEngine.Vector3 directionToRotate);
    public abstract void RotateTowards(UnityEngine.Vector3 position, float turnSpeed);

    public Controller GetController()
    {
        return controller;
    }

    public virtual void Start()
    {
        mover = GetComponent<Mover>();
        health = GetComponent<Health>();
        // find any ICharacterAnimator implementations on this GameObject or children
        _animDrivers = GetComponentsInChildren<ICharacterAnimator>(true);
    }

    // allow AI / callers to set sprinting for animation
    public void SetAnimationSprint(bool sprint)
    {
        animationSprint = sprint;
        if (_animDrivers != null)
        {
            foreach (var d in _animDrivers)
                d?.SetSprint(sprint);
        }
    }

    // set idle animation state (stop movement and sprint)
    public void SetIdleAnimation()
    {
        animationSprint = false;
        if (_animDrivers != null)
        {
            foreach (var d in _animDrivers)
            {
                d?.SetSprint(false);
                d?.SetMoveInput(Vector2.zero);
            }
        }
    }

    // update animator with movement direction (called by derived Move implementations)
    protected void UpdateAnimator(Vector3 directionToMove)
    {
        if (_animDrivers == null || _animDrivers.Length == 0) return;
        Vector2 move = new Vector2(directionToMove.x, directionToMove.z);
        foreach (var d in _animDrivers)
        {
            d?.SetMoveInput(move);
            d?.SetSprint(animationSprint);
        }
    }
}
