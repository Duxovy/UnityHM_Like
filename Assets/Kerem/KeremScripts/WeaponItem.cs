using UnityEngine;
public enum WeaponType
{
    Melee,
    Firearm
}
public class WeaponItem : MonoBehaviour
{
    public WeaponType type;
}
