using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using OasisReborn.Core;
using OasisReborn.Core.Objects;
using OasisReborn.Core.Sessions;
using OasisReborn.Engine.Plugins.Inventory;

namespace OasisReborn.App.ViewModels;

/// <summary>
///     One item in the inventory page.
/// </summary>
public partial class InventoryRowViewModel : ObservableObject
{
    private readonly InventoryItem _item;

    [ObservableProperty]
    private bool _atTrainplace;

    public InventoryRowViewModel(InventoryItem item)
    {
        _item = item;

        Name = GetName(item);
        SlotText = $"#{item.Slot}";
        AmountText = item.Amount > 1 ? $"x{item.Amount}" : string.Empty;
        _atTrainplace = CodeName.Length > 0 && PlayerConfig.Profile.Inventory.ItemsAtTrainplace.Contains(CodeName);
    }

    public InventoryItem Item => _item;

    public byte Slot => _item.Slot;

    public string Name { get; }

    public string SlotText { get; }

    public string AmountText { get; }

    public string CodeName
    {
        get
        {
            try
            {
                return _item.Record?.CodeName ?? string.Empty;
            }
            catch
            {
                return string.Empty;
            }
        }
    }

    [RelayCommand]
    private void Use() => InventoryPlugin.Instance?.Manager?.UseItemBySlot(Slot);

    [RelayCommand]
    private void Drop() => InventoryPlugin.Instance?.Manager?.DropItemBySlot(Slot);

    [RelayCommand]
    private void ToggleTrainplace()
    {
        var manager = InventoryPlugin.Instance?.Manager;
        if (manager == null || string.IsNullOrEmpty(CodeName))
            return;

        AtTrainplace = manager.ToggleItemAtTrainplaceByCodeName(CodeName);
    }

    private static string GetName(InventoryItem item)
    {
        try
        {
            return item.Record?.GetRealName() ?? $"Item {item.ItemId}";
        }
        catch
        {
            return $"Item {item.ItemId}";
        }
    }
}

/// <summary>
///     The inventory page: the items in the character's inventory, with use / drop / trainplace toggle.
/// </summary>
public partial class InventoryPageViewModel : ObservableObject
{
    public ObservableCollection<InventoryRowViewModel> Items { get; } = new();

    public string Summary
    {
        get
        {
            var inventory = SessionManager.Current.Player?.Inventory;
            return inventory == null
                ? "مفيش حقيبة"
                : $"{inventory.Count} عنصر · {inventory.FreeSlots} فاضي من {inventory.Capacity}";
        }
    }

    /// <summary>
    ///     Re-reads the inventory of the current character.
    /// </summary>
    public void Refresh()
    {
        Items.Clear();

        var inventory = SessionManager.Current.Player?.Inventory;
        if (inventory != null)
        {
            foreach (var item in inventory)
                Items.Add(new InventoryRowViewModel(item));
        }

        OnPropertyChanged(nameof(Summary));
    }
}
