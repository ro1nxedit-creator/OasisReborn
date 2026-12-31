using OasisReborn.Core.Components;
using Xunit;

namespace OasisReborn.App.Tests;

public class LanguageDataTests
{
    [Fact]
    public void The_language_files_are_copied_and_loaded()
    {
        LanguageManager.LoadAll("en_US");

        Assert.False(string.IsNullOrEmpty(LanguageManager.GetLangBySpecificKey("OasisReborn.Engine", "ClientStartingError")));
        Assert.False(string.IsNullOrEmpty(LanguageManager.GetLangBySpecificKey("OasisReborn.App", "LabelPetName")));
    }
}
