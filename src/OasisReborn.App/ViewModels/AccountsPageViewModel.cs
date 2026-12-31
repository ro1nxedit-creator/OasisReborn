using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using OasisReborn.Core;
using OasisReborn.Engine.Plugins.General;
using OasisReborn.Engine.Plugins.General.Components;
using OasisReborn.Engine.Plugins.General.Models;

namespace OasisReborn.App.ViewModels;

/// <summary>
///     The accounts page: the saved accounts, the active one, and the login button.
/// </summary>
public partial class AccountsPageViewModel : ObservableObject
{
    [ObservableProperty]
    private string _newUsername = string.Empty;

    [ObservableProperty]
    private string _newPassword = string.Empty;

    [ObservableProperty]
    private string? _selectedAccount;

    [ObservableProperty]
    private string _status = string.Empty;

    public ObservableCollection<string> SavedAccounts { get; } = new();

    [RelayCommand]
    private void AddAccount()
    {
        var username = NewUsername?.Trim();
        if (string.IsNullOrEmpty(username))
            return;

        var accounts = AccountsList;
        if (accounts.All(a => a.Username != username))
            accounts.Add(new Account { Username = username, Password = NewPassword ?? string.Empty });

        SaveAccounts();

        NewUsername = string.Empty;
        NewPassword = string.Empty;

        Refresh();
    }

    [RelayCommand]
    private async Task LoginAsync()
    {
        var manager = GeneralPlugin.Instance?.Manager;
        if (manager == null)
        {
            Status = "الـ General plugin مش متحمّل";
            return;
        }

        Status = "بيشغّل الكلانت...";

        try
        {
            await manager.StartClientAsync();
            Status = "شوف صفحة اللوج";
        }
        catch (Exception ex)
        {
            Status = ex.Message;
            Log.Error($"[Login] {ex.Message}");
        }
    }

    /// <summary>
    ///     Re-reads the saved accounts and the active one.
    /// </summary>
    public void Refresh()
    {
        SavedAccounts.Clear();
        foreach (var account in AccountsList)
            SavedAccounts.Add(account.Username);

        SelectedAccount = GlobalConfig.Profile.Bot.AutoLoginAccountUsername;
    }

    partial void OnSelectedAccountChanged(string? value)
    {
        if (string.IsNullOrEmpty(value))
            return;

        GlobalConfig.Profile.Bot.AutoLoginAccountUsername = value;
        GlobalConfig.Save();
    }

    private static List<Account> AccountsList => Accounts.SavedAccounts ??= new List<Account>();

    private static void SaveAccounts() => Accounts.Save();
}
