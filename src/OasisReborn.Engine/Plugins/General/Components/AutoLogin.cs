#nullable disable warnings
using System;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using OasisReborn.Core;
using OasisReborn.Core.Components;
using OasisReborn.Core.Event;
using OasisReborn.Core.Network;
using OasisReborn.Core.Network.Protocol;
using OasisReborn.Engine.Plugins.General.Models;
using Server = OasisReborn.Engine.Plugins.General.Models.Server;

namespace OasisReborn.Engine.Plugins.General.Components;

internal static class AutoLogin
{
    public static OasisReborn.Core.Sessions.BotSession Session { get; set; }

    /// <summary>
    ///     Is the auto login pending <c>true</c> otherwise; <c>false</c>
    /// </summary>
    public static bool Pending;

    public static CancellationTokenSource? Cts { get; private set; }

    /// <summary>
    ///     Is the auto login handling <c>true</c> otherwise; <c>false</c>
    /// </summary>
    private static bool _busy;

    /// <summary>
    ///     Does the automatic login.
    /// </summary>
    public static async void Handle()
    {
        if (Pending)
            return;

        if (_busy)
            return;

        Log.StatusLang("WaitingUser");

        _busy = true;

        if (!GlobalConfig.Profile.Bot.EnableAutomatedLogin)
        {
            _busy = false;

            await Task.Delay(5000);
            ClientlessManager.RequestServerList();
            return;
        }

        var selectedAccount = Accounts.SavedAccounts?.Find(p =>
            p.Username == GlobalConfig.Profile.Bot.AutoLoginAccountUsername
        );
        if (selectedAccount == null)
        {
            _busy = false;
            Log.WarnLang("NoHaveAccountForAutoLogin");
            await Task.Delay(5000);
            ClientlessManager.RequestServerList();
            return;
        }

        var server = Serverlist.GetServerByName(selectedAccount.Servername);
        if (server == null && Serverlist.Servers != null)
        {
            Log.NotifyLang("ServerNotFound", selectedAccount.Servername);

            server = Serverlist.Servers.First();

            Log.NotifyLang("SelectedFirstServer", server.Name);
        }

        Session.JoinedServer = server.Name;

        // is server check [Lazy :)]
        if (!server.Status)
        {
            _busy = false;

            Log.NotifyLang("ServerCheck");

            await Task.Delay(5000);
            ClientlessManager.RequestServerList();

            return;
        }

        //Wait for the configured delay before sending the login request
        //It is possible to cancel in case of manual login to the server
        if (GlobalConfig.Profile.Bot.EnableLoginDelay)
        {
            int delay = (int)GlobalConfig.Profile.Bot.LoginDelay * 1000;
            Cts = new CancellationTokenSource();

            try
            {
                await Task.Delay(delay, Cts.Token);
            }
            catch (TaskCanceledException)
            {
                _busy = false;
                Log.Debug("Manual login has been detected. AutoLogin is cancelled this time!");
                return;
            }
            finally
            {
                Cts.Dispose();
                Cts = null;
            }
        }

        SendLoginRequest(selectedAccount, server);
    }

    /// <summary>
    ///     Sends the secondary password if have.
    /// </summary>
    internal static void SendSecondaryPassword()
    {
        if (Accounts.Joined == null)
            return;

        if (!GlobalConfig.Profile.Bot.EnableAutomatedLogin)
            return;

        var secondaryPassword = Accounts.Joined.SecondaryPassword;

        if (string.IsNullOrWhiteSpace(secondaryPassword))
            return;

        Blowfish blowfish = new();
        byte[] key = { 0x0F, 0x07, 0x3D, 0x20, 0x56, 0x62, 0xC9, 0xEB };

        if (Session.ClientType == GameClientType.Rigid)
            key = key.Reverse().ToArray();

        blowfish.Initialize(key);

        var encodedBuffer = blowfish.Encode(Encoding.ASCII.GetBytes(secondaryPassword));

        var packet = new Packet(0x6117, true);
        packet.WriteByte(4);
        packet.WriteUShort(secondaryPassword.Length);
        packet.WriteBytes(encodedBuffer);
        Session.Packets.SendPacket(packet, PacketDestination.Server);
    }

