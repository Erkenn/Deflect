using UnityEngine;
using System.Collections.Generic;

public class AchievementsWidget : MonoBehaviour
{
    [SerializeField] private AchievementSystem achievementSystem;

    [Header("Перетащи сюда 5 карточек из сцены")]
    [SerializeField] private AchievementItemUI[] items = new AchievementItemUI[5];

    void Start()
    {
        if (GameDataManager.Instance != null)
            GameDataManager.Instance.OnAchievementsChanged += Refresh;

        Refresh();
    }

    void OnDestroy()
    {
        if (GameDataManager.Instance != null)
            GameDataManager.Instance.OnAchievementsChanged -= Refresh;
    }

    public void Refresh()
    {
        var gd = GameDataManager.Instance;
        if (gd == null || items.Length == 0) return;

        int totalAch = achievementSystem.GetTotalCount();
        List<int> sortedIndices = new List<int>();
        for (int i = 0; i < totalAch; i++) sortedIndices.Add(i);

        sortedIndices.Sort((a, b) =>
        {
            bool aUnlocked = gd.AchievementUnlocked[a];
            bool bUnlocked = gd.AchievementUnlocked[b];
            int aProg = gd.AchievementProgress[a];
            int bProg = gd.AchievementProgress[b];

            if (aUnlocked && !bUnlocked) return -1;
            if (!aUnlocked && bUnlocked) return 1;

            if (!aUnlocked && !bUnlocked)
            {
                if (aProg > 0 && bProg == 0) return -1;
                if (aProg == 0 && bProg > 0) return 1;
            }

            return a.CompareTo(b);
        });

        for (int i = 0; i < items.Length; i++)
        {
            if (i < sortedIndices.Count)
            {
                int originalIndex = sortedIndices[i];
                var def = achievementSystem.GetAchievement(originalIndex);

                items[i].gameObject.SetActive(true);

                items[i].Bind(originalIndex, def, gd);
            }
            else
            {
                items[i].gameObject.SetActive(false);
            }
        }
    }
}
