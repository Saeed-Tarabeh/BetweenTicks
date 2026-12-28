using System;
using UnityEngine;
using UnityEngine.UI;

// Construct once from the owning root's imported Font references. Dispose on root teardown.
public sealed class ClockworkUIStyle : IDisposable
{
    public enum TextRole { Title, Body, Button, CompletionHeading }

    private readonly Font title;
    private readonly Font regular;
    private readonly Font semibold;
    private readonly ClockworkUISprites sprites = new();

    public ClockworkUIStyle(Font cinzelRegular, Font sourceRegular, Font sourceSemibold)
    {
        if (!cinzelRegular || !sourceRegular || !sourceSemibold)
            throw new ArgumentException("Clockwork UI needs all three imported font faces.");
        title = cinzelRegular;
        regular = sourceRegular;
        semibold = sourceSemibold;
    }

    public void Apply(Text label, TextRole role, int size)
    {
        label.font = role switch
        {
            TextRole.Title => title,
            TextRole.Body => regular,
            TextRole.Button or TextRole.CompletionHeading => semibold,
            _ => throw new ArgumentOutOfRangeException(nameof(role))
        };
        if (role == TextRole.Title)
            label.text = label.text.ToUpperInvariant();
        label.supportRichText = false;
        label.fontStyle = FontStyle.Normal;
        label.fontSize = size;
        label.color = ClockworkUISprites.Ivory;
        label.raycastTarget = false;
    }

    public void Apply(Image image, ClockworkGraphic graphic)
    {
        image.sprite = sprites.Get(graphic);
        image.type = image.sprite.border == Vector4.zero ? Image.Type.Simple : Image.Type.Sliced;
        image.raycastTarget = graphic == ClockworkGraphic.Button;
    }

    public void Dispose() => sprites.Dispose();
}
