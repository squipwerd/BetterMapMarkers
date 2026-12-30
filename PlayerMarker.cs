using System;
using Il2CppScheduleOne.PlayerScripts;
using UnityEngine;
using UnityEngine.UI;

namespace BetterMapMarkers;

/// <summary>
/// One player's marker. The game builds each from a shared prefab: a white outline, a white circle tinted blue
/// ("Fill") and a white arrow, all inside "IconContainer". Only this player's copy is changed. The game moves the
/// marker's root and turns the container, but never sets the container's scale or the fill's colour, so setting
/// them once per copy is enough and nothing fights over them.
/// </summary>
internal sealed class PlayerMarker
{
    private RectTransform _icon;
    private Image _fill;
    private Vector3 _originalScale;
    private Color _originalColour;
    private bool _applied;

    public PlayerMarker(Player player, MarkerStyle style)
    {
        Player = player;
        Style = style;
    }

    public Player Player { get; }
    public MarkerStyle Style { get; }

    public void Update(bool enabled)
    {
        if (!FindIcon() || enabled == _applied) return;
        _icon.localScale = enabled ? _originalScale * Style.Scale : _originalScale;
        _fill.color = enabled ? Style.Colour : _originalColour;
        _applied = enabled;
    }

    /// <summary>
    /// The game sometimes destroys a marker and builds a new one. The original look is read once per copy,
    /// so the size can never build up.
    /// </summary>
    private bool FindIcon()
    {
        if (_icon != null) return true; // Unity's null check: false once the object is destroyed

        var poi = Player.PoI;
        var icon = poi == null ? null : poi.IconContainer;
        if (icon == null) return false; // the map is not ready yet

        var fill = icon.Find("Fill")?.GetComponent<Image>();
        if (fill == null) throw new InvalidOperationException("The map marker has no 'Fill' image.");

        _icon = icon;
        _fill = fill;
        _originalScale = icon.localScale;
        _originalColour = fill.color;
        _applied = false;
        return true;
    }
}
