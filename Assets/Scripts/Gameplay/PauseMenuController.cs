using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class PauseMenuController : MonoBehaviour
{
    [Header("Свой интерфейс (необязательно)")]
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private Button pauseButton;
    [SerializeField] private Button resumeButton;
    [SerializeField] private Button menuButton;

    [Header("Прочее")]
    [SerializeField] private string mainMenuSceneName = "MainMenu";
    [SerializeField] private TMP_FontAsset placeholderFont;

    private bool _paused;
    private float _prevTimeScale = 1f;

    void Awake()
    {
        if (pausePanel == null) BuildPlaceholderUI();
        pausePanel.SetActive(false);

        if (pauseButton != null) pauseButton.onClick.AddListener(Pause);
        if (resumeButton != null) resumeButton.onClick.AddListener(Resume);
        if (menuButton != null) menuButton.onClick.AddListener(ExitToMenu);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (_paused) Resume();
            else Pause();
        }
    }

    void OnDestroy()
    {
        if (_paused)
        {
            Time.timeScale = 1f;
            AudioListener.pause = false;
        }
    }

    public void Pause()
    {
        if (_paused || Time.timeScale <= 0f) return;

        _paused = true;
        _prevTimeScale = Time.timeScale;
        Time.timeScale = 0f;
        AudioListener.pause = true;
        pausePanel.SetActive(true);

        if (YandexSDK.Instance != null) YandexSDK.Instance.GameplayStop();
    }

    public void Resume()
    {
        if (!_paused) return;

        _paused = false;
        Time.timeScale = _prevTimeScale;
        AudioListener.pause = false;
        pausePanel.SetActive(false);

        if (YandexSDK.Instance != null) YandexSDK.Instance.GameplayStart();
    }

    public void ExitToMenu()
    {
        _paused = false;
        Time.timeScale = 1f;
        AudioListener.pause = false;

        if (GameDataManager.Instance != null) GameDataManager.Instance.ForceSave();
        if (YandexSDK.Instance != null) YandexSDK.Instance.GameplayStop();

        SceneManager.LoadScene(mainMenuSceneName);
    }

    private void BuildPlaceholderUI()
    {
        var canvas = PlaceholderUI.CreateCanvas("PauseCanvas (заглушка)", transform, 400);

        pauseButton = PlaceholderUI.CreateButton(canvas.transform, "PauseButton", "II", new Vector2(110f, 110f), placeholderFont);
        var prt = (RectTransform)pauseButton.transform;
        prt.anchorMin = prt.anchorMax = prt.pivot = new Vector2(1f, 1f);
        prt.anchoredPosition = new Vector2(-30f, -30f);

        var root = PlaceholderUI.CreatePanel(canvas.transform, "PausePanel", new Color(0f, 0f, 0f, 0.8f));
        pausePanel = root.gameObject;

        var title = PlaceholderUI.CreateText(root, "Title", "ПАУЗА", 90f, placeholderFont,
            TextAlignmentOptions.Center, Color.white);
        PlaceholderUI.Stretch(title.rectTransform, new Vector2(0f, 0.68f), new Vector2(1f, 0.88f), 20f);

        resumeButton = PlaceholderUI.CreateButton(root, "ResumeButton", "ПРОДОЛЖИТЬ", new Vector2(640f, 120f), placeholderFont);
        ((RectTransform)resumeButton.transform).anchoredPosition = new Vector2(0f, 30f);

        menuButton = PlaceholderUI.CreateButton(root, "MenuButton", "В МЕНЮ", new Vector2(640f, 120f), placeholderFont);
        ((RectTransform)menuButton.transform).anchoredPosition = new Vector2(0f, -130f);
    }
}
