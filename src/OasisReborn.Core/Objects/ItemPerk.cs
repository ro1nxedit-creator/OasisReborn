#nullable disable warnings
using OasisReborn.Core.Client;
﻿using System.ComponentModel.DataAnnotations;
using OasisReborn.Core.Client.ReferenceObjects;

namespace OasisReborn.Core.Objects;

public class ItemPerk
{
    #region Properties

    [Required]
    public uint ItemId { get; init; }

    [Required]
    public uint Token { get; init; }

    public uint Value { get; set; }

    public uint RemainingTime { get; set; }

    public RefObjItem? Item => ReferenceManager.Current.GetRefItem(ItemId);

    #endregion Properties
}
