using System;
using System.Collections.ObjectModel;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using OasisReborn.Core.Objects.Spawn;
using OasisReborn.Core.Sessions;

namespace OasisReborn.App.ViewModels;

/// <summary>
///     One entity around the player in the map page.
/// </summary>
public sealed class MapEntityRowViewModel
{
    public MapEntityRowViewModel(SpawnedBionic bionic, double distance)
    {
        Name = GetName(bionic);
        Kind = bionic switch
        {
            SpawnedPlayer => "لاعب",
            SpawnedMonster => "وحش",
            SpawnedNpc => "NPC",
            _ => "—",
        };
        Distance = $"{distance:0} m";
    }

    public string Name { get; }

    public string Kind { get; }

    public string Distance { get; }

    private static string GetName(SpawnedBionic bionic)
    {
        try
        {
            if (bionic is SpawnedPlayer player && !string.IsNullOrEmpty(player.Name))
                return player.Name;

            return bionic.Record?.GetRealName() ?? $"#{bionic.UniqueId}";
        }
        catch
        {
            return $"#{bionic.UniqueId}";
        }
    }
}

/// <summary>
///     The map page: the player's position and the entities around him, nearest first.
/// </summary>
public partial class MapPageViewModel : ObservableObject
{
    private const int MaxEntities = 25;

    public ObservableCollection<MapEntityRowViewModel> Entities { get; } = new();

    public string PositionText
    {
        get
        {
            var player = SessionManager.Current.Player;
            if (player == null)
                return "مفيش شخصية";

            var position = player.Position;
            return $"X {position.X:0} · Y {position.Y:0} · قطاع ({position.Region.X}, {position.Region.Y}) · منطقة {position.Region.Id}";
        }
    }

    public string Summary => Entities.Count == 0 ? "مفيش كيانات حواليك" : $"{Entities.Count} كيان حواليك";

    /// <summary>
    ///     Re-reads the player's position and the entities around him.
    /// </summary>
    public void Refresh()
    {
        Entities.Clear();

        var session = SessionManager.Current;
        var player = session.Player;
        if (player != null && session.SpawnManager.TryGetEntities<SpawnedBionic>(out var entities))
        {
            var origin = player.Position;

            foreach (var entity in entities
                         .Where(e => e != null && e.UniqueId != player.UniqueId)
                         .OrderBy(e => e.Movement.Source.DistanceTo(origin))
                         .Take(MaxEntities))
            {
                Entities.Add(new MapEntityRowViewModel(entity, entity.Movement.Source.DistanceTo(origin)));
            }
        }

        OnPropertyChanged(nameof(PositionText));
        OnPropertyChanged(nameof(Summary));
    }
}
