using UnityEngine;
[RequireComponent(typeof(AudioSource))]
public class PhoneRing : MonoBehaviour
{
    public AudioSource audioSource => GetComponent<AudioSource>();
    public void OnPhoneStart()
    {
        audioSource.loop = true;
        audioSource.Play();

    }

    public void OnPhoneStop()
    {
        audioSource.loop = false;
    }
}
