using UnityEngine;

public class PressEScript : MonoBehaviour
{
    public GameObject PressE;
    private void Awake() {
        PressE.SetActive(false);
    }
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
