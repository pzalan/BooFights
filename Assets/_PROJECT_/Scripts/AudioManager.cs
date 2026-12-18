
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
    [SerializeField] private AudioClip _SlotMachineSpinSound;
    [SerializeField] private AudioClip _EnemyDeathClip;

    [SerializeField] public AudioSource _sfxAudioSource;
    [SerializeField] private AudioSource _backgroundMusicAudioSource;
    [SerializeField] private AudioSource _deathBackgrounMusicSource;
    [SerializeField] private AudioSource _winGameMusicSource;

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

    public void PlayEnemyDeathSound(){
        PlaySound(_EnemyDeathClip);
    }

    public void PlayDeathClip(){
        if(_backgroundMusicAudioSource != null && _backgroundMusicAudioSource.isPlaying){
            _backgroundMusicAudioSource.Stop();
            if(_deathBackgrounMusicSource != null && _deathBackgrounMusicSource.isPlaying == false && _backgroundMusicAudioSource.isPlaying == false){
            _deathBackgrounMusicSource.Play();}
        }
    }

    public void PlayWinClip()
{
    if (_backgroundMusicAudioSource != null && _backgroundMusicAudioSource.isPlaying){
        _backgroundMusicAudioSource.Stop();
    }

    if (_deathBackgrounMusicSource != null && _deathBackgrounMusicSource.isPlaying){
        _deathBackgrounMusicSource.Stop();
    }

    if (_winGameMusicSource != null && _winGameMusicSource.isPlaying == false){
        _winGameMusicSource.Play();
    }
}

    public void StopDeathClip(){
        if(_deathBackgrounMusicSource != null && _deathBackgrounMusicSource.isPlaying){
            _deathBackgrounMusicSource.Stop();
        }
    }

    public void PlayBackgroundMusic(){
        if(_deathBackgrounMusicSource != null && _deathBackgrounMusicSource.isPlaying){
            _deathBackgrounMusicSource.Stop();
        }

        if(_backgroundMusicAudioSource != null && _backgroundMusicAudioSource.isPlaying == false){
            _backgroundMusicAudioSource.Play();
        }
    }

    public void PlaySlotMachineSpinClip(){
        PlaySound(_SlotMachineSpinSound);
    }

    private void PlaySound(AudioClip clip){
        _sfxAudioSource.PlayOneShot(clip);
    }
    
}
