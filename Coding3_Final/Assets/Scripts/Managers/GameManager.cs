using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class GameManager : MonoBehaviour
{
    [System.Serializable]
    public struct GroceryGame
    {
        public List<InGameEvent> GroceryTimeline;
        public GroceryManager groceryManager;
        public int eventIndex;

        [HideInInspector] public bool completed;
    }
    [Header("Grocery Game")]
    public GroceryGame groceryGame;

    [System.Serializable]
    public struct PhoneGame
    {
        public List<InGameEvent> PhoneTimeline;
        public PhoneManager phoneManager;
        public int eventIndex;
        [HideInInspector] public bool completed;

    }
    [Header("Phone Game")]
    public PhoneGame phoneGame;

    [System.Serializable]
    public struct LegislatureGame
    {
        public List<InGameEvent> LegislatureTimeline;
        public LegislatureManager legislatureManager;
        public int eventIndex;
        [HideInInspector] public bool completed;

    }
    [Header("Legislature Game")]
    public LegislatureGame legislatureGame;

    [System.Serializable]
    public struct BombGame
    {
        public List<InGameEvent> BombTimeline;

        public BombManager bombManager;
        public int eventIndex;
        [HideInInspector] public bool completed;

    }
    [Header("Bomb Game")]
    public BombGame bombGame;

    [System.Serializable]

    public struct Events
    {
        public UnityEvent OnGameWin;
        
        public UnityEvent OnGameLose;
    }

    public Events events;

    public PlayerManager playerManager => GameObject.FindAnyObjectByType<PlayerManager>();
    private List<GameObject> activeLocks = new List<GameObject>();

    [SerializeField] private Transform LockParent;
    [SerializeField] private Transform KeyParent;
    private List<GameObject> earnedKeys = new List<GameObject>();
    private void Awake()
    {
        groceryGame.eventIndex = 0;
        groceryGame.completed = false;
        phoneGame.eventIndex = 0;
        phoneGame.completed = false;
        legislatureGame.eventIndex = 0;
        legislatureGame.completed = false;
        bombGame.eventIndex = 0;
        bombGame.completed = false;

    }
    private void Start()
    {
        SendNPC(NPCType.Grocery);
        SendNPC(NPCType.Legislature);
        SendNPC(NPCType.Phone);
        SendNPC(NPCType.Bomb);
    }
    public void NextNPC(NPCType nextType)
    {
        //based on NPC type, cue next part.
        switch (nextType)
        {
            case NPCType.Grocery:
                groceryGame.eventIndex++;
                if (groceryGame.eventIndex >= groceryGame.GroceryTimeline.Count)
                {
                    groceryGame.completed = true;
                    CheckWin();
                }
                break;
            case NPCType.Phone:
                phoneGame.eventIndex++;
                if (phoneGame.eventIndex >= phoneGame.PhoneTimeline.Count)
                {
                    phoneGame.completed = true;
                    CheckWin();
               }
                break;
            case NPCType.Legislature:
                legislatureGame.eventIndex++;
                if (legislatureGame.eventIndex >= legislatureGame.LegislatureTimeline.Count)
                {
                    legislatureGame.completed = true;
                    CheckWin();
                }
                break;
            case NPCType.Bomb:
                bombGame.eventIndex++;
                if (bombGame.eventIndex >= bombGame.BombTimeline.Count)
                {
                    bombGame.completed = true;
                    CheckWin();
                }
                break;
        }
    }
    public void SendNPC(NPCType from)
    {

        switch (from)
        {
            case NPCType.Grocery:
                if (groceryGame.completed) break;
                RouteEvent(groceryGame.GroceryTimeline[groceryGame.eventIndex], from);
                break;
            case NPCType.Phone:
                if (phoneGame.completed) break;
                RouteEvent(phoneGame.PhoneTimeline[phoneGame.eventIndex], from);
                break;
            case NPCType.Legislature:
                if (legislatureGame.completed) break;
                RouteEvent(legislatureGame.LegislatureTimeline[legislatureGame.eventIndex], from);
                break;
            case NPCType.Bomb:
                if (bombGame.completed) break;
                RouteEvent(bombGame.BombTimeline[bombGame.eventIndex], from);
                break;
        }
    }
   
    private void RouteEvent(InGameEvent current, NPCType target)
    {
        switch (current.eventType)
        {
            case EventType.Wait:
                CreateWaiter(current);
                break;
            case EventType.Lock:
                CreateLock(current);
                break;
            case EventType.Key:
                CreateKey(current);
                break;
            case EventType.NPC:
                switch (current.npcType)
                {
                    case NPCType.Grocery:
                        if (groceryGame.completed) break;
                        groceryGame.groceryManager.NewNPC(current);
                        break;
                    case NPCType.Phone:
                        if (phoneGame.completed) break;
                        phoneGame.phoneManager.NewNPC(current);
                        break;
                    case NPCType.Legislature:
                        if (legislatureGame.completed) break;
                        legislatureGame.legislatureManager.NewNPC(current);
                        break;
                    case NPCType.Bomb:
                        if (bombGame.completed) break;
                        bombGame.bombManager.NewNPC(current);
                        break;
                }
                break;
        }
    }

    public void CreateWaiter(InGameEvent current)
    {
        GameObject waiter = new GameObject();
        Timer waitTimer = waiter.AddComponent<Timer>();
        waitTimer.SetTimerLength(current.waitTime);
        Debug.Log(current.npcType);
        waitTimer.onComplete.AddListener(() => NPCCompleted(current.npcType));
        waitTimer.onComplete.AddListener(() => GameObject.Destroy(waiter));

        waitTimer.ResetTimer(); 
        waitTimer.StartTimer();
    }

    public void CreateLock(InGameEvent current)
    {
        //We need - A list of lock gameobjects that get instantiated when this function is called.
        //A list of all active locks that get added too when this is completed.
        //A checkLock function that iterates through the activeLocks list and checks if their required keys are in the activeKeys list.
        //If so, it calls the OnComplete event for that lock and removes it from the activeLocks list.

        //A unique identifier for each lock and key so they can be matched up. (Must be connectable in inspector but dynamic)
        //Probably a scriptable object that is connected to each key. The unique ID is just the random ID of the scriptable object.

        GameObject Lock = new GameObject();
        Lock.transform.parent = LockParent;
        Lock.name = current.NPCName;
        LockData lockData = Lock.AddComponent<LockData>();
        lockData.SetRequiredKeys(current.CompletionKeys);
        
        lockData.OnComplete.AddListener(() => NPCCompleted(current.npcType));
        lockData.OnComplete.AddListener(() => RemoveLock(Lock));

        activeLocks.Add(Lock);
        CheckActiveLocks();
    }

    public void CreateKey(InGameEvent current)
    {
        GameObject key = new GameObject();
        key.transform.parent = KeyParent;
        key.name = current.name;
        KeyData keyData = key.AddComponent<KeyData>();
        keyData.key = current;

        earnedKeys.Add(key);
        CheckActiveLocks();
        NPCCompleted(current.npcType);
    }
    public void RemoveLock(GameObject Lock)
    {
        if (activeLocks.Contains(Lock))
        {
            activeLocks.Remove(Lock);
            GameObject.Destroy(Lock);
        }
    }

    public void CheckActiveLocks()
    {
        List<InGameEvent> earnedKeyEvents = new List<InGameEvent>();
        for(int i = 0; i < earnedKeys.Count; i++)
        {
            if (earnedKeys[i].GetComponent<KeyData>() != null)
            {
                earnedKeyEvents.Add(earnedKeys[i].GetComponent<KeyData>().key);
            }
        }

        for(int i = 0; i < activeLocks.Count; i++)
        {
            if (activeLocks[i].GetComponent<LockData>() != null)
            {
                activeLocks[i].GetComponent<LockData>().CheckKeys(earnedKeyEvents);
            }
        }

    }
    public void NPCCompleted(NPCType completedType)
    {
        switch (completedType)
        {
            case NPCType.Grocery:
                if (groceryGame.completed) break;
                groceryGame.GroceryTimeline[groceryGame.eventIndex].OnComplete?.Invoke();
                NextNPC(NPCType.Grocery);
                SendNPC(NPCType.Grocery);
                break;
            case NPCType.Phone:
                if (phoneGame.completed) break;
                phoneGame.PhoneTimeline[phoneGame.eventIndex].OnComplete?.Invoke();
                NextNPC(NPCType.Phone);
                SendNPC(NPCType.Phone);
                break;
            case NPCType.Legislature:
                if (legislatureGame.completed) break;
                legislatureGame.LegislatureTimeline[legislatureGame.eventIndex].OnComplete?.Invoke();
                NextNPC(NPCType.Legislature);
                SendNPC(NPCType.Legislature);
                break;
            case NPCType.Bomb:
                if (bombGame.completed) break;
                bombGame.BombTimeline[bombGame.eventIndex].OnComplete?.Invoke();
                NextNPC(NPCType.Bomb);
                SendNPC(NPCType.Bomb);
                break;
        }
    }

    public void InduceFail()
    {
        events.OnGameLose?.Invoke();
    }

    private void CheckWin()
    {
        if(groceryGame.completed && phoneGame.completed && legislatureGame.completed && bombGame.completed)
        {
            events.OnGameWin?.Invoke();
        }
    }
}
