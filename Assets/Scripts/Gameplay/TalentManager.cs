using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TalentManager : MonoBehaviour
{
    [Serializable]
    public struct TalentIcon
    {
        public TalentId id;
        public Sprite sprite;
    }

    [SerializeField] private PlayerStats playerStats;

    [Header("Свой интерфейс (необязательно)")]
    [SerializeField] private GameObject panel;
    [SerializeField] private TalentCardUI[] cards = new TalentCardUI[3];

    [Header("Для временного интерфейса")]
    [SerializeField] private TMP_FontAsset placeholderFont;

    [Header("Иконки талантов (по желанию)")]
    [SerializeField] private TalentIcon[] icons;

    private readonly List<TalentId> _offered = new List<TalentId>();
    private Action _onChosen;

    void Awake()
    {
        if (panel == null || cards == null || cards.Length == 0 || cards[0] == null)
            BuildPlaceholderUI();

        panel.SetActive(false);
    }

    public void ShowSelection(Action onChosen)
    {
        _onChosen = onChosen;

        var pool = new List<TalentId>();
        foreach (var def in TalentLibrary.All)
            if (playerStats != null && playerStats.CanTake(def.id)) pool.Add(def.id);

        _offered.Clear();
        int count = Mathf.Min(cards.Length, pool.Count);
        for (int i = 0; i < count; i++)
        {
            int r = UnityEngine.Random.Range(0, pool.Count);
            _offered.Add(pool[r]);
            pool.RemoveAt(r);
        }

        if (_offered.Count == 0)
        {
            _onChosen?.Invoke();
            return;
        }

        Time.timeScale = 0f;
        panel.SetActive(true);

        for (int i = 0; i < cards.Length; i++)
        {
            if (i >= _offered.Count)
            {
                cards[i].gameObject.SetActive(false);
                continue;
            }

            int index = i;
            var def = TalentLibrary.Get(_offered[i]);
            cards[i].gameObject.SetActive(true);
            cards[i].Bind(def, playerStats.GetStacks(def.id), GetIcon(def.id), () => Choose(index));
        }
    }

    private void Choose(int index)
    {
        if (index < 0 || index >= _offered.Count) return;

        playerStats.AddTalent(_offered[index]);
        panel.SetActive(false);
        Time.timeScale = 1f;

        var cb = _onChosen;
        _onChosen = null;
        cb?.Invoke();
    }

    private Sprite GetIcon(TalentId id)
    {
        if (icons == null) return null;
        foreach (var i in icons) if (i.id == id) return i.sprite;
        return null;
    }

    private void BuildPlaceholderUI()
    {
        var canvas = PlaceholderUI.CreateCanvas("TalentCanvas (заглушка)", transform, 500);
        var root = PlaceholderUI.CreatePanel(canvas.transform, "Panel", new Color(0f, 0f, 0f, 0.8f));
        panel = root.gameObject;

        var title = PlaceholderUI.CreateText(root, "Title", "ВЫБЕРИ ТАЛАНТ", 72f, placeholderFont,
            TextAlignmentOptions.Center, Color.white);
        PlaceholderUI.Stretch(title.rectTransform, new Vector2(0f, 0.82f), new Vector2(1f, 0.96f), 20f);

        var row = new GameObject("Row", typeof(RectTransform), typeof(HorizontalLayoutGroup));
        row.transform.SetParent(root, false);
        PlaceholderUI.Stretch((RectTransform)row.transform, new Vector2(0f, 0.1f), new Vector2(1f, 0.8f), 0f);

        var layout = row.GetComponent<HorizontalLayoutGroup>();
        layout.spacing = 50f;
        layout.childAlignment = TextAnchor.MiddleCenter;
        layout.childControlWidth = false;
        layout.childControlHeight = false;
        layout.childForceExpandWidth = false;
        layout.childForceExpandHeight = false;

        cards = new TalentCardUI[3];
        for (int i = 0; i < cards.Length; i++)
            cards[i] = BuildCard(row.transform, i);
    }

    private TalentCardUI BuildCard(Transform parent, int i)
    {
        var btn = PlaceholderUI.CreateButton(parent, $"Card{i + 1}", "", new Vector2(440f, 600f), placeholderFont);

        var title = PlaceholderUI.CreateText(btn.transform, "Title", "", 46f, placeholderFont,
            TextAlignmentOptions.Center, Color.white);
        PlaceholderUI.Stretch(title.rectTransform, new Vector2(0f, 0.78f), new Vector2(1f, 0.96f), 20f);
        title.enableAutoSizing = true;
        title.fontSizeMin = 24f;
        title.fontSizeMax = 46f;

        var desc = PlaceholderUI.CreateText(btn.transform, "Desc", "", 34f, placeholderFont,
            TextAlignmentOptions.Center, new Color(0.85f, 0.85f, 0.85f));
        PlaceholderUI.Stretch(desc.rectTransform, new Vector2(0f, 0.28f), new Vector2(1f, 0.76f), 24f);
        desc.enableAutoSizing = true;
        desc.fontSizeMin = 20f;
        desc.fontSizeMax = 34f;

        var level = PlaceholderUI.CreateText(btn.transform, "Level", "", 30f, placeholderFont,
            TextAlignmentOptions.Center, new Color(1f, 0.82f, 0.3f));
        PlaceholderUI.Stretch(level.rectTransform, new Vector2(0f, 0.06f), new Vector2(1f, 0.2f), 20f);

        var card = btn.gameObject.AddComponent<TalentCardUI>();
        card.SetReferences(title, desc, level, null, btn);
        return card;
    }
}
