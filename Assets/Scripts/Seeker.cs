using UnityEngine;

public class Seeker : Pawn
{
    public NoiseMaker noiseMaker;
    public SeekerIcon seekerIcon;
    public override void Start()
    {
        base.Start();
        var gm = GameManager.gameManager;
        if (gm != null)
        {
            if (gm.seekers == null) gm.seekers = new System.Collections.Generic.List<Seeker>();
            if (!gm.seekers.Contains(this)) gm.seekers.Add(this);
        }
    }
    public void OnDestroy()
    {
        var gm = GameManager.gameManager;
        if (gm != null && gm.seekers != null)
        {
            gm.seekers.Remove(this);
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
