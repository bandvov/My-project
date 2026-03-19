#if UNITY_EDITOR
using UnityEngine;
using UnityEngine.UI;
using UnityEditor;

public static class CompassHUDSetup
{
    [MenuItem("GameObject/UI/Compass HUD Overlay", false, 10)]
    static void CreateCompassHUD(MenuCommand menuCommand)
    {
        // Find or create Canvas
        Canvas canvas = Object.FindFirstObjectByType<Canvas>();
        if (canvas == null)
        {
            var go = new GameObject("Canvas");
            canvas = go.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            go.AddComponent<CanvasScaler>();
            go.AddComponent<GraphicRaycaster>();
        }

        // Create Compass HUD container
        var container = new GameObject("CompassHUD");
        var rect = container.AddComponent<RectTransform>();
        rect.SetParent(canvas.transform, false);
        rect.anchorMin = new Vector2(0.5f, 1f);
        rect.anchorMax = new Vector2(0.5f, 1f);
        rect.pivot = new Vector2(0.5f, 1f);
        rect.anchoredPosition = new Vector2(0, -20);
        rect.sizeDelta = new Vector2(120, 120);

        // Compass Image (rotates with heading)
        var imageObj = new GameObject("CompassRose");
        var imageRect = imageObj.AddComponent<RectTransform>();
        imageRect.SetParent(rect, false);
        imageRect.anchorMin = Vector2.zero;
        imageRect.anchorMax = Vector2.one;
        imageRect.offsetMin = Vector2.zero;
        imageRect.offsetMax = Vector2.zero;

        var image = imageObj.AddComponent<Image>();
        image.color = new Color(1, 1, 1, 0.9f);
        image.sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Knob.psd");
        if (image.sprite == null)
            image.sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");

        var mat = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/CompassHUDOverlay.mat");
        if (mat != null)
            image.material = mat;

        // Add CompassHUD component
        var compassHUD = container.AddComponent<CompassHUD>();
        compassHUD.compassImage = image;
        compassHUD.smoothFactor = 8f;

        Undo.RegisterCreatedObjectUndo(container, "Create Compass HUD");
        Selection.activeGameObject = container;
    }
}
#endif
