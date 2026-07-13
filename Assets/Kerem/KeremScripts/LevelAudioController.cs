using UnityEngine;
public class LevelAudioController : MonoBehaviour
{
    public AudioClip levelMusic;
    void Start()
    {
        if (MusicManager.instance != null)
        {
            MusicManager.instance.ChangeMusic(levelMusic);
        }
    }
}
