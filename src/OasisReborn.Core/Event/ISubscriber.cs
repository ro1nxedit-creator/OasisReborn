#nullable disable warnings
﻿using System;
using System.Collections.Generic;

namespace OasisReborn.Core.Event;

public interface ISubscriber
{
    /// <summary>
    ///     Gets the subscribed events.
    /// </summary>
    /// <returns></returns>
    IEnumerable<(string name, Delegate handler)> GetSubscribedEvents();
}
