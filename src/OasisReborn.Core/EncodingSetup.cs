using System.Runtime.CompilerServices;
using System.Text;

namespace OasisReborn.Core;

/// <summary>
/// Registers the legacy codepages the Silkroad protocol uses (949, 950, 932, 1251, 1254, ...).
/// </summary>
internal static class EncodingSetup
{
    [ModuleInitializer]
    internal static void Register() => Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
}
