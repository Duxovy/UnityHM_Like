using UnityEngine;
public class SceneAudioController : MonoBehaviour
{
    void Start()
    {
        if (MusicManager.instance != null)
        {
            MusicManager.instance.EnableLowPass();
        }
    }
}