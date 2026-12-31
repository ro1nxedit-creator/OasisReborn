#nullable disable warnings
using System.Threading;
using OasisReborn.Core.Plugins;
using OasisReborn.Core;
using OasisReborn.Core.Components;
using OasisReborn.Core.Event;

namespace OasisReborn.Core;

/// <summary>
///     The main bot loop: ticks the active botbase every 100 ms while the game is ready.
///     Ported from RSBot.Core.Bot (the WinForms view members were dropped).
/// </summary>
public class Bot
{
    /// <summary>The session this bot loop drives.</summary>
    public Sessions.BotSession Session { get; set; }

    private readonly object _lock = new();
    private Task _workerTask;

    /// <summary>
    ///     Gets or sets a value indicating whether this <see cref="Bot" /> is running.
    /// </summary>
    public volatile bool Running;

    /// <summary>
    ///     Gets or sets the <see cref="CancellationTokenSource" /> of the running loop.
    /// </summary>
    public CancellationTokenSource TokenSource;

    /// <summary>
    ///     Gets the active botbase.
    /// </summary>
    public IBotbase Botbase { get; private set; }

    /// <summary>
    ///     Sets the botbase.
    /// </summary>
    public void SetBotbase(IBotbase botBase)
    {
        Botbase = botBase;

        EventManager.FireEvent("OnSetBotbase", botBase);
    }

    /// <summary>
    ///     Starts this instance.
    /// </summary>
    public void Start()
    {
        CancellationTokenSource tokenSource;

        lock (_lock)
        {
            if (Running || Botbase == null || (_workerTask != null && !_workerTask.IsCompleted))
                return;

            tokenSource = new CancellationTokenSource();
            TokenSource = tokenSource;
            Running = true;
            _workerTask = Task.Run(() => RunAsync(tokenSource), tokenSource.Token);
        }
    }

    private async Task RunAsync(CancellationTokenSource tokenSource)
    {
        var token = tokenSource.Token;

        try
        {
            EventManager.FireEvent("OnStartBot");
            Botbase.Start();

            while (!token.IsCancellationRequested)
            {
                if (Session.Ready)
                    Botbase.Tick();

                await Task.Delay(100, token);
            }
        }
        catch (OperationCanceledException) when (token.IsCancellationRequested) { }
        catch (Exception ex)
        {
            Log.Fatal(ex);
        }
        finally
        {
            if (ReferenceEquals(TokenSource, tokenSource))
                Running = false;
        }
    }

    /// <summary>
    ///     Stops this instance.
    /// </summary>
    public void Stop()
    {
        CancellationTokenSource tokenSource;

        lock (_lock)
        {
            if (Botbase == null || !Running)
                return;

            Running = false;
            tokenSource = TokenSource;
        }

        if (tokenSource != null && !tokenSource.IsCancellationRequested)
            tokenSource.Cancel();

        EventManager.FireEvent("OnStopBot");
        Log.Notify($"Stopping bot {Botbase.Name}");

        CancelActionOnStop();

        Session.SelectedEntity = null;

        Session.ScriptManager.Stop();
        Session.ShoppingManager.Stop();
        Session.PickupManager.Stop();
        Botbase.Stop();

        Log.Notify($"Stopped bot {Botbase.Name}");
        Log.Status("Bot stopped");
    }

    private void CancelActionOnStop()
    {
        var player = Session.Player;
        if (player == null || !player.InAction)
            return;

        _ = CancelActionOnStopAsync();

        async Task CancelActionOnStopAsync()
        {
            const int attempts = 5;
            const int retryDelay = 1000;

            for (var i = 0; i < attempts; i++)
            {
                if (Running || !Session.Ready || !ReferenceEquals(Session.Player, player) || !player.InAction)
                    return;

                Session.SkillManager.CancelAction(0);

                if (i == attempts - 1)
                    return;

                await Task.Delay(retryDelay).ConfigureAwait(false);
            }
        }
    }
}
