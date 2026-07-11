using UnityEngine;
public class MusicManager : MonoBehaviour
{
    public static MusicManager instance;
    AudioLowPassFilter lowPassFilter;
    void Awake()
    {
        if (instance != null)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        DontDestroyOnLoad(gameObject);
        lowPassFilter = GetComponent<AudioLowPassFilter>();
    }
    public void EnableLowPass()
    {
        if (lowPassFilter != null)
        {
            lowPassFilter.enabled = true;
            lowPassFilter.cutoffFrequency = 500f;
        }
    }
    public void DisableLowPass()
    {
        if (lowPassFilter != null)
        {
            lowPassFilter.enabled = false;
        }
    }
    public void ChangeMusic(AudioClip newTrack)
    {
        AudioSource audioSource = GetComponent<AudioSource>();
        if (audioSource != null && newTrack != null)
        {
            if(audioSource.clip == newTrack)
            {
                DisableLowPass();
                return;
            }
            audioSource.Stop();
            audioSource.clip = newTrack;
            audioSource.Play();
            DisableLowPass();
        }
    }
}