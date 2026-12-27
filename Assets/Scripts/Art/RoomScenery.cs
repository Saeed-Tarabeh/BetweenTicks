using System;
using System.Collections.Generic;
using UnityEngine;

public sealed class RoomScenery : MonoBehaviour
{
    [Serializable]
    private struct Binding
    {
        public SpriteRenderer surface;
        public ClockworkPart part;
    }

    [SerializeField] private int roomSeed = 1;
    [SerializeField] private Binding[] bindings;

    private readonly ClockworkSprites sprites = new();
    private readonly List<SpriteRenderer> coldLayers = new();
    private readonly List<GameObject> visuals = new();

    private bool dressed;
    private int trackCount;

    private void Awake()
    {
        if (bindings == null || bindings.Length == 0 || Array.Exists(bindings, b => !b.surface))
        {
            Debug.LogError("Room scenery requires local surface references.", this);
            return;
        }

        for (int slot = 0; slot < bindings.Length; slot++)
            Dress(bindings[slot], slot);

        foreach (Binding binding in bindings)
            binding.surface.enabled = false;
        dressed = true;
    }

    private void Dress(Binding binding, int slot)
    {
        var surface = binding.surface;
        var part = binding.part;
        switch (part)
        {
            case ClockworkPart.Bank:
            case ClockworkPart.Floor:
            case ClockworkPart.Corridor:
            case ClockworkPart.Wall:
            case ClockworkPart.DoorPocket:
                Tile(surface, part, slot);
                break;
            case ClockworkPart.Shuttle:
            case ClockworkPart.MovingDoor:
            case ClockworkPart.Blade:
                Place(surface, part, 10);
                coldLayers.Add(Place(surface, part, 11, variant: 1));
                break;
            case ClockworkPart.Takeoff:
            case ClockworkPart.Dismount:
                // Narrow endpoint posts and toe marks need solid caps at 720p.
                Place(surface, part, 5, variant: surface.transform.lossyScale.x < .5f ? 1 : 0);
                break;
            case ClockworkPart.ShuttleTrack:
                Place(surface, part, -10, variant: trackCount++ % 2);
                break;
            case ClockworkPart.Arrival:
                Place(surface, part, -10);
                break;
            default:
                Place(surface, part, 5);
                break;
        }
    }

    // Opaque warm base underneath the matching cold sprite keeps the ivory details solid.
    internal void SetColdWeight(float weight)
    {
        foreach (var layer in coldLayers)
        {
            layer.enabled = weight > 0f;
            layer.color = new Color(1f, 1f, 1f, weight);
        }
    }

    internal SpriteRenderer Effect(ClockworkPart part, int order)
    {
        var effect = Place(bindings[0].surface, part, order);
        effect.transform.SetParent(transform, false);
        return effect;
    }

    internal int Seed => roomSeed;
    internal bool Ready => dressed;
    private void Tile(SpriteRenderer surface, ClockworkPart part, int slot)
    {
        bool vertical = part == ClockworkPart.Wall || part == ClockworkPart.DoorPocket;
        Vector3 scale = surface.transform.lossyScale;
        int count = Mathf.Max(1, Mathf.RoundToInt(vertical ? scale.y : scale.x));
        int offset = (roomSeed * 31 + slot * 17) & 3;
        for (int i = 0; i < count; i++)
        {
            float centre = (i + .5f) / count - .5f;
            int variant = (offset + i * 3 + i / 4) & 3;
            if (vertical)
                Place(surface, part, part == ClockworkPart.DoorPocket ? -10 : 0, 0, centre, 1, 1f / count, variant);
            else
            {
                bool end = i == 0 || i == count - 1;
                var tile = part == ClockworkPart.Corridor && end ? ClockworkPart.Floor : part;
                Place(surface, tile, 0, centre, 0, 1f / count, 1, variant);
            }
        }

        if (part == ClockworkPart.Wall)
        {
            Place(surface, ClockworkPart.Gear, -20, 0, .23f, 2.65f / scale.x, 2.65f / scale.y);
            Place(surface, ClockworkPart.Lamp, 2, 0, .25f, .54f / scale.x, .75f / scale.y);
            Place(surface, ClockworkPart.Glow, 3, 0, .25f, 2.6f / scale.x, 2.6f / scale.y);
        }

        if (part != ClockworkPart.Bank) return;
        // Recessed supports under each bank. Nothing extends into the playable gap.
        for (int i = 1; i < count; i += 3)
        {
            float x = (float)i / count - .5f;
            float diameter = i % 2 == 0 ? 1.25f : 1.78f;
            Place(surface, ClockworkPart.Gear, -20, x, -.68f, diameter / count, diameter);
            Place(surface, ClockworkPart.Pipe, -20, x + .31f / count, -3.5f, .18f / count, 6f);
            Place(surface, ClockworkPart.Pipe, -19, x, -3.5f, .52f / count, 6f);
            Place(surface, ClockworkPart.Rivet, 1, x, .03f, .16f / count, .16f);
        }
    }

    // All offsets and sizes are fractions of the original unit-square renderer.
    private SpriteRenderer Place(SpriteRenderer surface, ClockworkPart part, int order,
        float x = 0, float y = 0, float width = 1, float height = 1, int variant = 0)
    {
        // Use the authored span before rotation, never the rotating world AABB.
        Vector2Int span = default;
        if (part == ClockworkPart.Shuttle || part == ClockworkPart.Blade)
            span = Vector2Int.RoundToInt((Vector2)surface.transform.lossyScale * 100f);
        Sprite sprite = sprites.Get(part, variant, span);
        var child = new GameObject(sprite.name);
        visuals.Add(child);
        child.transform.SetParent(surface.transform, false);
        child.transform.localPosition = new Vector3(x, y, 0);
        child.transform.localScale = new Vector3(width / sprite.bounds.size.x, height / sprite.bounds.size.y, 1);
        var renderer = child.AddComponent<SpriteRenderer>();
        renderer.sharedMaterial = surface.sharedMaterial;
        renderer.sortingOrder = order;
        renderer.sprite = sprite;
        return renderer;
    }

    private void OnDestroy()
    {
        foreach (GameObject visual in visuals)
            if (visual) Destroy(visual);
        if (dressed)
            foreach (Binding binding in bindings)
                if (binding.surface) binding.surface.enabled = true;
        sprites.Dispose();
    }
}
