using UnityEngine;

public class MissionsWidget : MonoBehaviour
{
    [SerializeField] private MissionSystem missionSystem;

    [Header("3 карточки из сцены")]
    [SerializeField] private MissionItemUI[] missionItems = new MissionItemUI[3];

    void Start()
    {
        if (GameDataManager.Instance != null)
            GameDataManager.Instance.OnMissionsChanged += Refresh;

        Refresh();
    }

    void OnDestroy()
    {
        if (GameDataManager.Instance != null)
            GameDataManager.Instance.OnMissionsChanged -= Refresh;
    }

    public void Refresh()
    {
        if (missionItems == null || missionItems.Length == 0) return;
        var gd = GameDataManager.Instance;
        if (gd == null) return;

        for (int i = 0; i < missionItems.Length; i++)
        {
            var def = missionSystem.GetMission(i);

            if (def == null)
            {
                if (missionItems[i] != null) missionItems[i].gameObject.SetActive(false);
                continue;
            }

            if (missionItems[i] != null)
            {
                missionItems[i].gameObject.SetActive(true);
                missionItems[i].Bind(i, def, gd);
            }
        }
    }
}
