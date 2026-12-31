#nullable disable warnings
using OasisReborn.Core.Client;
﻿using OasisReborn.Core.Client.ReferenceObjects;

namespace OasisReborn.Core.Objects.Quests;

public struct ActiveQuest
{
    public uint Id;
    public int AchievementAmount;
    public int RequiredShareParty;

    public byte Unknown1;
    public byte Unknown2;

    public QuestType Type;
    public int RemainingTime;
    public QuestStatus Status;
    public QuestObjective[] Objectives;
    public uint[] Npcs;
    public RefQuest Quest => ReferenceManager.Current.GetRefQuest(Id);
}
