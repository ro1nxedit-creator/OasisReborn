using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using OasisReborn.Core.Objects.Party;
using OasisReborn.Core.Sessions;
using OasisReborn.Engine.Plugins.Party;

namespace OasisReborn.App.ViewModels;

/// <summary>
///     One member in the party page.
/// </summary>
public partial class PartyMemberRowViewModel : ObservableObject
{
    private readonly PartyMember _member;

    public PartyMemberRowViewModel(PartyMember member, bool isLeader)
    {
        _member = member;
        IsLeader = isLeader;
    }

    public string Name => _member.Name;

    public string LevelText => $"Lv {_member.Level}";

    public string Guild => string.IsNullOrEmpty(_member.Guild) ? "—" : _member.Guild;

    public bool IsLeader { get; }

    [RelayCommand]
    private void Banish() => _member.Banish();
}

/// <summary>
///     The party page: the party members, who leads, and the leave / banish buttons.
/// </summary>
public partial class PartyPageViewModel : ObservableObject
{
    public ObservableCollection<PartyMemberRowViewModel> Members { get; } = new();

    public string Summary
    {
        get
        {
            var party = SessionManager.Current.Party;
            if (party?.Members == null || party.Members.Count == 0)
                return "مفيش بارتي";

            return $"{party.Members.Count} أعضاء · القائد: {party.Leader?.Name ?? "—"}";
        }
    }

    /// <summary>
    ///     Re-reads the party of the current character.
    /// </summary>
    public void Refresh()
    {
        Members.Clear();

        var party = SessionManager.Current.Party;
        if (party?.Members != null)
        {
            foreach (var member in party.Members)
                Members.Add(new PartyMemberRowViewModel(member, ReferenceEquals(member, party.Leader)));
        }

        OnPropertyChanged(nameof(Summary));
    }

    [RelayCommand]
    private void Leave()
    {
        PartyPlugin.Instance?.Manager?.LeaveParty();
        Refresh();
    }
}
