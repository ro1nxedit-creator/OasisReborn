#nullable disable warnings
﻿namespace OasisReborn.Engine.Alchemy.Bundle;

internal interface IAlchemyBundle
{
    /// <summary>The session the bundle runs in.</summary>
    OasisReborn.Core.Sessions.BotSession Session { get; set; }

    void Start();

    void Stop();

    void Run<T>(T config);
}
