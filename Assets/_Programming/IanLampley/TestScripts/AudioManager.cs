using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public struct SerializableTuple<T1, T2>
{
    public T1 soundName;
    public T2 sound;

    public SerializableTuple(T1 item1, T2 item2)
    {
        soundName = item1;
        sound = item2;
    }
}

public class AudioManager : MonoBehaviour
{
    [SerializeField]
    private List<SerializableTuple<string, AudioClip>> musicList;

    private Dictionary<string, AudioClip> music = new();

    [SerializeField]
    private List<SerializableTuple<string, AudioClip>> sfxList;

    private Dictionary<string, AudioClip> sfx = new();

    public static AudioManager instance;

    public AudioSource musicSource;
    public AudioSource sfxSource;

    private void Awake()
    {
        if(instance == null)
        {
            instance = this;

            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        for(int i = 0; i < musicList.Count; i++)
        {
            music.Add(musicList[i].soundName, musicList[i].sound);
        }
        for(int i = 0; i < sfxList.Count; i++)
        {
            sfx.Add(sfxList[i].soundName, sfxList[i].sound);
        }
        PlayMusic("Level_1");
    }

    public void PlayMusic(string musicName)
    {
        musicSource.clip = music[musicName];
        musicSource.Play();
    }

    public void PlaySound(AudioSource source, string soundName)
    {
        source.clip = sfx[soundName];
        source.Play();
    }
}
