using System.Collections.ObjectModel;
using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using OasisReborn.Core;

namespace OasisReborn.App.ViewModels;

/// <summary>
///     The sidebar sections other than Training, in sidebar order.
/// </summary>
public enum SidebarSection
{
    Training = 0,
    Lure = 1,
    Trade = 2,
    Alchemy = 3,
    Skills = 4,
    Inventory = 5,
    Party = 6,
    Settings = 7,
    Log = 8,
}

public sealed record SectionRow(string Label, string Value);

/// <summary>
///     A read-only sidebar page: a title and a few label/value rows read from the game state.
/// </summary>
public partial class SectionPageViewModel : ObservableObject
{
    private readonly SidebarSection _section;

    public SectionPageViewModel(SidebarSection section)
    {
        _section = section;
    }

    public string Title =>
        _section switch
        {
            SidebarSection.Lure => "Lure",
            SidebarSection.Trade => "Trade",
            SidebarSection.Alchemy => "Alchemy",
            SidebarSection.Skills => "المهارات",
            SidebarSection.Inventory => "الحقيبة",
            SidebarSection.Party => "البارتي",
            SidebarSection.Settings => "الإعدادات",
            _ => "التدريب",
        };

    public ObservableCollection<SectionRow> Rows { get; } = new();

    public void Refresh()
    {
        Rows.Clear();

        switch (_section)
        {
            case SidebarSection.Lure:
                var lure = PlayerConfig.Profile.Lure;
                Add("المنطقة", string.IsNullOrEmpty(lure.Area?.Name) ? "—" : lure.Area.Name);
                Add("السكربت", string.IsNullOrEmpty(lure.SelectedScriptPath) ? "—" : lure.SelectedScriptPath);
                Add("Walk randomly", YesNo(lure.WalkRandomly));
                break;

            case SidebarSection.Trade:
                var trade = PlayerConfig.Profile.Trade;
                Add("المسار", trade.SelectedRouteListIndex.ToString(CultureInfo.InvariantCulture));
                Add("Trace player", trade.TracePlayer ? trade.TracePlayerName : "لا");
                Add("Town script", YesNo(trade.RunTownScript));
                break;

            case SidebarSection.Alchemy:
                Add("الإعدادات", "بتتظبط من botbase الـ Alchemy");
                break;

            case SidebarSection.Skills:
                Add("المهارات المتعلمة", Game.Player?.Skills?.KnownSkills?.Count.ToString(CultureInfo.InvariantCulture) ?? "—");
                Add("الماستري", Game.Player?.Skills?.Masteries?.Count.ToString(CultureInfo.InvariantCulture) ?? "—");
                Add("Use skills in order", YesNo(PlayerConfig.Profile.Skills.UseSkillsInOrder));
                break;

            case SidebarSection.Inventory:
                Add("العناصر", Game.Player?.Inventory?.GetNormalPartItems().Count.ToString(CultureInfo.InvariantCulture) ?? "—");
                Add("الفاضي", Game.Player?.Inventory?.FreeSlots.ToString(CultureInfo.InvariantCulture) ?? "—");
                Add("Gold", Game.Player?.Gold.ToString("N0", CultureInfo.InvariantCulture) ?? "—");
                break;

            case SidebarSection.Party:
                Add("في بارتي", YesNo(Game.Party?.IsInParty ?? false));
                Add("الأعضاء", Game.Party?.Members?.Count.ToString(CultureInfo.InvariantCulture) ?? "—");
                break;

            case SidebarSection.Settings:
                Add("Client type", GlobalConfig.Profile.Bot.ClientType.ToString());
                Add("Silkroad directory", string.IsNullOrEmpty(GlobalConfig.Profile.SilkroadDirectory) ? "—" : GlobalConfig.Profile.SilkroadDirectory);
                Add("Division / Gateway", $"{GlobalConfig.Profile.DivisionIndex} / {GlobalConfig.Profile.GatewayIndex}");
                Add("اللغة", Kernel.Language);
                break;
        }

        OnPropertyChanged(string.Empty);
    }

    private void Add(string label, string value) => Rows.Add(new SectionRow(label, value));

    private static string YesNo(bool value) => value ? "آه" : "لا";
}
