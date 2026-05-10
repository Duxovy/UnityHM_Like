using UnityEngine;

public class Batanim : MonoBehaviour
{
    private Vector3 orginScale;
    private Transform currentChildTransform;
    private SpriteRenderer currentRenderer;
    private bool isPicked;
    public Animator playerAnim;
    
    // Aynı objeyi defalarca bulmamak için kontrol değişkeni
    private GameObject lastCheckedChild;

    private void Awake() {
    
}

    private void Update() {
        if (playerAnim == null) return;

        isPicked = playerAnim.GetBool("ispickup");

        // 1. EĞER ÇOCUK VARSA VE YENİ BİR OBJE GELMİŞSE (Sopa ele alınmışsa)
        if (transform.childCount > 0)
        {
            GameObject currentChild = transform.GetChild(0).gameObject;

            // Performans: Sadece çocuk değiştiğinde bileşenleri al
            if (currentChild != lastCheckedChild)
            {
                SetupChildReferences(currentChild);
            }

        }
            ChangeState();
    }

    private void SetupChildReferences(GameObject child)
    {
        lastCheckedChild = child;
        currentRenderer = child.GetComponentInChildren<SpriteRenderer>();
        if (currentRenderer != null)
        {
            currentChildTransform = currentRenderer.transform;
            orginScale = currentChildTransform.localScale; // Gerçek orijinal boyutu bir kez kaydet
        }
    }

    private void ChangeState()
    {
        if (currentRenderer == null || currentChildTransform == null) return;

        if (isPicked)
        {
            // Görseli kapat ve sadece ÇOCUĞUN scale'ini değiştir
            currentRenderer.enabled = false;
            currentChildTransform.localScale = new Vector3(orginScale.x, 0.66f, orginScale.z);
        }
        else
        {
            // Görseli aç ve eski haline dön
            currentRenderer.enabled = true;
            currentChildTransform.localScale = orginScale;
        }
    }
}
