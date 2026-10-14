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
    }

    void OnDisable()
    {
        GameplayEvents.PlayerDied -= OnPlayerDied;
    }

    private void OnPlayerDied()
    {
        if (_handlingDeath) return;
        _handlingDeath = true;
        StartCoroutine(ReturnToMenu());
    }

    private IEnumerator ReturnToMenu()
    {
        Time.timeScale = 0f;

        if (gameOverScreen != null)
            gameOverScreen.SetActive(true);

        yield return new WaitForSecondsRealtime(delayBeforeReturn);

        Time.timeScale = 1f;
        if (GameDataManager.Instance != null)
            GameDataManager.Instance.ForceSave();

        SceneManager.LoadScene(mainMenuSceneName);
    }
}
