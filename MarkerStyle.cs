using UnityEngine;

namespace BetterMapMarkers;

/// <summary>A marker's size, relative to the game's normal size, and its colour.</summary>
internal sealed record MarkerStyle(string Name, float Scale, Color Colour)
{
    private const float OthersScale = 0.85f;

    public static readonly MarkerStyle Own = new("yellow", 1.5f, new Color32(0xFF, 0xD0, 0x2E, 0xFF));

    /// <summary>Handed out in this order as players join.</summary>
    public static readonly MarkerStyle[] Others =
    {
        new("green", OthersScale, new Color32(0x3D, 0xBE, 0x5B, 0xFF)),
        new("red", OthersScale, new Color32(0xE8, 0x45, 0x3C, 0xFF)),
        new("orange", OthersScale, new Color32(0xF5, 0x82, 0x2A, 0xFF)),
        new("purple", OthersScale, new Color32(0xA8, 0x55, 0xE0, 0xFF)),
    };
}
