using UnityEngine;

public class UIAudioManager : MonoBehaviour
{
    public AudioSource buttonClickAudio;
    public AudioSource nvEnabledAudio;
    public AudioSource nvDisabledAudio;
    public AudioSource airstrikeBeepingAudio;
    public AudioSource airstrikeExplosionAudio;
    public AudioSource computerAudio;
    public AudioSource calculatingCoordsAudio;
    public AudioSource menuMusic;
    public AudioSource backgroundMusic;
    public AudioSource plinkoMusic;
    public AudioSource plinkoBallAudio;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void PlayButtonClickAudio()
    {
        if (buttonClickAudio != null)
            buttonClickAudio.PlayOneShot(buttonClickAudio.clip);
    }

    public void PlayNightVisionEnabledAudio()
    {
        if (nvEnabledAudio != null)
            nvEnabledAudio.PlayOneShot(nvEnabledAudio.clip);
    }

    public void PlayNightVisionDisabledAudio()
    {
        if (nvDisabledAudio != null)
            nvDisabledAudio.PlayOneShot(nvDisabledAudio.clip);
    }

    public void PlayAirstrikeBeepingAudio()
    {
        if (airstrikeBeepingAudio != null)
            airstrikeBeepingAudio.PlayOneShot(airstrikeBeepingAudio.clip);
    }

    public void PlayAirstrikeExplosionAudio()
    {
        if (airstrikeExplosionAudio != null)
            airstrikeExplosionAudio.PlayOneShot(airstrikeExplosionAudio.clip);
    }

    public void PlayComputerAudio()
    {
        if (computerAudio != null)
            computerAudio.PlayOneShot(computerAudio.clip);
    }

    public void PlayCalculatingCoordsAudio()
    {
        if (calculatingCoordsAudio != null)
            calculatingCoordsAudio.PlayOneShot(calculatingCoordsAudio.clip);
    }

    public void PlayMainMenuMusic()
    {
        if (!menuMusic.isPlaying && menuMusic != null)
            menuMusic.Play();
        if (backgroundMusic.isPlaying)
            backgroundMusic.Stop();
        if (plinkoMusic.isPlaying)
            plinkoMusic.Stop();
    }

    public void PlayBackgroundMusic()
    {
        if (!backgroundMusic.isPlaying && backgroundMusic != null)
            backgroundMusic.Play();
        if (menuMusic.isPlaying)
            menuMusic.Stop();
        if (plinkoMusic.isPlaying)
            plinkoMusic.Stop();
    }
    public void PlayPlinkoMusic()
    {
        if (!plinkoMusic.isPlaying && plinkoMusic != null)
            plinkoMusic.Play();
        if (backgroundMusic.isPlaying)
            backgroundMusic.Stop();
        if (menuMusic.isPlaying)
            menuMusic.Stop();
    }

    public void PlayPlinkoBallSound()
    {
        if (plinkoBallAudio != null)
            plinkoBallAudio.PlayOneShot(plinkoBallAudio.clip);
    }
}
