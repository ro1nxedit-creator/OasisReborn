#nullable disable warnings
using System.Net;
using System.Threading.Tasks;
using OasisReborn.Core;

namespace OasisReborn.Engine.Plugins.General.Components;

/// <summary>
///     The dialogs the 4game (RuSro) login flow needs. The Avalonia UI sets them;
///     the defaults only log, so the flow stays headless-safe.
/// </summary>
public static class RuSroAuthPrompts
{
    /// <summary>Shows a message box: (title, message).</summary>
    public static Action<string, string> ShowMessage { get; set; } =
        (title, message) => Log.Warn($"[RuSroAuth] {title}: {message}");

    /// <summary>Asks the user for the email code: (title, message) -> code, or null when cancelled.</summary>
    public static Func<string, string, string> AskEmailCode { get; set; } = (title, message) => null;

    /// <summary>Asks whether to request a new code: (title, message) -> true to resend.</summary>
    public static Func<string, string, bool> AskResend { get; set; } = (title, message) => false;

    /// <summary>Shows the 4game verification page: (captchaUri, requestUri, cookies) -> redirect uri.</summary>
    public static Func<Uri, Uri, CookieContainer, Task<bool>> ShowCaptcha { get; set; } = (captcha, request, cookies) => Task.FromResult(false);
}
