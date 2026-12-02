using UnityEngine;
using UnityEngine.UI;
using TMPro;

public static class PlaceholderUI
{
    public static Canvas CreateCanvas(string name, Transform parent, int sortingOrder)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);

        var canvas = go.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = sortingOrder;

        var scaler = go.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;

        go.AddComponent<GraphicRaycaster>();
        return canvas;
    }

    public static RectTransform CreatePanel(Transform parent, string name, Color color)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);
        go.GetComponent<Image>().color = color;

        var rt = (RectTransform)go.transform;
        Stretch(rt, Vector2.zero, Vector2.one, 0f);
        return rt;
    }

    public static void Stretch(RectTransform rt, Vector2 anchorMin, Vector2 anchorMax, float pad)
    {
        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        rt.offsetMin = new Vector2(pad, pad);
        rt.offsetMax = new Vector2(-pad, -pad);
    }

    public static TextMeshProUGUI CreateText(Transform parent, string name, string text, float size,
        TMP_FontAsset font, TextAlignmentOptions align, Color color)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);

        var t = go.AddComponent<TextMeshProUGUI>();
        if (font != null) t.font = font;
        t.text = text;
        t.fontSize = size;
        t.alignment = align;
        t.color = color;
        t.raycastTarget = false;
#pragma warning disable 618
        t.enableWordWrapping = true;
#pragma warning restore 618
        return t;
    }

    public static Button CreateButton(Transform parent, string name, string label, Vector2 size, TMP_FontAsset font)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
        go.transform.SetParent(parent, false);

        var img = go.GetComponent<Image>();
        img.color = new Color(0.2f, 0.22f, 0.32f, 1f);
        ((RectTransform)go.transform).sizeDelta = size;

        var btn = go.GetComponent<Button>();
        btn.targetGraphic = img;

        if (!string.IsNullOrEmpty(label))
        {
            var txt = CreateText(go.transform, "Label", label, 44f, font, TextAlignmentOptions.Center, Color.white);
            Stretch(txt.rectTransform, Vector2.zero, Vector2.one, 10f);
        }
        return btn;
    }
}
