using UnityEngine;

public class InfoTrigger : MonoBehaviour
{
    public GameObject obje;

    private void Awake()
    {
        obje.SetActive(false);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("temas");
        if(obje !=null)
        if (other.CompareTag("Player"))
        {
            obje.SetActive(true);
            Destroy(obje,3f);
        }
    }
    // void OnTriggerExit2D(Collider2D other)
    // {
    //     if (other.CompareTag("Player"))
    //     {
    //         obje.SetActive(false);
    //     }
    // }
}
