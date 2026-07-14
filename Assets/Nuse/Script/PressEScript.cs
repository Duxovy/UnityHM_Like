using UnityEngine;

public class PressEScript : MonoBehaviour
{
    public GameObject PressE;
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (PressE != null)
            {
                PressE.SetActive(true);
            }
        }
    }
    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (PressE != null)
            {
                PressE.SetActive(false);
            }
        }
    }
}
