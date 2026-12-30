using OasisReborn.Core;
using Xunit;

namespace OasisReborn.Core.Tests;

public class SessionStateTests
{
    [Fact]
    public void Has_the_four_session_states()
    {
        Assert.Equal(
            new[] { SessionState.Stopped, SessionState.Connecting, SessionState.Running, SessionState.Error },
            Enum.GetValues<SessionState>());
    }
}
