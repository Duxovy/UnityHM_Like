using UnityEngine;
using UnityEngine.Pool;
public class Firearm : MonoBehaviour
{
    public int pistolMag;
    public Bullet bulletPrefab;
    public Transform firePoint;
    public float bulletSpeed = 20f;
    IObjectPool<Bullet> bulletPool;
    public AudioSource PistolSoundSource;
    public AudioClip PistolSoundClip;
    
    void Start()
    {
        bulletPool = new ObjectPool<Bullet>(
            createFunc: CreateBullet,
            actionOnGet: OnTakeFromPool,
            actionOnRelease: OnReturnedToPool,
            actionOnDestroy: DestroyBullet,
            collectionCheck: false,
            defaultCapacity: 100,
            maxSize: 10000
        );
    }
    Bullet CreateBullet()
    {
        Bullet newBullet = Instantiate(bulletPrefab);
        newBullet.SetPool(bulletPool);
        return newBullet;
    }
    void OnTakeFromPool(Bullet bullet)
    {
        bullet.transform.position = firePoint.position;
        bullet.transform.rotation = firePoint.rotation;
        bullet.gameObject.SetActive(true);
    }
    void OnReturnedToPool(Bullet bullet)
    {
        bullet.gameObject.SetActive(false);
    }
    void DestroyBullet(Bullet bullet)
    {
        Destroy(bullet.gameObject);
    }
    public void Shoot()
    {
        if(pistolMag <= 0)
        {
            return;
        }
        if(pistolMag > 0)
        {
            Bullet activeBullet = bulletPool.Get();
            Rigidbody2D rb = activeBullet.GetComponent<Rigidbody2D>();
            rb.linearVelocity = firePoint.up * bulletSpeed;
        }
        PistolSoundSource.PlayOneShot(PistolSoundClip);
        pistolMag--;
    }
}