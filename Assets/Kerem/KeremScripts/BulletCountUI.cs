using UnityEngine;
using TMPro;
public class BulletCountUI : MonoBehaviour
{
    [SerializeField] GameObject weaponHolder;
    [SerializeField] TextMeshProUGUI bulletCountText;
    public void UpdateBulletCountUI()
    {
        Firearm firearmScript = weaponHolder.GetComponentInChildren<Firearm>();
        if(firearmScript != null)
        {
            bulletCountText.text = firearmScript.pistolMag.ToString();
        }
    }
}
