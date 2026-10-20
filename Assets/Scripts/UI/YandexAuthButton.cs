using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class YandexAuthButton : MonoBehaviour
{
    private Button _button;

    void Awake()
    {
        _button = GetComponent<Button>();
        _button.onClick.AddListener(OnClick);
        if (YandexSDK.Instance != null) YandexSDK.Instance.CloudStateChanged += Refresh;
        Refresh();
    }

    void OnDestroy()
    {
        if (YandexSDK.Instance != null) YandexSDK.Instance.CloudStateChanged -= Refresh;
    }

    private void Refresh()
    {
        var sdk = YandexSDK.Instance;
        bool canLogin = sdk != null && sdk.IsAvailable && !sdk.IsAuthorized;
        gameObject.SetActive(canLogin);
    }

    private void OnClick()
    {
        if (YandexSDK.Instance != null) YandexSDK.Instance.OpenAuthDialog();
    }
}
