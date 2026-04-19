using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class AudioManager : MonoBehaviour
{
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip buttonSound;
    [SerializeField] private AudioClip WinSound;
    [SerializeField] private AudioClip DrawSound;
    [SerializeField] private AudioClip XOSound;
    [SerializeField] private Slider VolumeSlider;

    private const string VolumeKey = "Volume";

    public void Awake()
    {
        float savedVolume = PlayerPrefs.GetFloat(VolumeKey, 0.5f);
        if (audioSource != null ) audioSource.volume = savedVolume;
        if (VolumeSlider != null) VolumeSlider.value = savedVolume;
    }

    public void Play(AudioClip clip)
    {
        if (audioSource == null) return;
        if (clip == null) return;
        audioSource.PlayOneShot(clip);
    }

    public void PlayButtonClick() 
    {
        Play(buttonSound);
    }

    public void PlayPlaceMark()
    {
        Play(XOSound);
    }
    public void PlayWin()
    {
        Play(WinSound);
    }
    public void PlayDraw()
    {
        Play(DrawSound);
    }

    public void SetVolume(float volume)
    {
        if (audioSource == null) return;
        audioSource.volume = volume;
        PlayerPrefs.SetFloat(VolumeKey, volume);
        PlayerPrefs.Save();
    }
}
