using UnityEngine;

public class Batanim : MonoBehaviour
{
    private Animator Anim;
    private bool batpivot;
    public Animator playerAnim;

    private void Awake() {
        Anim = GetComponent<Animator>();
    }
    private void Update() {
        if(playerAnim != null)
        change();
    }
    private void change()
    {
        batpivot = playerAnim.GetBool("ispickup"); 
            Anim.SetBool("IsPickup",batpivot);
    }
}