    /// <summary>
    ///     Sends the login request.
    /// </summary>
    /// <param name="account">The account.</param>
    /// <param name="server">The server.</param>
    private static void SendLoginRequest(Account account, Server server)
    {
        Log.NotifyLang("LoginCredentials", server.Name);

        ushort opcode = 0x6102;
        if (Session.ClientType >= GameClientType.Chinese)
            opcode = 0x610A;

        var loginPacket = new Packet(opcode, true);
        loginPacket.WriteByte(Session.ReferenceManager.DivisionInfo.Locale);
        if (Session.ClientType == GameClientType.RuSro)
        {
            loginPacket.WriteString(GlobalConfig.Profile.RuSro.Login);
            loginPacket.WriteString(GlobalConfig.Profile.RuSro.Password);
        }
        else if (Session.ClientType == GameClientType.Japanese)
        {
            loginPacket.WriteString(string.Empty);
            loginPacket.WriteString(GlobalConfig.Profile.Jsro.Token);
        }
        else
        {
            loginPacket.WriteString(account.Username);
            loginPacket.WriteString(account.Password);
        }

        Session.MacAddress = GenerateMacAddress();

        if (
            Session.ClientType == GameClientType.Turkey
            || Session.ClientType == GameClientType.VTC_Game
            || Session.ClientType == GameClientType.RuSro
            || Session.ClientType == GameClientType.Korean
            || Session.ClientType == GameClientType.Japanese
            || Session.ClientType == GameClientType.Taiwan
        )
            loginPacket.WriteBytes(Session.MacAddress);

        loginPacket.WriteUShort(server.Id);

        if (Session.ClientType == GameClientType.Chinese)
        {
            if (!ChineseGatewayLogin.TryWriteVerificationAndTicket(loginPacket, account.Username))
            {
                _busy = false;
                return;
            }
        }
        else if (opcode == 0x610A)
            loginPacket.WriteByte(account.Channel);

        Session.Packets.SendPacket(loginPacket, PacketDestination.Server);

        Accounts.Joined = account;
        Serverlist.Joining = server;

        _busy = false;
    }

    /// <summary>
    ///     Generates valid MAC address.
    /// </summary>
    /// <returns></returns>
    private static byte[] GenerateMacAddress()
    {
        Random rand = new Random();
        byte firstByte = (byte)(rand.Next(0, 256) & 0xFE);

        byte[] macBytes = new byte[6];
        macBytes[0] = firstByte;
        for (int i = 1; i < 6; i++)
        {
            macBytes[i] = (byte)rand.Next(0, 256);
        }

        return macBytes;
    }

    /// <summary>
    ///     Sends the static captcha.
    /// </summary>
    public static void SendStaticCaptcha()
    {
        if (!GlobalConfig.Profile.Bot.EnableStaticCaptcha || !GlobalConfig.Profile.Bot.EnableAutomatedLogin)
            return;

        var captcha = GlobalConfig.Profile.Bot.StaticCaptcha;
        captcha ??= string.Empty;

        Log.NotifyLang("EnteringCaptcha", captcha);

        var packet = new Packet(0x6323);
        packet.WriteString(captcha);

        Session.Packets.SendPacket(packet, PacketDestination.Server);
    }

    /// <summary>
    ///     Enters the game.
    /// </summary>
    /// <param name="character">The character.</param>
    public static void EnterGame(string character)
    {
        if (!GlobalConfig.Profile.Bot.EnableAutomatedLogin)
            return;

        var packet = new Packet(0x7001);
        packet.WriteString(character);
        Session.Packets.SendPacket(packet, PacketDestination.Server);

        PlayerConfig.Load(character);

        EventManager.FireEvent("OnEnterGame");
    }
}
