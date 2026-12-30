#nullable disable warnings
using OasisReborn.Core.Objects;

namespace OasisReborn.Engine.Alchemy;

/// <summary>
///     The alchemy page surface the botbase reports to; the Avalonia page implements it later.
/// </summary>
public interface IAlchemyView
{
    bool IsRefreshing { get; }

    InventoryItem SelectedItem { get; set; }

    void AddLog(string itemName, string message);
}

/// <summary>
///     Default sink used when no UI is attached.
/// </summary>
internal sealed class NullAlchemyView : IAlchemyView
{
    public bool IsRefreshing => false;

    public InventoryItem SelectedItem { get; set; }

    public void AddLog(string itemName, string message) { }
}
