using DynamicEvaluator;
using DynamicEvaluator.Commands;

using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;

namespace EngineerCalc;

internal sealed class LogicRouteHanlder : RouteHandler
{
    private readonly CommandRunner _runner;
    private readonly ExpressionFactory _expressionFactory;
    private readonly FunctionsPage _functionsPage;
    private readonly IMemoryCache _memoryCache;
    private readonly ILogger<LogicRouteHanlder> _logger;

    public LogicRouteHanlder(CommandRunner runner,
                             ExpressionFactory expressionFactory,
                             IMemoryCache memoryCache,
                             ILoggerFactory loggerFactory)
    {
        _runner = runner;
        _expressionFactory = expressionFactory;
        _memoryCache = memoryCache;
        _logger = loggerFactory.CreateLogger<LogicRouteHanlder>();
        _functionsPage = new FunctionsPage();
    }

    public override void Map(WebApplication webApplication)
    {
        webApplication.MapPost("/execute", async (HttpContext context) => await Execute(context));
        webApplication.MapGet("/prompt", async (HttpContext context) => await Prompt(context));
        webApplication.MapGet("/functions", async (HttpContext context) => await _functionsPage.RenderIndexPage(context));
        webApplication.MapGet("/functions/{functionName}", async (HttpContext context) => await _functionsPage.RenderFunctionPage(context));
    }

    private async Task Prompt(HttpContext context)
    {
        CommandHost host = new CommandHost(context, _memoryCache, _expressionFactory);
        context.Response.ContentType = "text/html; charset=utf-8";
        await context.Response.WriteAsync("<p>");
        await context.Response.WriteAsync(host.Session.ParseMode == ParseMode.Infix ? "Infix mode" : "RPN mode");
        await context.Response.WriteAsync(" &gt;");
        await context.Response.WriteAsync("</p>");
        await context.Response.Body.FlushAsync();
    }

    private async Task Execute(HttpContext context)
    {
        string input = await new StreamReader(context.Request.Body).ReadToEndAsync();

        context.Response.ContentType = "text/html; charset=utf-8";

        CommandHost host = new CommandHost(context, _memoryCache, _expressionFactory);
        
        if (input.StartsWith('.'))
        {
            _logger.LogInformation("Executing command: {Command}, session: {sessionId}", input, host.SessionId);
            await host.Renderer.BeginCommandAsync(input);
            try
            {
                CommandResult result = await _runner.ExecuteAsync(input, host, context.RequestAborted);
                if (result is CommandResult.Success)
                {
                    // Do nothing, the renderer has already written the output
                }
                else if (result is CommandResult.Error error)
                {
                    await host.Renderer.ErrorAsync(error.Message);
                }
            }
            catch (Exception ex)
            {
                await host.Renderer.ErrorAsync($"An unexpected error occurred: {ex.Message}");
                _logger.LogError(ex, "An unexpected error occurred while executing command)");
            }
            finally
            {
                await host.Renderer.EndCommandAsync();
            }
        }
        else
        {
            try
            {
                _logger.LogInformation("Evaluating expression: {Expression}, session: {sessionId}", input, host.SessionId);

                IExpression expression = (host.Session.ParseMode == ParseMode.Infix)
                    ? _expressionFactory.Create(input)
                    : _expressionFactory.CreateFromRpn(input);

                var calculation = expression.Evaluate(host.Session.Variables);

                await host.Renderer.ResultAsync(expression.ToLatex(), calculation);

                host.UpdateSession();
            }
            catch (Exception ex)
            {
                await host.Renderer.ErrorAsync($"An unexpected error occurred: {ex.Message}");
                _logger.LogError(ex, "An unexpected error occurred while executing the command or evaluating the expression.");
            }
        }
    }
}
