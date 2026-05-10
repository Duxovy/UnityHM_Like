using UnityEngine;

public class Batanim : MonoBehaviour
{
    private Vector3 orginScale;
    private Transform currentChildTransform;
    private SpriteRenderer currentRenderer;
    private bool isPicked;
    private bool pickedgun;
    public Animator playerAnim;
    
    private GameObject lastCheckedChild;

    

    private void Update() {
        if (playerAnim == null) return;

        isPicked = playerAnim.GetBool("ispickup");
        pickedgun = playerAnim.GetBool("pickgun");

        if (transform.childCount > 0)
        {
            GameObject currentChild = transform.GetChild(0).gameObject;

            if (currentChild != lastCheckedChild)
            {
                SetupChildRef(currentChild);
            }

        }
            ChangeState();
    }

    private void SetupChildRef(GameObject child)
    {
        lastCheckedChild = child;
        currentRenderer = child.GetComponentInChildren<SpriteRenderer>();
        if (currentRenderer != null)
        {
            currentChildTransform = currentRenderer.transform;
            orginScale = currentChildTransform.localScale;
        }
    }

    private void ChangeState()
    {
        if (currentRenderer == null || currentChildTransform == null) return;

        if (isPicked || pickedgun)
        {
            currentRenderer.enabled = false;
            currentChildTransform.localScale = new Vector3(orginScale.x, 0.66f, orginScale.z);
        }
        else
        {
            currentRenderer.enabled = true;
            currentChildTransform.localScale = orginScale;
        }
    }
}
