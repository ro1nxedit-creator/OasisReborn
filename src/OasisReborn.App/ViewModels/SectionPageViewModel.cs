using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using OasisReborn.Core;
using OasisReborn.Core.Sessions;

namespace OasisReborn.App.ViewModels;

/// <summary>
///     The sidebar sections, in sidebar order.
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
    Accounts = 9,
}

/// <summary>
///     One row of a sidebar page: a label and a text box, a check box, or a read-only value.
/// </summary>
public partial class SectionRowViewModel : ObservableObject
{
    private readonly Action<string>? _setText;
    private readonly Action<bool>? _setBool;
    private readonly Action<string>? _setChoice;

    [ObservableProperty]
    private string _textValue = string.Empty;

    [ObservableProperty]
    private bool _boolValue;

    [ObservableProperty]
    private string _selectedOption = string.Empty;

    public SectionRowViewModel(string label, string value)
    {
        Label = label;
        _textValue = value;
    }

    public SectionRowViewModel(string label, bool value, Action<bool> setBool)
    {
        Label = label;
        _boolValue = value;
        _setBool = setBool;
    }

    public SectionRowViewModel(string label, string value, Action<string> setText)
    {
        Label = label;
        _textValue = value;
        _setText = setText;
    }

    public SectionRowViewModel(string label, string value, IReadOnlyList<string> options, Action<string> setChoice)
    {
        Label = label;
        _selectedOption = value;
        Options = options;
        _setChoice = setChoice;
    }

    public string Label { get; }

    public IReadOnlyList<string> Options { get; } = Array.Empty<string>();

    public bool IsBool => _setBool != null;

    public bool IsText => _setText != null;

    public bool IsChoice => _setChoice != null;

    public bool IsReadOnly => !IsBool && !IsText && !IsChoice;

    partial void OnTextValueChanged(string value) => _setText?.Invoke(value);

    partial void OnBoolValueChanged(bool value) => _setBool?.Invoke(value);

    partial void OnSelectedOptionChanged(string value) => _setChoice?.Invoke(value);
}

/// <summary>
///     A sidebar page: editable settings (bound to the config, saved on change) plus a few read-only values.
/// </summary>
public partial class SectionPageViewModel : ObservableObject
{
    private static BotSession Session => SessionManager.Current;

    private readonly SidebarSection _section;
    private readonly List<(SectionRowViewModel Row, Func<string> Get)> _readOnly = new();

