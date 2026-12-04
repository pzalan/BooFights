
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance; 

    [SerializeField] private AudioClip _dashSound;
    [SerializeField] private AudioClip _shootSound;
    [SerializeField] private AudioClip _hurtSound;
    [SerializeField] private AudioClip _reloadSound;
    [SerializeField] private AudioClip _deathClip;

    [SerializeField] private AudioSource _sfxAudioSource;
    [SerializeField] private AudioSource _backgroundMusicAudioSource;

    float _startingVolume;

    private void Awake(){
        MakeSingleton();

        _startingVolume = _backgroundMusicAudioSource.volume;

        if(_backgroundMusicAudioSource.isPlaying == false){
            _backgroundMusicAudioSource.Play();
        }
    }

    private void MakeSingleton(){
        if(instance == null){
            instance = this;
            DontDestroyOnLoad(gameObject);
        }else{
            Destroy(gameObject);
        }
    }

    public void PlayDashSound(){
        PlaySound(_dashSound);
    }

    public void PlayShootSound(){
        PlaySound(_shootSound);
    }

    public void PlayHurtSound(){
        PlaySound(_hurtSound);
    }

    public void PlayReloadSound(){
        PlaySound(_reloadSound);
    }

    public void PlayDeathClip(){
        if(_backgroundMusicAudioSource != null && _backgroundMusicAudioSource.isPlaying){
            _backgroundMusicAudioSource.Stop();
        }
        PlaySound(_deathClip);
    }

    private void PlaySound(AudioClip clip){
        _sfxAudioSource.PlayOneShot(clip);
    }
    
}
