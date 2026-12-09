using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

public class BombManager : MonoBehaviour
{
    [System.Serializable]
    public struct Events
    {
        public UnityEvent OnNewNPC;
        public UnityEvent OnCompletion;
        public UnityEvent OnFail;
    }
    public Events events;

    [System.Serializable]
    public struct References
    {
        public GameManager gameManager;
        public NPCAnger angerManager;
        
        public TextMeshProUGUI pressCountText;

    }
    public References references;

    public int targetPresses;
    private int pressCount;

    private bool clickable;

    public void NewNPC(InGameEvent newNPC)
    {
        ResetMinigame();
        clickable = true;
        references.pressCountText.text = targetPresses.ToString();
        references.angerManager.NewNPC(newNPC);
        targetPresses = newNPC.BombPressCount;
        events.OnNewNPC?.Invoke();
    }


    [ContextMenu("Reset Minigame")]
    public void ResetMinigame()
    {
        references.angerManager.ResetAnger();
        pressCount = 0;
    }
    public void PressButton()
    {
        pressCount++;
        references.pressCountText.text = (targetPresses - pressCount).ToString();
        if(pressCount >= targetPresses)
        {
            CompleteNPC();
        }
    }
    public void CompleteNPC()
    {
        Debug.Log("Won NPC!");
        clickable = false;
        references.pressCountText.text = "";
        events.OnCompletion?.Invoke();
        ResetMinigame();
        references.gameManager.NPCCompleted(NPCType.Bomb);
    }
}
