using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager i;
    public AudioSource music;
    public AudioSource UI;
    public AudioSource SFX;
    public List<AudioClip> songs;
    public AudioClip Tutorial;
    public AudioClip BGM;
    public AudioSource Metronome;
    public AudioClip Choice;
    public AudioClip Cancel;
    public AudioClip SongScroll;
    public AudioClip GameClear;
    public AudioClip Explosion;
    void Awake()
    {
        i = this;
    }
    void Start()
    {
        SetBGM();
    }
    public void SetBGM()
    {
        music.clip = BGM;
        AudioManager.i.music.loop = true;
        AudioManager.i.PlaySong();
    }
    public void ChangeSong(AudioClip audio)
    {
        music.clip = audio;
    }
    public void PlayUI(AudioClip audio)
    {
        UI.PlayOneShot(audio);
    }
    public void PlaySFX(AudioClip audio)
    {
        SFX.PlayOneShot(audio);
    }
    public void PlaySong()
    {
        music.Play();
    }
    public void StopSong()
    {
        music.Stop();
    }
    
}
