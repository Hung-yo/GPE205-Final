using UnityEngine;

public class DeathRestart : Death
{
    void Start()
    {
        
    }

    public override void Die()
    {
        gameManager.GameOver(false);
    }
}
