using System;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.Scripting;

public class YandexSDK : MonoBehaviour
{
    public static YandexSDK Instance { get; private set; }

    public bool IsAvailable { get; private set; }
    public bool IsCloudResolved { get; private set; }
    public bool HasCloud { get; private set; }
    public bool IsAuthorized { get; private set; }
    public string PlayerId { get; private set; } = "";
    public string CloudSave { get; private set; } = "";

    public event Action CloudStateChanged;

    private Action _onFullscreenClosed;
    private Action _onRewarded;
    private Action _onRewardedClosed;
    private bool _adInProgress;
    private bool _pausedForAd;
    private float _timeScaleBeforeAd;
    private bool _tabHidden;
    private bool _gameReadySent;

#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal")] private static extern void YaInit();
    [DllImport("__Internal")] private static extern void YaSaveCloud(string json, int flush);
    [DllImport("__Internal")] private static extern void YaOpenAuthDialog();
    [DllImport("__Internal")] private static extern void YaGameReady();
    [DllImport("__Internal")] private static extern void YaGameplayStart();
    [DllImport("__Internal")] private static extern void YaGameplayStop();
    [DllImport("__Internal")] private static extern void YaShowFullscreenAd();
    [DllImport("__Internal")] private static extern void YaShowRewardedAd();
#endif

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Bootstrap()
    {
        if (Instance != null) return;
        var go = new GameObject("YandexSDK");
        DontDestroyOnLoad(go);
        Instance = go.AddComponent<YandexSDK>();

#if UNITY_WEBGL && !UNITY_EDITOR
        YaInit();
#else
        Instance.IsCloudResolved = true;
#endif
    }

    public void SaveToCloud(string json, bool flush)
    {
        if (!HasCloud) return;
#if UNITY_WEBGL && !UNITY_EDITOR
        YaSaveCloud(json, flush ? 1 : 0);
#endif
    }

    public void OpenAuthDialog()
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        YaOpenAuthDialog();
#else
        Debug.Log("[YandexSDK] OpenAuthDialog: доступно только в WebGL-сборке на Яндекс Играх");
#endif
    }

    public void GameReady()
    {
        if (_gameReadySent) return;
        _gameReadySent = true;
#if UNITY_WEBGL && !UNITY_EDITOR
        YaGameReady();
#endif
    }

    public void GameplayStart()
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        YaGameplayStart();
#endif
    }

    public void GameplayStop()
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        YaGameplayStop();
#endif
    }

    public void ShowFullscreenAd(Action onClosed)
    {
        if (!IsAvailable || _adInProgress) { onClosed?.Invoke(); return; }
        _adInProgress = true;
        _onFullscreenClosed = onClosed;
#if UNITY_WEBGL && !UNITY_EDITOR
        YaShowFullscreenAd();
#endif
    }

    public void ShowRewardedAd(Action onRewarded, Action onClosed = null)
    {
        if (!IsAvailable || _adInProgress)
        {
            if (Application.isEditor) onRewarded?.Invoke();
            onClosed?.Invoke();
            return;
        }
        _adInProgress = true;
        _onRewarded = onRewarded;
        _onRewardedClosed = onClosed;
#if UNITY_WEBGL && !UNITY_EDITOR
        YaShowRewardedAd();
#endif
    }

    private void PauseForAd()
    {
        if (_pausedForAd) return;
        _pausedForAd = true;
        _timeScaleBeforeAd = Time.timeScale;
        Time.timeScale = 0f;
        AudioListener.pause = true;
    }

    private void ResumeAfterAd()
    {
        _adInProgress = false;
        if (!_pausedForAd) return;
        _pausedForAd = false;
        Time.timeScale = _timeScaleBeforeAd;
        AudioListener.pause = _tabHidden;
    }

    [Serializable]
    private class CloudPayload
    {
        public string playerId;
        public bool authorized;
        public string save;
    }

    [Preserve]
    private void JsOnSdkReady(string _)
    {
        IsAvailable = true;
    }

    [Preserve]
    private void JsOnSdkUnavailable(string error)
    {
        Debug.LogWarning($"[YandexSDK] SDK недоступен, работаем на локальных сохранениях: {error}");
        IsAvailable = false;
        HasCloud = false;
        IsCloudResolved = true;
        CloudStateChanged?.Invoke();
    }

    [Preserve]
    private void JsOnCloudData(string json)
    {
        CloudPayload payload = null;
        try { payload = JsonUtility.FromJson<CloudPayload>(json); }
        catch (Exception e) { Debug.LogWarning($"[YandexSDK] Не удалось разобрать облачные данные: {e.Message}"); }

        if (payload == null)
        {
            JsOnCloudFailed("bad payload");
            return;
        }

        PlayerId = payload.playerId ?? "";
        IsAuthorized = payload.authorized;
        CloudSave = payload.save ?? "";
        HasCloud = true;
        IsCloudResolved = true;
        CloudStateChanged?.Invoke();
    }

    [Preserve]
    private void JsOnCloudFailed(string error)
    {
        Debug.LogWarning($"[YandexSDK] Облачные сохранения недоступны: {error}");
        HasCloud = false;
        IsCloudResolved = true;
        CloudStateChanged?.Invoke();
    }

    [Preserve]
    private void JsOnAuthFailed(string error)
    {
        Debug.Log($"[YandexSDK] Авторизация не выполнена: {error}");
    }

    [Preserve]
    private void JsOnVisibility(string visible)
    {
        _tabHidden = visible != "1";
        AudioListener.pause = _tabHidden || _pausedForAd;
    }

    [Preserve]
    private void JsOnAdOpen(string _)
    {
        PauseForAd();
    }

    [Preserve]
    private void JsOnFullscreenAdClosed(string wasShown)
    {
        ResumeAfterAd();
        var callback = _onFullscreenClosed;
        _onFullscreenClosed = null;
        callback?.Invoke();
    }

    [Preserve]
    private void JsOnRewarded(string _)
    {
        var callback = _onRewarded;
        _onRewarded = null;
        callback?.Invoke();
    }

    [Preserve]
    private void JsOnRewardedAdClosed(string _)
    {
        ResumeAfterAd();
        _onRewarded = null;
        var callback = _onRewardedClosed;
        _onRewardedClosed = null;
        callback?.Invoke();
    }
}
