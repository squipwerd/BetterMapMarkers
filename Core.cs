using System;
using System.Collections.Generic;
using Il2CppScheduleOne.PlayerScripts;
using MelonLoader;

[assembly: MelonInfo(typeof(BetterMapMarkers.Core), ModInfo.Name, ModInfo.Version, ModInfo.Author)]
[assembly: MelonGame("TVGS", "Schedule I")]

namespace BetterMapMarkers;

/// <summary>
/// Makes the local player's map marker bigger and yellow, and the other players' markers slightly smaller
/// with a colour each. Everything happens on this computer only; nothing is sent to other players.
/// </summary>
public sealed class Core : MelonMod
{
    private readonly List<PlayerMarker> _markers = new();
    private MelonPreferences_Entry<bool> _enabled;
    private bool _failed;

    public override void OnInitializeMelon()
    {
        // Saved to UserData/MelonPreferences.cfg in the r2modman profile.
        var settings = MelonPreferences.CreateCategory(ModInfo.Name);
        _enabled = settings.CreateEntry("Enabled", true, description: "Change the size and colour of player markers on the map.");
        LoggerInstance.Msg(_enabled.Value ? "Loaded." : "Loaded, but disabled in settings.");
    }

    public override void OnUpdate()
    {
        if (_failed) return;
        try
        {
            // Unity's null check: a player who left, or whose save was closed, frees their colour here.
            _markers.RemoveAll(marker => marker.Player == null);

            var local = Player.Local;
            if (local == null) return; // until then, "you" cannot be told apart from the others

            var players = Player.PlayerList;
            for (var i = 0; i < players.Count; i++)
            {
                var player = players[i];
                if (player != null && !_markers.Exists(marker => marker.Player == player)) Add(player, isLocal: player == local);
            }
            foreach (var marker in _markers) marker.Update(_enabled.Value);
        }
        catch (Exception e)
        {
            // Stop instead of failing every frame, for example after a game update.
            _failed = true;
            LoggerInstance.Error("Turned off until the next launch because of an error:", e);
        }
    }

    private void Add(Player player, bool isLocal)
    {
        var style = isLocal ? MarkerStyle.Own : MarkerStyle.Others[FirstFreeColour()];
        _markers.Add(new PlayerMarker(player, style));
        LoggerInstance.Msg($"{(isLocal ? "Your marker" : "Another player's marker")}: {style.Name}, {style.Scale}x.");
    }

    /// <summary>The first colour used by the fewest players here, so colours repeat only once all are taken.</summary>
    private int FirstFreeColour()
    {
        int best = 0, fewest = int.MaxValue;
        for (var i = 0; i < MarkerStyle.Others.Length; i++)
        {
            var uses = _markers.FindAll(marker => marker.Style == MarkerStyle.Others[i]).Count;
            if (uses < fewest) (best, fewest) = (i, uses);
        }
        return best;
    }
}
