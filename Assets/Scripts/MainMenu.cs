using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
public class MainMenu : MonoBehaviour
{
    public Button Sound;
    public Sprite SoundOn;
    public Sprite SoundOff;
    bool ispressed=true;
    float vol;
    Button sprite_;
    
    private void Start()
    {
        if (PlayerPrefs.HasKey("volume")){
            vol = PlayerPrefs.GetFloat("volume");
            AudioListener.volume = vol;
            if (vol == 0)
            {
                Sound.image.sprite = SoundOff;
            }
            else
            {
                Sound.image.sprite = SoundOn;
            }
        }
    }
    public void Play(int levelNumber)
    {
        SceneManager.LoadScene(levelNumber);
    }

    public void SoundOnOff()
    {
        if (ispressed)
        {
            AudioListener.volume = 0;
            vol = AudioListener.volume;
            PlayerPrefs.SetFloat("volume", vol);
            
            Sound.image.sprite = SoundOff;
            sprite_.image.sprite = Sound.image.sprite;
            ispressed = false;
        }
        else
        {
            AudioListener.volume = 1;
            vol = AudioListener.volume;
            PlayerPrefs.SetFloat("volume", vol);
            Sound.image.sprite = SoundOn;
            ispressed = true;
        }
    }
    
}
