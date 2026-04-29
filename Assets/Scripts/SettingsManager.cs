using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class SettingsManager : MonoBehaviour
{
    public AudioMixer audioMixer;
    public Slider masterVolumeSlider;
    public Slider sfxVolumeSlider;
    public Slider musicVolumeSlider;
    public Toggle decorToggle;
    public GameObject decorObjects;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        OnMasterVolumeSliderChange();
        OnSFXVolumeSliderChange();
        OnMusicVolumeSliderChange();
        OnDecorToggle();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnMasterVolumeSliderChange()
    {
        OnMasterVolumeChange();
    }
    public void OnSFXVolumeSliderChange()
    {
        OnSFXVolumeChange();
    }
    public void OnMusicVolumeSliderChange()
    {
        OnMusicVolumeChange();
    }

    public void OnMasterVolumeChange()
    {
        float newVolume = masterVolumeSlider.value;
        if (newVolume <= 0)
            newVolume = -80;
        else
        {
            newVolume = Mathf.Log10(newVolume);
            newVolume = newVolume * 20;
        }

        audioMixer.SetFloat("MasterVolume", newVolume);
    }
    public void OnSFXVolumeChange()
    {
        float newVolume = sfxVolumeSlider.value;
        if (newVolume <= 0)
            newVolume = -80;
        else
        {
            newVolume = Mathf.Log10(newVolume);
            newVolume = newVolume * 20;
        }

        audioMixer.SetFloat("SFXVolume", newVolume);
    }
    public void OnMusicVolumeChange()
    {
        float newVolume = musicVolumeSlider.value;
        if (newVolume <= 0)
            newVolume = -80;
        else
        {
            newVolume = Mathf.Log10(newVolume);
            newVolume = newVolume * 20;
        }

        audioMixer.SetFloat("MusicVolume", newVolume);
    }

    public void OnDecorToggle()
    {
        if (decorToggle.isOn)
        {
            decorObjects.SetActive(true);
        }
        else
        {
            decorObjects.SetActive(false);
        }
    }

    public void ToggleDecor()
    {
        OnDecorToggle();
    }
}
