using System;
using UnityEngine;

public class ArrowPointer : MonoBehaviour
{
    [Header("Target Settings")]
    public Transform target;
    public GameObject Arrow;
    public GameObject key;
    private bool isExit=false;

    private void Awake() {
        Arrow.SetActive(false);
    }
    private void Update()
    {
        if (target == null) return;

        Vector3 direction = target.position - transform.position;

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        transform.rotation = Quaternion.Euler(0, 0, angle);

        IsPıckUp();
    }

    public void IsPıckUp()
    {
        if(key == null && !isExit)
        {
            Arrow.SetActive(true);
        }
        

    }
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("exitzone"))
        {
            Arrow.SetActive(false);
            isExit=true;
        }
    }
}
