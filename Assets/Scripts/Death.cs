using UnityEngine;

public class Death : MonoBehaviour
{
    protected GameManager gameManager;
    void Start()
    {
        gameManager = GameManager.gameManager;
    }
    public virtual void Die()
    {
        
    }
}
