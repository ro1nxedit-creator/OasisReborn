#nullable disable warnings
﻿using OasisReborn.Core.Components;
using OasisReborn.Core.Objects.Spawn;

namespace OasisReborn.Core.Objects;

public class DialogState
{
    /// <summary>The session this dialog belongs to.</summary>
    public Sessions.BotSession Session { get; internal set; }

    private uint _dialogNpcId;
    internal uint RequestedCloseNpcId = 0;

    internal uint RequestedNpcId = 0;
    public bool IsInDialog => _dialogNpcId != 0;
    public TalkOption TalkOption { get; set; }

    //Special trader shops with Bargain goods has started.
    public bool IsSpecialityTime { get; set; }

    public SpawnedNpc Npc
    {
        get => _dialogNpcId == 0 ? null : Session.SpawnManager.GetEntity<SpawnedNpc>(_dialogNpcId);
        set => _dialogNpcId = value?.UniqueId ?? 0;
    }
}
