using DynamicEvaluator.Commands;

using Microsoft.Extensions.Caching.Memory;

namespace EngineerCalc;

internal sealed class CommandHost : ICommandHost
{
    private readonly IMemoryCache _memoryCache;

    public CommandHost(HttpContext context, IMemoryCache memoryCache)
    {
        SessionId = CalculateSessionId(context);
        _memoryCache = memoryCache;
        Renderer = new HtmlRenderer(context.Response);
        Session = GetSession();
        Version = GetVersion();
    }

    private static Version GetVersion()
        => typeof(CommandHost).Assembly.GetName().Version ?? new Version();

    private static string CalculateSessionId(HttpContext context)
    {
        using var sha256 = System.Security.Cryptography.SHA256.Create();
        using var memoryStream = new MemoryStream(new byte[4096]);
        memoryStream.Write(context.Connection.RemoteIpAddress?.MapToIPv6().GetAddressBytes());
        memoryStream.Write(context.Request.Headers.UserAgent.GetBytes());
        memoryStream.Write(context.Request.Headers.AcceptLanguage.GetBytes());
        memoryStream.Seek(0, SeekOrigin.Begin);
        return Convert.ToBase64String(sha256.ComputeHash(memoryStream));
    }

    private SessionData GetSession()
    {
        if (_memoryCache.TryGetValue(SessionId, out SessionData? session)
            && session != null)
        {
            return session;
        }
        session = new SessionData();
        _memoryCache.Set(SessionId, session, TimeSpan.FromHours(1));
        return session;
    }

    public SessionData Session { get; }

    public IRenderer Renderer { get; }

    public string SessionId { get; }

    public Version Version { get; }

    public void UpdateSession()
        => _memoryCache.Set(SessionId, Session, TimeSpan.FromHours(1));
}
