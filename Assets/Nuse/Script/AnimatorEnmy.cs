using UnityEditor.Timeline;
using UnityEngine;

public class EnmyAnim : MonoBehaviour
{
    public GameObject deatheffct;

    private void OnDestroy() {
        if(gameObject.scene.isLoaded)
        {
            Instantiate(deatheffct,transform.position, transform.rotation);
        }
    }
}
