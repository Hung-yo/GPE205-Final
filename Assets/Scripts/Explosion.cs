using UnityEngine;

public class Explosion : MonoBehaviour
{
    public ParticleSystem explosionEffects;
    public float duration;
    
    void Start()
    {
        if (explosionEffects != null)
        {
            explosionEffects.Play();
        }
        Destroy(gameObject, duration);
    }
}
