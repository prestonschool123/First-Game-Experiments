
using UnityEngine;

public class CrosshairUI : MonoBehaviour
{
    public float lineLength = 8f;
    public float gap = 4f;
    public float thickness = 2f;

    [Header("Adaptive Color")]
    public Camera targetCamera;
    public float maxDistance = 100f;
    public LayerMask sampleLayers = ~0;
    public Color fallbackColor = Color.cyan;

    [Header("Gradient")]
    [Range(4, 32)]
    public int gradientSegments = 16;

    [Range(0f, 1f)]
    public float gradientSmoothness = 0.5f;

    private Texture2D whiteTexture;

    private bool isVisible = true;

    public void HideCrosshair()
    {
        isVisible = false;
    }

    private void Awake()
    {
        whiteTexture = new Texture2D(1, 1);
        whiteTexture.SetPixel(0, 0, Color.white);
        whiteTexture.Apply();

        if (targetCamera == null)
            targetCamera = Camera.main;
    }

    private Color GetCrosshairColor(float x, float y)
    {
        if (targetCamera == null)
            return fallbackColor;

        // Convert GUI coordinates (top-left origin)
        // to screen coordinates (bottom-left origin).
        float screenY = Screen.height - y;

        Ray ray = targetCamera.ScreenPointToRay(
            new Vector3(x, screenY, 0f));

        if (Physics.Raycast(ray, out RaycastHit hit,
            maxDistance, sampleLayers))
        {
            Renderer rend = hit.collider.GetComponent<Renderer>();

            if (rend == null)
                rend = hit.collider.GetComponentInParent<Renderer>();

            if (rend != null && rend.sharedMaterial != null &&
                rend.sharedMaterial.HasProperty("_Color"))
            {
                Color surface = rend.sharedMaterial.color;

                float brightness =
                    surface.r * 0.299f +
                    surface.g * 0.587f +
                    surface.b * 0.114f;

                return brightness > 0.5f
                    ? Color.black
                    : Color.white;
            }
        }

        return fallbackColor;
    }

    private Color BlendColors(Color a, Color b, float t)
    {
        return Color.Lerp(a, b, Mathf.Clamp01(t));
    }

    private void DrawHorizontalArm(
        float startX, float centerY, float length,
        bool pointsRight)
    {
        int segments = Mathf.Max(4, gradientSegments);
        float segmentLength = length / segments;

        Color previous = GetCrosshairColor(
            startX + (pointsRight ? 0f : -segmentLength),
            centerY);

        for (int i = 0; i < segments; i++)
        {
            float x = pointsRight
                ? startX + (i + 0.5f) * segmentLength
                : startX - (i + 0.5f) * segmentLength;

            Color current = GetCrosshairColor(x, centerY);

            float nextX = pointsRight
                ? startX + (i + 1.5f) * segmentLength
                : startX - (i + 1.5f) * segmentLength;

            Color next = GetCrosshairColor(nextX, centerY);

            Color blended = BlendColors(
                current,
                Color.Lerp(previous, next, 0.5f),
                gradientSmoothness);

            GUI.color = blended;

            float rectX = pointsRight
                ? startX + i * segmentLength
                : startX - (i + 1) * segmentLength;

            GUI.DrawTexture(new Rect(
                rectX,
                centerY - thickness / 2f,
                segmentLength + 0.5f,
                thickness),
                whiteTexture);

            previous = current;
        }
    }

    private void DrawVerticalArm(
        float centerX, float startY, float length,
        bool pointsDown)
    {
        int segments = Mathf.Max(4, gradientSegments);
        float segmentLength = length / segments;

        Color previous = GetCrosshairColor(
            centerX,
            startY + (pointsDown ? 0f : -segmentLength));

        for (int i = 0; i < segments; i++)
        {
            float y = pointsDown
                ? startY + (i + 0.5f) * segmentLength
                : startY - (i + 0.5f) * segmentLength;

            // GetCrosshairColor handles the GUI-to-screen
            // Y-coordinate conversion internally.
            Color current = GetCrosshairColor(centerX, y);

            float nextY = pointsDown
                ? startY + (i + 1.5f) * segmentLength
                : startY - (i + 1.5f) * segmentLength;

            Color next = GetCrosshairColor(centerX, nextY);

            Color blended = BlendColors(
                current,
                Color.Lerp(previous, next, 0.5f),
                gradientSmoothness);

            GUI.color = blended;

            float rectY = pointsDown
                ? startY + i * segmentLength
                : startY - (i + 1) * segmentLength;

            GUI.DrawTexture(new Rect(
                centerX - thickness / 2f,
                rectY,
                thickness,
                segmentLength + 0.5f),
                whiteTexture);

            previous = current;
        }
    }

    private void OnGUI()
    {
        if (!isVisible)
            return;

        if (whiteTexture == null)
            return;

        float cx = Screen.width / 2f;
        float cy = Screen.height / 2f;

        // Horizontal arms
        DrawHorizontalArm(cx - gap, cy, lineLength, false);
        DrawHorizontalArm(cx + gap, cy, lineLength, true);

        // Vertical arms
        DrawVerticalArm(cx, cy - gap, lineLength, false);
        DrawVerticalArm(cx, cy + gap, lineLength, true);

        // Center dot
        GUI.color = GetCrosshairColor(cx, cy);

        GUI.DrawTexture(new Rect(
            cx - 1f,
            cy - 1f,
            2f,
            2f),
            whiteTexture);

        GUI.color = Color.white;
    }

    private void OnDestroy()
    {
        if (whiteTexture != null)
            Destroy(whiteTexture);
    }
}
