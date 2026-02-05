using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public AudioClip sound_1;
    public AudioSource audio_source;
    public string sound_to_play;
    public string current_sound;

    public void HandleSound(){

        if(sound_to_play == current_sound){

                return;
            }else if(sound_to_play == "nothing"){

                audio_source.Stop();
                current_sound = sound_to_play;
                return;
            }
            else
            {
                audio_source.Play();

                current_sound = sound_to_play;

        }

    }
    void Awake()
    {

        audio_source = GetComponent<AudioSource>();
        audio_source.clip = sound_1;
    }

}
