using UnityEngine;
using UnityEngine.InputSystem;


//list of sound clips - this corresponds to the public array 'audioclips' in the editor
public enum Sounds
{
    bgTune1,
    bgTune2,
    shoot,
    beep,
}


//list of audio channels
public enum AudioChannel
{
    Music,
    Sfx,
    MaxChannels,
}

public class AudioManager : MonoBehaviour
{
    //reference to this script
    public static AudioManager instance;

    private AudioSource[] channels;
    public AudioClip[] audioClips;


    //play a clip - parameters are: Audio clip number, volume 0.0->1.0f, loop:true/false, channel number
    public void PlayClip(Sounds clipNum, float volume, bool loop, AudioChannel channelNum)
    {
        AudioSource audioSource = channels[(int)channelNum];
        audioSource.clip = audioClips[(int)clipNum];
        audioSource.loop = loop;
        audioSource.volume = volume;
        audioSource.Play();
    }

    //stop the clip playing on the specified audio channel
    public void StopClip(AudioChannel channel)
    {
        channels[(int)channel].Stop();
    }


    private void Awake()
    {
        // store a reference to this script in the static variable so it can be referenced elsewhere{
        instance = this;

        //create a list of audiosource components for the sound channels
        channels = new AudioSource[(int)AudioChannel.MaxChannels];
        for (int i = 0; i < (int)AudioChannel.MaxChannels; i++)
        {
            channels[i] = gameObject.AddComponent<AudioSource>();
        }
    }

    // Update is called once per frame
    void Update()
    {
        // debug code to test everything is working ok
        if (Keyboard.current.digit1Key.wasPressedThisFrame)
        {
            //play a clip when a key is pressed
            AudioManager.instance.PlayClip(Sounds.bgTune2, 1.0f, true, AudioChannel.Music);
        }
        if (Keyboard.current.digit2Key.wasPressedThisFrame)
        {
            //play a clip when a key is pressed
            AudioManager.instance.PlayClip(Sounds.beep, 1.0f, true, AudioChannel.Sfx);
        }
        if (Keyboard.current.digit3Key.wasPressedThisFrame)
        {
            //play a clip when a key is pressed
            AudioManager.instance.PlayClip(Sounds.bgTune1, 1.0f, true, AudioChannel.Music);
        }


        if (Keyboard.current.digit4Key.wasPressedThisFrame)
        {
            //play a clip when a key is pressed
            AudioManager.instance.StopClip(AudioChannel.Music);
        }


    }
}