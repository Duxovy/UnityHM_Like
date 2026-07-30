using UnityEngine;
using UnityEngine.Pool;
public class Bullet : MonoBehaviour
{
    IObjectPool<Bullet> pool;
    Rigidbody2D rb;
    public float lifeTime = 5f;
    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }
    public void SetPool(IObjectPool<Bullet> poolRef)
    {
        pool = poolRef;
    }
    void OnCollisionEnter2D(Collision2D collision)
    {
        rb.linearVelocity = Vector2.zero;
        Melee meleeScript = FindAnyObjectByType<Melee>();
        if (meleeScript != null)
        {
            Debug.Log("Collision");
            meleeScript.DealDamage(collision.gameObject);
        }
        pool.Release(this);
    }
    void Deactivate()
    {
        pool.Release(this);
    }
    void OnEnable()
    {
        Invoke("Deactivate", lifeTime);
    }
    void OnDisable()
    {
        CancelInvoke("Deactivate");
    }
}