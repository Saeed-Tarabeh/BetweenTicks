using System;
using System.Collections.Generic;
using UnityEngine;

public enum ClockworkPart
{
    Floor, Wall, Bank, Corridor, DoorPocket, ShuttleTrack, Pipe, Rivet, Lamp,
    Shuttle, MovingDoor, Blade, Gear, Exit, Arrival, Takeoff, Dismount, WaitDoor, WaitBlade, Glow, Dust, Pulse
}

// A room owns its cache. Only pixel-changing inputs belong in the key.
internal sealed class ClockworkSprites : IDisposable
{
    private readonly Dictionary<(ClockworkPart, int, Vector2Int), Sprite> cache = new();

    public Sprite Get(ClockworkPart part, int variant, Vector2Int span)
    {
        if (cache.TryGetValue((part, variant, span), out Sprite sprite))
            return sprite;

        int size = part switch
        {
            ClockworkPart.Shuttle or ClockworkPart.MovingDoor or ClockworkPart.Blade or ClockworkPart.Gear => 512,
            ClockworkPart.Exit or ClockworkPart.Arrival or ClockworkPart.Takeoff or ClockworkPart.Dismount
                or ClockworkPart.WaitDoor or ClockworkPart.WaitBlade or ClockworkPart.Glow or ClockworkPart.Dust or ClockworkPart.Pulse => 128,
            _ => 256
        };
        var plate = new Plate(size);
        Rect rect = new Rect(0, 0, size, size);
        if (part == ClockworkPart.Shuttle || part == ClockworkPart.Blade)
        {
            // Reduce the authored hundredths of a unit to an exact integer aspect.
            // Use the largest whole multiple that fits the approved square texture.
            int divisor = span.x;
            for (int b = span.y; b > 0;)
            {
                int remainder = divisor % b;
                divisor = b;
                b = remainder;
            }
            Vector2Int ratio = span / divisor;
            Vector2Int pixels = ratio * (size / Mathf.Max(ratio.x, ratio.y));
            rect.size = pixels;
            plate.DrawBar(part, variant, pixels);
        }
        else
            plate.Draw(part, variant);
        string id = $"Clockwork/{part}/{variant}";
        if (span != default) id += $"/{span.x}x{span.y}";
        Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false)
        {
            name = id, filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp
        };
        texture.SetPixels32(plate.Pixels);
        texture.Apply(false, true);
        sprite = Sprite.Create(texture, rect, Vector2.one * 0.5f,
            256f, 0, SpriteMeshType.FullRect);
        sprite.name = id;
        cache.Add((part, variant, span), sprite);
        return sprite;
    }

    public void Dispose()
    {
        foreach (Sprite sprite in cache.Values)
        {
            UnityEngine.Object.Destroy(sprite.texture);
            UnityEngine.Object.Destroy(sprite);
        }
        cache.Clear();
    }

    // Coordinates use a 256-unit square, with the origin at its lower left.
    private sealed class Plate
    {
        private static readonly Color32 Ink = new(21, 23, 25, 255);
        private static readonly Color32 Steel = new(48, 53, 54, 255);
        private static readonly Color32 Bronze = new(102, 80, 67, 255);
        private static readonly Color32 Rust = new(166, 117, 73, 255);
        private static readonly Color32 Amber = new(232, 184, 109, 255);
        private static readonly Color32 Blue = new(128, 184, 201, 255);
        private static readonly Color32 Ivory = new(230, 223, 202, 255);
        private readonly int size;
        public readonly Color32[] Pixels;

        public Plate(int resolution)
        {
            size = resolution;
            Pixels = new Color32[size * size];
        }

        private float units = 256f;
        private int Edge(float v) => Mathf.Clamp(Mathf.RoundToInt(v * size / units), 0, size);

        private void Box(float x, float y, float w, float h, Color32 color)
        {
            int left = Edge(x), right = Edge(x + w), top = Edge(y + h);
            for (int row = Edge(y); row < top; row++)
                Array.Fill(Pixels, color, row * size + left, right - left);
        }

        private void Oval(float x, float y, float rx, float ry, Color32 color)
        {
            int top = Edge(y + ry);
            for (int row = Edge(y - ry); row < top; row++)
            {
                float t = ((row + 0.5f) * units / size - y) / ry;
                float span = rx * Mathf.Sqrt(Mathf.Max(0, 1 - t * t));
                int left = Edge(x - span);
                Array.Fill(Pixels, color, row * size + left, Edge(x + span) - left);
            }
        }

        private void Bolt(int x, int y, int r)
        {
            Oval(x, y, r, r, Ink);
            Oval(x, y + 1, r * .68f, r * .68f, Bronze);
            Oval(x - r * .18f, y + r * .28f, r * .38f, r * .24f, Rust);
        }

        private void Structure(ClockworkPart part, int v)
        {
            bool vertical = part == ClockworkPart.Wall || part == ClockworkPart.DoorPocket;
            Box(0, 0, 256, 256, Ink);
            Box(3, 12, 250, 220, Steel);
            Box(7, 19, 242, 205, Ink);
            Box(13, 26, 230, 194, Steel);
            int inset = 30 + 5 * v;
            Box(inset, 51, 256 - inset * 2, 135, Ink);
            Box(inset + 5, 55, 246 - inset * 2, 123, Bronze);
            Box(inset + 9, 55, 238 - inset * 2, 118, Steel);
            // Recessed grilles alternate with left and right diagonal braces.
            if (v % 2 == 0)
            {
                for (int y = 68; y < 162; y += 22)
                {
                    Box(58, y, 140, 13, Ink);
                    Box(58, y + 12, 140, 3, Bronze);
                }
            }
            else
            {
                Box(57, 58, 142, 111, Ink);
                for (int x = 58; x < 198; x++)
                {
                    int y = 60 + (v == 1 ? x - 58 : 197 - x) * 61 / 100;
                    Box(x, y, 1, 24, Steel);
                    Box(x, y + 21, 1, 5, Bronze);
                }
                Bolt(128, 114, 16);
            }
            // Stagger oxidation and fastening points inside a continuous load-bearing rim.
            var random = new System.Random(137 + v * 73 + (int)part);
            for (int n = 0; n < 47; n++)
            {
                int x = random.Next(9, 235);
                int y = random.Next(176, 220);
                Box(x, y, random.Next(3, 14), random.Next(2, 8), n % 4 == 0 ? Rust : Bronze);
            }
            foreach (int x in new[] { inset, 256 - inset })
            {
                Bolt(x, 202, 11);
                Bolt(x, 38, 10);
            }
            if (vertical)
            {
                foreach (int x in new[] { 0, 221 })
                {
                    Box(x, 0, 35, 256, Ink);
                    Box(x + 5, 0, 23, 256, Bronze);
                    Box(x + 6, 0, 5, 256, Rust);
                }
                Box(0, 235, 256, 14, Steel);
                if (part == ClockworkPart.DoorPocket)
                    Box(99, 0, 58, 256, Ink);
                return;
            }
            Box(0, 224, 256, 32, Ink);
            Box(1, 233, 254, 20, Bronze);
            Box(0, 247, 256, 9, Rust);
            Box(0, 251, 256, 5, Ivory);
            if (part == ClockworkPart.Bank)
                Box(0, 4, 256, 6, Bronze);
        }

        // Both axes share a ruler. A bar is 100 drawing units thick.
        public void DrawBar(ClockworkPart part, int variant, Vector2Int pixels)
        {
            units = 100f * size / pixels.y;
            int width = Mathf.RoundToInt(100f * pixels.x / pixels.y);
            int centre = width / 2;
            Color32 accent = variant == 1 ? Blue : Amber;
            if (part == ClockworkPart.Blade)
            {
                Box(0, 26, width, 48, Ink);
                Box(0, 33, width, 34, Bronze);
                int teeth = Mathf.RoundToInt(width / 42f);
                for (int x = 0; x < pixels.x; x++)
                {
                    float phase = (x + .5f) * teeth / pixels.x;
                    float rise = 26f * (phase - Mathf.Floor(phase));
                    float step = 100f / pixels.y;
                    Box(x * step, rise, step, 34 - rise, Ivory);
                    Box(x * step, 66, step, 8 + rise, Ivory);
                }
                Box(0, 39, width, 22, Ink);
                Box(6, 45, width - 12, 10, accent);
            }
            else
            {
                Box(0, 0, width, 100, Ink);
                Box(0, 85, width, 15, Ivory);
                Box(0, 4, width, 5, Rust);
                int count = Mathf.Max(1, Mathf.RoundToInt((centre - 48) / 105f));
                float pitch = (centre - 48f) / count;
                for (int i = 0; i < count; i++)
                {
                    for (int side = -1; side <= 1; side += 2)
                    {
                        float x = centre + side * (48f + (i + .5f) * pitch);
                        Box(x - pitch / 2 + 3, 16, pitch - 6, 60, Bronze);
                        Box(x - pitch / 2 + 7, 20, pitch - 14, 52, Steel);
                        Box(x - 26, 28, 52, 34, Ink);
                        Box(x - 22, 39, 44, 12, accent);
                        Bolt(Mathf.RoundToInt(x + side * 36), 45, 8);
                    }
                }
            }

            int y = part == ClockworkPart.Blade ? 50 : 44;
            int radius = part == ClockworkPart.Blade ? 50 : 40;
            Oval(centre, y, radius, radius, Ink);
            Oval(centre, y, radius - 6, radius - 6, Rust);
            Oval(centre, y, radius - 13, radius - 13, Ink);
            Oval(centre, y, 17, 17, accent);
        }

        private void Door(Color32 accent)
        {
            Box(0, 0, 256, 256, Ink);
            Box(10, 4, 236, 248, Bronze);
            Box(25, 10, 206, 236, Steel);
            for (int x = 44; x <= 180; x += 65)
            {
                Box(x, 24, 38, 208, Ink);
                Box(x + 10, 35, 18, 186, accent);
            }
            foreach (int y in new[] { 12, 222 })
            {
                Box(0, y, 256, 22, Ink);
                Box(0, y + 7, 256, 8, Ivory);
            }
        }

        private void Gear()
        {
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float dx = (x + .5f) * 256 / size - 128;
                float dy = (y + .5f) * 256 / size - 128;
                float radius = Mathf.Sqrt(dx * dx + dy * dy);
                float angle = Mathf.Atan2(dy, dx);
                bool tooth = Mathf.Cos(angle * 18) > 0;
                if (radius < 14 || radius > (tooth ? 126 : 111)) continue;
                if (radius > 38 && radius < 87 && Mathf.Cos(angle * 6) < .73f) continue;
                Pixels[y * size + x] = radius > 106 || radius < 24 ? Ink :
                    radius > 98 || radius < 34 ? Bronze : Steel;
            }
            for (int i = 0; i < 12; i++)
            {
                float angle = i * Mathf.PI / 6;
                Bolt(128 + (int)(95 * Mathf.Cos(angle)), 128 + (int)(95 * Mathf.Sin(angle)), 5);
            }
        }

        private void Arch(bool exit)
        {
            for (int i = 0; i < 5; i++)
            {
                int inset = i * 9;
                Color32 color = i switch
                {
                    0 or 4 => Ink,
                    1 => Bronze,
                    2 => exit ? Ivory : Steel,
                    _ => exit ? Amber : Ink
                };
                Oval(128, 164, 126 - inset, 92 - inset, color);
                Box(2 + inset, 0, 252 - 2 * inset, 164, color);
            }
            for (int i = 0; i < 7; i++)
                Box(51 + i * 24, 0, 10, 151, Steel);
            foreach (int x in new[] { 2, 218 })
            {
                Box(x, 0, 36, 31, Bronze);
                Box(x, 23, 36, 5, Rust);
                Box(x, 161, 36, 17, Bronze);
            }
            Box(111, 224, 34, 32, Bronze);
            Bolt(128, 239, 12);
            Box(40, 46, 176, 18, Bronze);
            Oval(128, 153, 45, 33, Bronze);
            Oval(128, 153, 39, 28, Ink);
            for (int i = 0; i < 14; i++)
                Box(exit ? 115 + 2 * i : 133 - 2 * i, 138 + i, 11, 30 - 2 * i, exit ? Amber : Steel);
        }

        public void Draw(ClockworkPart part, int variant)
        {
            Color32 accent = variant == 1 ? Blue : Amber;
            switch (part)
            {
                case ClockworkPart.Floor:
                case ClockworkPart.Wall:
                case ClockworkPart.Bank:
                case ClockworkPart.Corridor:
                case ClockworkPart.DoorPocket:
                    Structure(part, variant);
                    break;
                case ClockworkPart.MovingDoor:
                    Door(accent);
                    break;
                case ClockworkPart.Gear:
                    Gear();
                    break;
                case ClockworkPart.Exit:
                case ClockworkPart.Arrival:
                    Arch(part == ClockworkPart.Exit);
                    break;
                case ClockworkPart.Pipe:
                    Box(36, 0, 184, 256, Ink);
                    Box(52, 0, 132, 256, Steel);
                    Box(60, 0, 34, 256, Bronze);
                    Box(101, 0, 15, 256, Bronze);
                    for (int y = 24; y <= 230; y += 96)
                    {
                        Box(0, y, 256, 17, Ink);
                        Box(0, y + 5, 256, 11, Steel);
                        Box(0, y + 14, 256, 2, Bronze);
                        Box(35, y + 14, 54, 2, Rust);
                    }
                    break;
                case ClockworkPart.Rivet:
                    Bolt(128, 128, 125);
                    break;
                case ClockworkPart.Lamp:
                    Box(28, 0, 200, 248, Ink);
                    Box(45, 18, 166, 191, Bronze);
                    Box(61, 34, 134, 160, Amber);
                    Box(83, 34, 34, 160, Ivory);
                    Box(30, 89, 196, 16, Steel);
                    Box(8, 212, 240, 24, Rust);
                    break;
                case ClockworkPart.Dust:
                    for (int i = 126; i > 0; i -= 3)
                    {
                        Color32 mote = Ivory;
                        mote.a = (byte)(175 * (126 - i) / 126);
                        Oval(128, 128, i, i, mote);
                    }
                    break;
                case ClockworkPart.Pulse:
                    Oval(128, 128, 126, 126, Blue);
                    Oval(128, 128, 121, 121, default);
                    break;
                case ClockworkPart.Glow:
                    for (int i = 128; i > 0; i--)
                    {
                        Color32 light = Amber;
                        light.a = (byte)(96 * (128 - i) * (128 - i) / 16384);
                        Oval(128, 128, i, i, light);
                    }
                    break;
                case ClockworkPart.ShuttleTrack:
                    // Separated single and paired dashes distinguish the two routes.
                    for (int x = 0; x < 256; x += 32)
                    {
                        Box(x, 0, 22, 256, Ink);
                        Box(x + 1, 54, 20, 148, Rust);
                        if (variant == 1)
                            Box(x + 9, 0, 4, 256, Ink);
                    }
                    break;
                case ClockworkPart.Takeoff:
                case ClockworkPart.Dismount:
                    if (variant == 1)
                    {
                        Box(0, 0, 256, 256, Ink);
                        Box(18, 14, 220, 228, part == ClockworkPart.Takeoff ? Amber : Rust);
                        Box(18, part == ClockworkPart.Takeoff ? 162 : 14, 220, 80, Ivory);
                        break;
                    }
                    // Short route ticks avoid suggesting another solid platform.
                    Box(0, 0, 10, 256, Amber);
                    Box(246, 0, 10, 256, Amber);
                    for (int x = 19; x < 238; x += 24)
                        Box(x, 80, 13, 96, part == ClockworkPart.Takeoff ? Amber : Rust);
                    Box(112, 0, 32, 256, Ink);
                    Box(118, 0, 20, 256, Ivory);
                    break;
                case ClockworkPart.WaitDoor:
                case ClockworkPart.WaitBlade:
                    int bars = part == ClockworkPart.WaitDoor ? 2 : 3;
                    for (int i = 0; i < bars; i++)
                        Box(i * 256 / bars, 0, 173 / bars, 256, Ivory);
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(part));
            }
        }
    }
}
