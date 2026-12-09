using UnityEngine;

public class PhoneAnimation : MonoBehaviour
{
    [SerializeField] private Animator phoneAnimator; 

    public void StartRinging()
    {
        phoneAnimator.SetBool("IsRinging", true);
    }


    public void StopRinging()
    {
        phoneAnimator.SetBool("IsRinging", false);
            
            
            
    }
}
