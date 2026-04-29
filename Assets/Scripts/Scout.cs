using UnityEngine;

public class Scout : Pawn
{
    public int scoutID;
    public NoiseMaker noiseMaker;
    public ScoutCamera scoutCamera;
    public ScoutIcon scoutIcon;
    public override void Start()
    {
        base.Start();
        var gameManager = GameManager.gameManager;
        if (gameManager != null)
        {
            if (gameManager.scouts == null) gameManager.scouts = new System.Collections.Generic.List<Scout>();
            if (!gameManager.scouts.Contains(this)) gameManager.scouts.Add(this);
        }
    }
    public void OnDestroy()
    {
        var gm = GameManager.gameManager;
        if (gm != null && gm.scouts != null)
        {
            gm.scouts.Remove(this);
        }
    }

    public override void Move(Vector3 directionToMove)
    {
        if (noiseMaker != null)
        {
            noiseMaker.AddNoise(.1f);
        }
        Vector2 moveDirection = new Vector2(directionToMove.x, directionToMove.z);
        mover.Move(moveDirection, moveSpeed);
        // update animation driver (if present)
        UpdateAnimator(directionToMove);
    }

    public override void Rotate(Vector3 directionToRotate)
    {
        Vector2 rotateDirection = new Vector2(directionToRotate.x, directionToRotate.z);
        mover.Rotate(rotateDirection, turnSpeed);
    }

    public override void RotateTowards(Vector3 position, float turnSpeed)
    {
        mover.RotateTowards(position, turnSpeed);
    }
}
