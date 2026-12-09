using UnityEngine;
using UnityEngine.UI;
public class AditionalEventFunctionality : MonoBehaviour
{
    public static AditionalEventFunctionality instance;

    public void TestFunction()
    {
        Debug.Log("It worked!");
    }

    public void SetMaxWage(float maxWage)
    {
        PlayerManager pm = FindAnyObjectByType<PlayerManager>();
        if (pm == null) return;

        pm.SetMaxWage(maxWage);
    }

    public void SetWage(float wage)
    {
        PlayerManager pm = FindAnyObjectByType<PlayerManager>();
        if (pm == null) return;

        pm.SetWage(wage);
    }

    public void UnlockLegislature()
    {
        GameObject legislatureTab = GameObject.FindGameObjectWithTag("LegislatureRevealButton");
        if (legislatureTab == null) return;

        Debug.Log("Legislature Unlocked!");
        legislatureTab.GetComponent<Image>().enabled = true;
        legislatureTab.GetComponent<BoxCollider2D>().enabled = true;
    }

    public void UnlockPhone()
    {
        GameObject phoneTab = GameObject.FindGameObjectWithTag("PhoneButton");
        if (phoneTab == null) return;
        Debug.Log("Phone Unlocked!");
        phoneTab.GetComponent<Button>().interactable = true;
        phoneTab.GetComponent<Image>().enabled = true;
    }

    public void UnlockBomb()
    {
        GameObject bombButton = GameObject.FindGameObjectWithTag("BombButton");
        if (bombButton == null) return;

        bombButton.GetComponent<Button>().interactable = true;
        bombButton.GetComponent<Image>().enabled = true;
    }

    public void PlaySound(AudioClip clip)
    {
        GameObject audioSourceObject = new GameObject("AudioSource");
        AudioSource audioSource = audioSourceObject.AddComponent<AudioSource>();
        audioSource.clip = clip;
        audioSource.Play();
    }

    public void StartScreenShake(float intensity)
    {
        // Implementation for screen shake effect
    }
}