    public SectionPageViewModel(SidebarSection section)
    {
        _section = section;
        BuildRows();
        Refresh();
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

    public ObservableCollection<SectionRowViewModel> Rows { get; } = new();

    /// <summary>
    ///     Re-reads the read-only rows. Editable rows keep what the user typed.
    /// </summary>
    public void Refresh()
    {
        foreach (var (row, get) in _readOnly)
            row.TextValue = get();
    }

    private void BuildRows()
    {
        switch (_section)
        {
            case SidebarSection.Lure:
                var lure = PlayerConfig.Profile.Lure;
                AddBool("Walk randomly", lure.WalkRandomly, v => { lure.WalkRandomly = v; PlayerConfig.Save(); });
                AddBool("Stay at center", lure.StayAtCenter, v => { lure.StayAtCenter = v; PlayerConfig.Save(); });
                AddBool("Use script", lure.UseScript, v => { lure.UseScript = v; PlayerConfig.Save(); });
                AddBool("Use speed drug", lure.UseSpeedDrug, v => { lure.UseSpeedDrug = v; PlayerConfig.Save(); });
                AddText("Script path", lure.SelectedScriptPath, v => { lure.SelectedScriptPath = v; PlayerConfig.Save(); });
                AddReadOnly("المنطقة", () => string.IsNullOrEmpty(lure.Area?.Name) ? "—" : lure.Area.Name);
                break;

            case SidebarSection.Trade:
                var trade = PlayerConfig.Profile.Trade;
                AddBool("Trace player", trade.TracePlayer, v => { trade.TracePlayer = v; PlayerConfig.Save(); });
                AddText("Trace player name", trade.TracePlayerName, v => { trade.TracePlayerName = v; PlayerConfig.Save(); });
                AddBool("Run town script", trade.RunTownScript, v => { trade.RunTownScript = v; PlayerConfig.Save(); });
                AddBool("Use route scripts", trade.UseRouteScripts, v => { trade.UseRouteScripts = v; PlayerConfig.Save(); });
                AddBool("Mount transport", trade.MountTransport, v => { trade.MountTransport = v; PlayerConfig.Save(); });
                AddBool("Wait for hunter", trade.WaitForHunter, v => { trade.WaitForHunter = v; PlayerConfig.Save(); });
                AddReadOnly("المسار", () => trade.SelectedRouteListIndex.ToString(CultureInfo.InvariantCulture));
                break;

            case SidebarSection.Alchemy:
                AddReadOnly("الإعدادات", () => "بتتظبط من botbase الـ Alchemy");
                break;

            case SidebarSection.Skills:
                var skills = PlayerConfig.Profile.Skills;
                AddBool("Use skills in order", skills.UseSkillsInOrder, v => { skills.UseSkillsInOrder = v; PlayerConfig.Save(); });
                AddReadOnly("المهارات المتعلمة", () => Session.Player?.Skills?.KnownSkills?.Count.ToString(CultureInfo.InvariantCulture) ?? "—");
                AddReadOnly("الماستري", () => Session.Player?.Skills?.Masteries?.Count.ToString(CultureInfo.InvariantCulture) ?? "—");
                break;

            case SidebarSection.Inventory:
                var inventory = PlayerConfig.Profile.Inventory;
                AddBool("Auto sort", inventory.AutoSort, v => { inventory.AutoSort = v; PlayerConfig.Save(); });
                AddReadOnly("العناصر", () => Session.Player?.Inventory?.GetNormalPartItems().Count.ToString(CultureInfo.InvariantCulture) ?? "—");
                AddReadOnly("الفاضي", () => Session.Player?.Inventory?.FreeSlots.ToString(CultureInfo.InvariantCulture) ?? "—");
                AddReadOnly("Gold", () => Session.Player?.Gold.ToString("N0", CultureInfo.InvariantCulture) ?? "—");
                break;

            case SidebarSection.Party:
                var party = PlayerConfig.Profile.Party;
                AddBool("Allow invitations", party.AllowInvitations, v => { party.AllowInvitations = v; PlayerConfig.Save(); });
                AddBool("Accept all", party.AcceptAll, v => { party.AcceptAll = v; PlayerConfig.Save(); });
                AddBool("Accept if bot stopped", party.AcceptIfBotStopped, v => { party.AcceptIfBotStopped = v; PlayerConfig.Save(); });
                AddBool("Invite all", party.InviteAll, v => { party.InviteAll = v; PlayerConfig.Save(); });
                AddBool("EXP auto share", party.ExpAutoShare, v => { party.ExpAutoShare = v; PlayerConfig.Save(); });
                AddBool("Item auto share", party.ItemAutoShare, v => { party.ItemAutoShare = v; PlayerConfig.Save(); });
                AddReadOnly("في بارتي", () => YesNo(Session.Party?.IsInParty ?? false));
                AddReadOnly("الأعضاء", () => Session.Party?.Members?.Count.ToString(CultureInfo.InvariantCulture) ?? "—");
                break;

            case SidebarSection.Settings:
                AddText(
                    "Silkroad directory",
                    GlobalConfig.Profile.SilkroadDirectory,
                    v => { GlobalConfig.Profile.SilkroadDirectory = v; GlobalConfig.Save(); }
                );
                AddText(
                    "Silkroad executable",
                    GlobalConfig.Profile.SilkroadExecutable,
                    v => { GlobalConfig.Profile.SilkroadExecutable = v; GlobalConfig.Save(); }
                );
                AddChoice(
                    "Client type",
                    GlobalConfig.Profile.Bot.ClientType.ToString(),
                    Enum.GetNames<GameClientType>(),
                    v =>
                    {
                        if (!Enum.TryParse<GameClientType>(v, out var clientType))
                            return;

                        GlobalConfig.Profile.Bot.ClientType = clientType;
                        Session.ClientType = clientType;
                        GlobalConfig.Save();
                    }
                );
                AddReadOnly("Division / Gateway", () => $"{GlobalConfig.Profile.DivisionIndex} / {GlobalConfig.Profile.GatewayIndex}");
                AddReadOnly("اللغة", () => Kernel.Language);
                break;
        }
    }

    private void AddBool(string label, bool value, Action<bool> set) => Rows.Add(new SectionRowViewModel(label, value, set));

    private void AddText(string label, string value, Action<string> set) => Rows.Add(new SectionRowViewModel(label, value, set));

    private void AddChoice(string label, string value, IReadOnlyList<string> options, Action<string> set) =>
        Rows.Add(new SectionRowViewModel(label, value, options, set));

    private void AddReadOnly(string label, Func<string> get)
    {
        var row = new SectionRowViewModel(label, get());
        Rows.Add(row);
        _readOnly.Add((row, get));
    }

    private static string YesNo(bool value) => value ? "آه" : "لا";
}
