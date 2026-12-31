using System;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using OasisReborn.Core.Update;

namespace OasisReborn.App.ViewModels;

/// <summary>
///     The update page: check the latest build, download it (only the changed files when
///     possible) and restart into it.
/// </summary>
public partial class UpdatePageViewModel : ObservableObject
{
    private readonly UpdateService _service = new();

    [ObservableProperty]
    private string _currentVersion = "—";

    [ObservableProperty]
    private string _status = "اضغط «بحث عن تحديث»";

    [ObservableProperty]
    private bool _hasUpdate;

    [ObservableProperty]
    private bool _busy;

    public void Refresh()
    {
        CurrentVersion = _service.LocalVersion ?? "مفيش manifest";
    }

    [RelayCommand]
    private async Task CheckAsync()
    {
        if (Busy)
            return;

        Busy = true;
        Status = "بيدوّر على تحديث...";

        try
        {
            var result = await _service.CheckAsync();

            if (!string.IsNullOrEmpty(result.Error))
            {
                HasUpdate = false;
                Status = $"مش قادر يوصل: {result.Error}";
            }
            else if (!result.HasUpdate)
            {
                HasUpdate = false;
                Status = "إنت على آخر نسخة";
            }
            else
            {
                HasUpdate = true;
                Status = $"فيه نسخة جديدة: {result.RemoteVersion} (عندك {result.LocalVersion ?? "قديمة"})";
            }
        }
        catch (Exception ex)
        {
            Status = ex.Message;
        }
        finally
        {
            Busy = false;
        }
    }

    [RelayCommand]
    private async Task UpdateAsync()
    {
        if (Busy)
            return;

        Busy = true;
        Status = "بينزّل التحديث...";

        try
        {
            var downloaded = await _service.DownloadAsync();
            if (!downloaded)
            {
                Status = "مش قادر ينزّل التحديث";
                return;
            }

            Status = "هيعيد التشغيل ويطبّق التحديث...";
            _service.ApplyPendingAndRestart();

            Environment.Exit(0);
        }
        catch (Exception ex)
        {
            Status = ex.Message;
        }
        finally
        {
            Busy = false;
        }
    }
}
