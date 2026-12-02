using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class RunManager : MonoBehaviour
{
    [Header("Сцена")]
    [SerializeField] private string mainMenuSceneName = "MainMenu";

    [Header("Экраны")]
    [SerializeField] private GameObject gameOverScreen;
    [SerializeField] private GameObject victoryScreen;
    [SerializeField] private float delayBeforeReturn = 1.5f;

    private bool _runEnded;

    void OnEnable()
    {
        GameplayEvents.PlayerDied += OnPlayerDied;
        GameplayEvents.RunWon += OnRunWon;
        if (YandexSDK.Instance != null) YandexSDK.Instance.GameplayStart();
    }

    void OnDisable()
    {
        GameplayEvents.PlayerDied -= OnPlayerDied;
        GameplayEvents.RunWon -= OnRunWon;
        if (YandexSDK.Instance != null) YandexSDK.Instance.GameplayStop();
    }

    private void OnPlayerDied() => EndRun(gameOverScreen);
    private void OnRunWon() => EndRun(victoryScreen);

    private void EndRun(GameObject screen)
    {
        if (_runEnded) return;
        _runEnded = true;
        if (YandexSDK.Instance != null) YandexSDK.Instance.GameplayStop();
        StartCoroutine(ReturnToMenu(screen));
    }

    private IEnumerator ReturnToMenu(GameObject screen)
    {
        Time.timeScale = 0f;

        if (screen != null)
            screen.SetActive(true);

        yield return new WaitForSecondsRealtime(delayBeforeReturn);

        if (GameDataManager.Instance != null)
            GameDataManager.Instance.ForceSave();

        bool adClosed = YandexSDK.Instance == null;
        if (!adClosed) YandexSDK.Instance.ShowFullscreenAd(() => adClosed = true);
        while (!adClosed) yield return null;

        Time.timeScale = 1f;
        SceneManager.LoadScene(mainMenuSceneName);
    }
}
