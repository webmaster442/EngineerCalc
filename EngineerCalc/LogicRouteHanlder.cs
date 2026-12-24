using DynamicEvaluator;
using DynamicEvaluator.Commands;

using Microsoft.Extensions.Caching.Memory;

namespace EngineerCalc;

internal sealed class LogicRouteHanlder : RouteHandler
{
    private readonly CommandRunner _runner;
    private readonly ExpressionFactory _expressionFactory;
    private readonly IMemoryCache _memoryCache;

    public LogicRouteHanlder(CommandRunner runner,
                             ExpressionFactory expressionFactory,
                             IMemoryCache memoryCache)
    {
        _runner = runner;
        _expressionFactory = expressionFactory;
        _memoryCache = memoryCache;
    }

    public override void Map(WebApplication webApplication)
    {
        webApplication.MapPost("/execute", async (HttpContext context) => await Execute(context));
        webApplication.MapGet("/prompt", async (HttpContext context) => await Prompt(context));
    }

    private async Task Prompt(HttpContext context)
    {
        SessionData session = GetSession(context);
        context.Response.ContentType = "text/html; charset=utf-8";
        await context.Response.WriteAsync("<p>");
        await context.Response.WriteAsync(session.ParseMode == ParseMode.Infix ? "Infix mode" : "RPN mode");
        await context.Response.WriteAsync(" &gt;");
        await context.Response.WriteAsync("</p>");
        await context.Response.Body.FlushAsync();
    }

    private async Task Execute(HttpContext context)
    {
        string input = await new StreamReader(context.Request.Body).ReadToEndAsync();

        context.Response.ContentType = "text/html; charset=utf-8";
        HtmlRenderer renderer = new(context.Response);

        SessionData session = GetSession(context);

        try
        {

            if (input.StartsWith('.'))
            {
                // Command execution logic here
                Result result = await _runner.ExecuteAsync(input, renderer, context.RequestAborted);
                if (result is Result.Success)
                {
                    // Do nothing, the renderer has already written the output
                }
                else if (result is Result.Error error)
                {
                    await renderer.ResultAsync(input, error.Message);
                }
            }
            else
            {

                // Expression evaluation logic here
                IExpression expression = (session.ParseMode == ParseMode.Infix)
                    ? _expressionFactory.Create(input)
                    : _expressionFactory.CreateFromRpn(input);

                var calculation = expression.Evaluate(session.Variables);

                await renderer.ResultAsync(expression.ToLatex(), calculation);

                UpdateSession(context, session);
            }
        }
        catch (Exception ex)
        {
            await renderer.ErrorAsync($"An unexpected error occurred: {ex.Message}");
        }
    }

    private void UpdateSession(HttpContext context, SessionData session)
    {
        string sessionId = CalculateSessionId(context);
        _memoryCache.Set(sessionId, session, TimeSpan.FromHours(1));
    }

    private SessionData GetSession(HttpContext context)
    {
        string sessionId = CalculateSessionId(context);
        if (_memoryCache.TryGetValue(sessionId, out SessionData? session)
            && session != null)
        {
            return session;
        }
        session = new SessionData();
        _memoryCache.Set(sessionId, session, TimeSpan.FromHours(1));
        return session;
    }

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
}
