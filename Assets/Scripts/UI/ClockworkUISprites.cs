using System;
using System.Collections.Generic;
using UnityEngine;

public enum ClockworkGraphic
{
    MenuPanel = 28, PausePanel, EndingPanel, CreditsPanel, Button, Selection,
    ClockFace, ClockHand, FlowIcon, FreezeIcon
}

// One cache per UI root. Only runtime-created sprites and textures enter this cache.
public sealed class ClockworkUISprites : IDisposable
{
    public static readonly Color32 Ivory = new(230, 223, 202, 255);
    public static readonly Color32 Amber = new(232, 184, 109, 255);
    public static readonly Color32 Frozen = new(128, 184, 201, 255);
    private static readonly Color32 Ink = new(21, 23, 25, 255);
    private static readonly Color32 Steel = new(48, 53, 54, 255);
    private static readonly Color32 Rust = new(166, 117, 73, 255);

    private readonly Dictionary<ClockworkGraphic, Sprite> sprites = new();

    public Sprite Get(ClockworkGraphic graphic)
    {
        if (sprites.TryGetValue(graphic, out Sprite sprite))
            return sprite;
        if (graphic < ClockworkGraphic.MenuPanel || graphic > ClockworkGraphic.FreezeIcon)
            throw new ArgumentOutOfRangeException(nameof(graphic));

        bool sliced = graphic <= ClockworkGraphic.Selection;
        int size = sliced ? 256 : 128;
        var pixels = new Color32[size * size];
        for (int y = 0; y < size; y++)
        for (int x = 0; x < size; x++)
            pixels[y * size + x] = sliced ? Panel(graphic, x, y) : Icon(graphic, x - 63.5f, y - 63.5f);

        // The hand carries only coverage so uGUI can interpolate both palette endpoints.
        bool mask = graphic == ClockworkGraphic.ClockHand;
        var texture = new Texture2D(size, size, mask ? TextureFormat.Alpha8 : TextureFormat.RGBA32, false)
        {
            name = "ClockworkUI/" + graphic,
            filterMode = FilterMode.Bilinear,
            wrapMode = TextureWrapMode.Clamp
        };
        if (mask)
            texture.SetPixelData(Array.ConvertAll(pixels, pixel => pixel.a), 0);
        else
            texture.SetPixels32(pixels);
        texture.Apply(false, true);
        var border = sliced ? Vector4.one * 16 : Vector4.zero;
        sprite = Sprite.Create(texture, new Rect(0, 0, size, size), Vector2.one * 0.5f,
            100, 0, SpriteMeshType.FullRect, border);
        sprite.name = texture.name;
        sprites.Add(graphic, sprite);
        return sprite;
    }

    private static Color32 Panel(ClockworkGraphic graphic, int x, int y)
    {
        int u = Mathf.Min(x, 255 - x);
        int v = Mathf.Min(y, 255 - y);
        int edge = Mathf.Min(u, v);
        if (graphic == ClockworkGraphic.MenuPanel)
            return Alpha(Ink, 235 * (1 - Mathf.SmoothStep(0, 1, x / 255f)));

        // A small brass spindle on the left rail. The middle stretches with the control.
        if (graphic == ClockworkGraphic.Selection)
        {
            if (Mathf.Abs(x - 8) + Mathf.Abs(v - 9) <= 5 || (x >= 8 && x <= 9 && v >= 9))
                return Amber;
            return Alpha(Amber, 0);
        }

        if (u + v < 9 || edge < 1)
            return Alpha(Ink, 0);
        bool button = graphic == ClockworkGraphic.Button;
        bool ending = graphic == ClockworkGraphic.EndingPanel;
        if (edge == 1 || u + v == 9)
            return Alpha(ending ? Amber : Ivory, button ? 75 : 140);
        if (!button && u < 16 && v < 16 && (u == 6 || v == 6) && u + v >= 12)
            return ending ? Amber : Rust;
        if (graphic == ClockworkGraphic.CreditsPanel && v == 6 && u >= 16)
            return Alpha(Rust, 155);
        if (button)
            return Alpha(Steel, 198);
        return Alpha(Ink, ending ? 206 : graphic == ClockworkGraphic.PausePanel ? 218 : 239);
    }

    private static Color32 Icon(ClockworkGraphic graphic, float x, float y)
    {
        float radius = Mathf.Sqrt(x * x + y * y);
        float a = Mathf.Abs(x);
        float b = Mathf.Abs(y);
        switch (graphic)
        {
            case ClockworkGraphic.ClockFace:
                if (Mathf.Min(a, b) < 2 && Mathf.Max(a, b) >= 44 && radius <= 57)
                    return Ivory;
                // Keep the ink backing inside the ivory rim, with transparent outer corners.
                if (radius < 56f)
                    return Color32.Lerp(Alpha(Ink, 175), Ivory, radius - 55f);
                return Alpha(Ivory, 255 * (2 - Mathf.Abs(radius - 57)));
            case ClockworkGraphic.ClockHand:
                return Alpha(Amber, 255 * Mathf.Max(7 - radius, Mathf.Min(2.5f - a, 29 - Mathf.Abs(y - 21))));
            case ClockworkGraphic.FlowIcon:
                // Forward chevron inside a broken ring.
                if (x < 22 && Mathf.Abs(radius - 48) < 4)
                    return Amber;
                return Alpha(Amber, b <= 29 && Mathf.Abs(x + b - 20) < 7 ? 255 : 0);
            default:
                return Alpha(Frozen, Mathf.Abs(radius - 48) < 4 || (a >= 9 && a <= 19 && b < 24) ? 255 : 0);
        }
    }

    private static Color32 Alpha(Color32 color, float opacity)
    {
        color.a = (byte)Mathf.Clamp(opacity, 0, 255);
        return color;
    }

    public void Dispose()
    {
        foreach (Sprite sprite in sprites.Values)
        {
            Texture2D texture = sprite.texture;
            Release(sprite);
            Release(texture);
        }
        sprites.Clear();
    }

    private static void Release(UnityEngine.Object resource)
    {
        if (Application.isPlaying)
            UnityEngine.Object.Destroy(resource);
        else
            UnityEngine.Object.DestroyImmediate(resource);
    }
}
