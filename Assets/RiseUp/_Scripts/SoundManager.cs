using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager instance;

    public AudioSource bgAudioSource;
    public AudioClip mainBgAudioClip;


    private void Awake()
    {
        if(!instance)
        {
            instance = this;
        }
        else
        {
            Destroy(this);
        }

        InitialValue();
        //playBgMusic();
    }

    public void InitialValue()
    {
        bgAudioSource.playOnAwake = false;
        bgAudioSource.loop = true;
        if(GameConfig.getMusicStatus()==0)
        {
            bgAudioSource.mute = true;
        }
        else
        {
            bgAudioSource.mute = false;
        }

        bgAudioSource.volume = 0.5f;

    }

    public void playBgMusic()
    {
        // conditions can be added here for multiple scenes
        bgAudioSource.clip = mainBgAudioClip;
        bgAudioSource.Play();
    }

    public void muteMusic()
    {
        if(GameConfig.getMusicStatus()==0)
        {
            GameConfig.setMusicStatus(1);
            bgAudioSource.mute = false;
        }
        else
        {
            GameConfig.setMusicStatus(0);
            bgAudioSource.mute = true;
        }
    }

}
