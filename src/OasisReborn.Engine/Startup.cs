#nullable disable warnings
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using OasisReborn.Core;
using OasisReborn.Core.Client;
using OasisReborn.Core.Components;
using OasisReborn.Core.Network;
using OasisReborn.Core.Plugins;
using OasisReborn.Core.Sessions;
using OasisReborn.Engine.Alchemy;
using OasisReborn.Engine.Lure;
using OasisReborn.Engine.Trade;
using OasisReborn.Engine.Training;
using OasisReborn.FileSystem;

namespace OasisReborn.Engine;

/// <summary>
///     Brings the current session up: config, packet handlers, managers, the default botbase,
///     the PK2 archives and the game reference data.
/// </summary>
public static class Startup
{
    /// <summary>
    ///     Runs the startup sequence. Returns false when the game data could not be loaded
    ///     (e.g. no Silkroad directory configured); the handlers and managers are registered either way.
    /// </summary>
    public static bool Initialize()
    {
        GlobalConfig.Load();
        LanguageManager.LoadAll(Kernel.Language);

        var session = SessionManager.Current;
        InitializeSession(session);

        ClientlessManager.Initialize();

        Kernel.Bot.Session = session;

        var botbases = CreateBotbases();
        foreach (var botbase in botbases)
        {
            botbase.Session = session;
            botbase.Register();
        }

        var selectedBotbase =
            botbases.FirstOrDefault(b => b.Name == GlobalConfig.Profile.Bot.BotbaseName) ?? botbases[0];
        Kernel.Bot.SetBotbase(selectedBotbase);

        ClientManager.Launcher = new GameClientLauncher();

        InitializePlugins();

        return EnsureGameData(session);
    }

    /// <summary>
    ///     Opens the game archives and loads the game data (the reference manager) of a session.
    ///     Called at startup, and again when the Silkroad directory is set later (Settings page).
    /// </summary>
    public static bool EnsureGameData(BotSession session)
    {
        if (session.ReferenceManager != null)
            return true;

        if (!InitializeArchiveFiles(session))
            return false;

        var referenceManager = new ReferenceManager { Session = session };
        session.ReferenceManager = referenceManager;
        referenceManager.Load();

        // the game data and the archives are the same for every session
        foreach (var other in SessionManager.Sessions)
        {
            other.ReferenceManager ??= referenceManager;
            other.MediaPk2 ??= session.MediaPk2;
            other.DataPk2 ??= session.DataPk2;
        }

        return true;
    }

    /// <summary>
    ///     Registers the packet handlers and initializes the managers of one session.
    ///     Called for the first session at startup and for every new account tab.
    /// </summary>
    public static void InitializeSession(BotSession session)
    {
        session.ClientType = GlobalConfig.Profile.Bot.ClientType;

        BuiltInHandlers.Register(session.Packets);
        BuiltInHandlers.RegisterHooks(session.Packets);

        session.SkillManager.Initialize();
        session.ShoppingManager.Initialize();
        session.ScriptManager.Initialize();
        session.CommandManager.Initialize();

        // the game data and the archives are the same for every session
        var current = SessionManager.Current;
        session.ReferenceManager ??= current?.ReferenceManager ?? ReferenceManager.Current;
        session.MediaPk2 ??= current?.MediaPk2;
        session.DataPk2 ??= current?.DataPk2;
    }

    /// <summary>
    ///     Initializes the plugins that ship with the engine (one <see cref="IPlugin" /> per feature page).
    /// </summary>
    public static void InitializePlugins()
    {
        foreach (var type in typeof(Startup).Assembly.GetTypes())
        {
            if (type.IsAbstract || type.IsInterface || !typeof(IPlugin).IsAssignableFrom(type))
                continue;

            try
            {
                ((IPlugin)Activator.CreateInstance(type)).Initialize();
            }
            catch (Exception ex)
            {
                Log.Error($"[Startup] Plugin {type.Name} failed to initialize: {ex.Message}");
            }
        }
    }

    /// <summary>
    ///     The botbases that ship with the engine.
    /// </summary>
    public static IReadOnlyList<IBotbase> CreateBotbases() =>
        new IBotbase[] { new TrainingBase(), new LureBotbase(), new TradeBase(), new AlchemyBase() };

    private static bool InitializeArchiveFiles(BotSession session)
    {
        var directory = GlobalConfig.Profile.SilkroadDirectory;
        var pk2Key = GlobalConfig.Profile.Pk2Key;

        if (string.IsNullOrWhiteSpace(directory))
        {
            Log.Warn("[Startup] No Silkroad directory configured; set it in the Settings page.");
            return false;
        }

        try
        {
            session.MediaPk2 = new PackFileSystem(Path.Combine(directory, "media.pk2"), pk2Key);
            session.DataPk2 = new PackFileSystem(Path.Combine(directory, "data.pk2"), pk2Key);
            return true;
        }
        catch (Exception ex)
        {
            Log.Error($"[Startup] Could not open the game archives in '{directory}': {ex.Message}");
            return false;
        }
    }
}
