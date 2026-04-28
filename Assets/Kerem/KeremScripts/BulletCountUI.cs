using UnityEngine;
using TMPro;
public class BulletCountUI : MonoBehaviour
{
    [SerializeField] GameObject weaponHolder;
    [SerializeField] GameObject bulletCount;
    [SerializeField] TextMeshProUGUI bulletCountText;
    void Update()
    {
        Firearm firearmScript = weaponHolder.GetComponentInChildren<Firearm>();
        Attack attackScript = weaponHolder.GetComponent<Attack>();
        if((attackScript.activeWeapon != null) && attackScript.activeWeapon.CompareTag("Pistol"))
        {
            bulletCount.SetActive(true);
            if(firearmScript.pistolMag > 0)
            {
                bulletCountText.text = firearmScript.pistolMag.ToString();
            }
            else
            {
                bulletCountText.text = "0";
            }
            Debug.Log(attackScript.activeWeapon.name);
        }
        else
        {
            bulletCount.SetActive(false);
        }
    }
}