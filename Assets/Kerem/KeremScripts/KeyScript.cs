using UnityEngine;
using UnityEngine.InputSystem;

public class StealthLevellKeyScript : MonoBehaviour
{
    public GameObject player, key, door;
    public InputActionReference interactRef;
    public GameObject PressE;
    float distanceToPlayer;
    Rigidbody2D doorRb;
    void Awake()
    {
        if (PressE != null)
    {
        PressE.SetActive(false);
    }
        doorRb = door.GetComponent<Rigidbody2D>();
    }
    void OnEnable()
    {
        if (interactRef != null && interactRef.action != null)
        {
            interactRef.action.Enable();
        }
    }

    void OnDisable()
    {
        if (interactRef != null && interactRef.action != null)
        {
            interactRef.action.Disable();
        }
    }
    void Update()
    {
        if(interactRef.action.WasPressedThisFrame())
        {
            distanceToPlayer = Vector3.Distance(transform.position, player.transform.position);
            if (distanceToPlayer <= 2f)
            {
                Destroy(gameObject);
                doorRb.constraints &= ~RigidbodyConstraints2D.FreezeRotation;
            }
        } 
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
        Debug.Log("OYUNCU ANAHTARA DEĞDİ!");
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
