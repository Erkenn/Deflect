using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class RunManager : MonoBehaviour
{
    [Header("—цена")]
    [SerializeField] private string mainMenuSceneName = "MainMenu";

    [Header("Ёкран смерти")]
    [SerializeField] private GameObject gameOverScreen;
    [SerializeField] private float delayBeforeReturn = 1.5f;

    private bool _handlingDeath;

    void OnEnable()
    {
        GameplayEvents.PlayerDied += OnPlayerDied;
        if (YandexSDK.Instance != null) YandexSDK.Instance.GameplayStart();
    }

    void OnDisable()
    {
        GameplayEvents.PlayerDied -= OnPlayerDied;
        if (YandexSDK.Instance != null) YandexSDK.Instance.GameplayStop();
    }

    private void OnPlayerDied()
    {
        if (_handlingDeath) return;
        _handlingDeath = true;
        if (YandexSDK.Instance != null) YandexSDK.Instance.GameplayStop();
        StartCoroutine(ReturnToMenu());
    }

    private IEnumerator ReturnToMenu()
    {
        Time.timeScale = 0f;

        if (gameOverScreen != null)
            gameOverScreen.SetActive(true);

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
