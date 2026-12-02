using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class BackgroundFitter : MonoBehaviour
{
    [SerializeField] private Camera cam;

    private int _lastW, _lastH;

    void Start() => Fit();

    void LateUpdate()
    {
        if (Screen.width != _lastW || Screen.height != _lastH) Fit();
    }

    private void Fit()
    {
        if (cam == null) cam = Camera.main;
        var sr = GetComponent<SpriteRenderer>();
        if (cam == null || sr.sprite == null) return;

        _lastW = Screen.width;
        _lastH = Screen.height;

        float viewH = cam.orthographicSize * 2f;
        float viewW = viewH * cam.aspect;
        Vector2 size = sr.sprite.bounds.size;

        float scale = Mathf.Max(viewW / size.x, viewH / size.y);
        transform.localScale = new Vector3(scale, scale, 1f);
        transform.position = new Vector3(cam.transform.position.x, cam.transform.position.y, 0f);
    }
}
