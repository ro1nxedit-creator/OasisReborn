#nullable disable warnings
using OasisReborn.Core;
using OasisReborn.Core.Network;
using OasisReborn.Engine.Plugins.General.Components;

namespace OasisReborn.Engine.Plugins.General.PacketHandler;

internal class GatewayLoginResponse : IPacketHandler
{
    /// <summary>
    ///     Gets or sets the opcode.
    /// </summary>
    /// <value>
    ///     The opcode.
    /// </value>
    public ushort Opcode => 0xA102;

    /// <summary>
    ///     Gets or sets the destination.
    /// </summary>
    /// <value>
    ///     The destination.
    /// </value>
    public PacketDestination Destination => PacketDestination.Client;

    /// <summary>
    ///     Handles the packet.
    /// </summary>
    /// <param name="packet">The packet.</param>
    public void Invoke(OasisReborn.Core.Sessions.BotSession session, Packet packet)
    {
        if (packet.ReadByte() == 0x01)
        {
            Log.NotifyLang("AuthGetewaySuccess");
            GeneralViewSink.PendingWindow?.End();

            if (session.ClientType == GameClientType.Japanese)
            {
                packet.ReadUInt(); //Token
                packet.ReadString(); //IP
                packet.ReadUShort(); //Port
                GlobalConfig.Profile.Jsro.Login = packet.ReadString(); //Login
                packet.ReadByte(); //Channel
            }

            var selectedAccount = Accounts.SavedAccounts?.Find(p =>
                p.Username == GlobalConfig.Profile.Bot.AutoLoginAccountUsername
            );

            if (session.ClientType == GameClientType.Global && selectedAccount.Channel == 0x02)
            {
                packet.ReadUInt(); //Token
                packet.ReadString(); //IP
                packet.ReadUShort(); //Port
                packet.ReadByte(); //Channel
                GlobalConfig.Profile.JcPlanet.Login = packet.ReadString(); //Login
            }

            GlobalConfig.Save();

            return;
        }

        var code = packet.ReadByte();

        switch (code)
        {
            case 1:
                Log.NotifyLang("AuthGatewayWrongIdPw");
                break;

            case 2:
                Log.NotifyLang("AuthAccountBanned");
                break;

            case 3:
                Log.NotifyLang("AuthAccountAlreadyInGame");
                break;

            case 4:
                Log.WarnLang("ServerCheck");
                AutoLogin.Handle();
                break;

            case 5:
                Log.WarnLang("ServerFull");
                AutoLogin.Handle();
                break;

            case 15:
                Log.WarnLang("APIServerError");
                break;

            case 26: // queue

                var count = packet.ReadUShort();
                var timestamp = packet.ReadInt();

                GeneralViewSink.PendingWindow.Start(count, timestamp);

                break;

            case 28: // isro block
            case 29: // ksro block
                Log.WarnLang("ServerFull");
                AutoLogin.Handle();
                break;

            case 43:
                Log.WarnLang("TooManyAttempts");
                break;

            default:
                Log.WarnLang("AuthFailed", code);
                break;
        }
    }
}
