using UnityEngine;

public class DeathDestroy : Death
{
    public AudioSource deathClip;
    public override void Die()
    {
        if (deathClip != null)
        {
            AudioSource.PlayClipAtPoint(deathClip.clip, transform.position);
        }
        gameManager.CheckWinLose(); // Starts a coroutine that checks if all scouts/seekers are dead after a couple seconds
        Destroy(gameObject);
    }
}
