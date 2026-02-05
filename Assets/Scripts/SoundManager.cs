using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance;

    public float SfxVolume => PlayerPrefs.GetFloat("SFXVolume", 1f);
    public float MusicVolume => PlayerPrefs.GetFloat("MusicVolume", 1f);

    [SerializeField] private AudioSource musicSource;


    [SerializeField] private GameObject audioPlayerPrefab;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

    }

    private void Start()
    {
        if (!musicSource)
        {
            musicSource = GameObject.FindWithTag("MainCamera").GetComponent<AudioSource>();
        }

        if (musicSource && !musicSource.isPlaying)
            musicSource.Play();
    }

    public void PlaySFX(AudioClip clip, Vector3 position, float volume = 1, float pitch = 1)
    {
        GameObject audioObject = ObjectPool.Instance.GetPooledObject(audioPlayerPrefab);
        AudioSource audioSource = audioObject.GetComponent<AudioSource>();
        audioObject.transform.position = position;
        audioSource.clip = clip;
        audioSource.volume = volume * SfxVolume;
        audioSource.pitch = pitch;
        audioObject.SetActive(true);
        audioSource.enabled = true; 
        audioSource.Play();

        StartCoroutine(ObjectPool.ReturnToPoolAfterDelay(audioSource.gameObject, clip.length));
        
    }


    public void SetSFXVolume(float volume)
    {
        PlayerPrefs.SetFloat("SFXVolume", volume);
        PlayerPrefs.Save();
    }

    public void SetMusicVolume(float volume)
    {
        PlayerPrefs.SetFloat("MusicVolume", volume);
        PlayerPrefs.Save();
        musicSource.volume = volume;
    }
}