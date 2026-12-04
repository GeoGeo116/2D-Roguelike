using System;
using System.Collections.Generic;
using UnityEngine;

public static class QuestEvents
{
    public static event Action EnemyKilled;
    public static event Action RoomCleared;
    public static event Action<int> LevelReached;

    public static void RaiseEnemyKilled() { EnemyKilled?.Invoke(); }
    public static void RaiseRoomCleared() { RoomCleared?.Invoke(); }
    public static void RaiseLevelReached(int level) { LevelReached?.Invoke(level); }
}

public enum QuestGoal { KillEnemies, ClearRooms, ReachLevel }

[Serializable]
public class Quest
{
    public string title = "New Quest";
    public QuestGoal goal = QuestGoal.KillEnemies;
    public int target = 5;
    public string rewardText = "Reward: +1 heart";

    [HideInInspector] public int progress;
    [HideInInspector] public bool completed;
}

public class QuestManager : MonoBehaviour
{
    public static QuestManager Instance;

    public List<Quest> availableQuests = new List<Quest>
    {
        new Quest { title = "Killer", goal = QuestGoal.KillEnemies, target = 5,  rewardText = "Reward: +1 heart" },
        new Quest { title = "Slayer",          goal = QuestGoal.KillEnemies, target = 12, rewardText = "Reward: a new weapon" },
        new Quest { title = "Room Sweeper",    goal = QuestGoal.ClearRooms,  target = 3,  rewardText = "Reward: +damage" },
        new Quest { title = "Riser",         goal = QuestGoal.ReachLevel,  target = 5,  rewardText = "Reward: a healing potion" },
    };

    public bool startRandomQuestOnPlay = true;

    public Quest Active { get; private set; }
    public event Action<Quest> QuestCompleted;

    void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        QuestEvents.EnemyKilled += OnEnemyKilled;
        QuestEvents.RoomCleared += OnRoomCleared;
        QuestEvents.LevelReached += OnLevelReached;
    }

    void OnDestroy()
    {
        if (Instance != this) return;
        QuestEvents.EnemyKilled -= OnEnemyKilled;
        QuestEvents.RoomCleared -= OnRoomCleared;
        QuestEvents.LevelReached -= OnLevelReached;
    }

    void Start()
    {
        if (Instance == this && startRandomQuestOnPlay)
            StartRandomQuest();
    }

    public void StartRandomQuest()
    {
        if (availableQuests.Count == 0) return;
        StartQuest(availableQuests[UnityEngine.Random.Range(0, availableQuests.Count)]);
    }

    public void StartQuest(Quest quest)
    {
        quest.progress = 0;
        quest.completed = false;
        Active = quest;
        Debug.Log("Quest started: " + quest.title + " (" + quest.target + ")");
    }

    void OnEnemyKilled() { AddProgress(QuestGoal.KillEnemies, 1); }
    void OnRoomCleared() { AddProgress(QuestGoal.ClearRooms, 1); }

    void OnLevelReached(int level)
    {
        if (Active == null || Active.completed || Active.goal != QuestGoal.ReachLevel) return;
        Active.progress = Mathf.Max(Active.progress, level);
        CheckComplete();
    }

    void AddProgress(QuestGoal goal, int amount)
    {
        if (Active == null || Active.completed || Active.goal != goal) return;
        Active.progress += amount;
        CheckComplete();
    }

    void CheckComplete()
    {
        if (Active.progress < Active.target) return;

        Active.completed = true;
        Debug.Log("Quest complete: " + Active.title + " | " + Active.rewardText);
        QuestCompleted?.Invoke(Active);   // rewards in here later
    }

    // temporary display for test
    void OnGUI()
    {
        if (Active == null) return;

        string s = Active.title + ": " + Mathf.Min(Active.progress, Active.target) + "/" + Active.target;
        if (Active.completed) s += "  COMPLETE! " + Active.rewardText;

        GUI.Label(new Rect(10, 10, 600, 25), s);
    }

    [ContextMenu("Fake Enemy Kill")]
    void FakeKill() { QuestEvents.RaiseEnemyKilled(); }
}