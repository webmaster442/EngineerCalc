using System.Net;
using System.Web;

using DynamicEvaluator.Commands;
using DynamicEvaluator.Documentation;

using ExCSS;

namespace EngineerCalc;

internal sealed class HelpPages
{
    internal class Fomatter : IDocumentFormatter
    {
        public string FormatDescription(string description)
            => $"<p>{HttpUtility.HtmlEncode(description)}</p>";

        public string FormatExample(string example)
            => $"<code>{HttpUtility.HtmlEncode(example)}</code>";

        public string FormatName(string name)
            => $"<h2>{HttpUtility.HtmlEncode(name)}</h2><hr>";
        public string FormatSectionTitle(string title)
            => $"<h3>{HttpUtility.HtmlEncode(title)}</h3><hr>";

        public string FormatSummary(string summary)
            => $"<p>{HttpUtility.HtmlEncode(summary)}</p>";

        public string FormatTypes(string[] types)
            => $"<p>Supported types: {string.Join(", ", types.Select(HttpUtility.HtmlEncode))}</p>";
    }

    private readonly DocumentationProvider _documentation;
    private readonly DocumentationRenderer _renderer;
    private readonly ILogger _logger;
    private readonly Dictionary<string, CommandInfo> _commandInfos;

    public HelpPages(ILogger logger, IEnumerable<(string, CommandInfo)> commandInfos)
    {
        _documentation = new DocumentationProvider();
        _renderer = new(new Fomatter(), _documentation);
        _logger = logger;
        _commandInfos = commandInfos.ToDictionary(x => x.Item1, x => x.Item2);
    }

    public async Task RenderCommandsIndexPage(HttpContext context)
    {
        _logger.LogInformation("Rendering commands index page");

        var tableRows = _commandInfos.OrderBy(x => x.Key).Select(x => new string[]
        {
            $"<a href=\"/commands/{WebUtility.UrlEncode(x.Key)}\" target=\"_blank\">{WebUtility.HtmlEncode(x.Key)}</a>",
            WebUtility.HtmlEncode(x.Value.Description)
        });

        HtmlBuilder html = new(2048);
        html
            .BeginPage("Commands")
            .H1("Commands")
            .BeginTable("Command name", "Description");

        foreach (var row in tableRows)
        {
            html.AddTableRow(row, false);
        }

        html
             .EndTable()
             .EndPage();

        context.Response.ContentType = "text/html; charset=utf-8";

        await context.Response.WriteAsync(html.ToString(), context.RequestAborted);
        await context.Response.Body.FlushAsync();
    }

    public async Task RenderFunctionsIndexPage(HttpContext context)
    {
        _logger.LogInformation("Rendering functions index page");
        var tableRows = _documentation.OrderBy(x => x.Name).Select(x => new string[]
        {
            $"<a href=\"/functions/{WebUtility.UrlEncode(x.Name)}\" target=\"_blank\">{WebUtility.HtmlEncode(x.Name)}</a>",
            WebUtility.HtmlEncode(x.Summary)
        });

        HtmlBuilder html = new(2048);
        html
            .BeginPage("Functions")
            .H1("Functions")
            .BeginTable("Function name", "Description");

        foreach (var row in tableRows)
        {
            html.AddTableRow(row, false);
        }

        html
             .EndTable()
             .EndPage();

        context.Response.ContentType = "text/html; charset=utf-8";

        await context.Response.WriteAsync(html.ToString(), context.RequestAborted);
        await context.Response.Body.FlushAsync();
    }

    public async Task RenderFunctionPage(HttpContext context)
    {
        string functionName = context.Request.RouteValues["functionName"]?.ToString() ?? string.Empty;

        if (!_documentation.IsDocumented(functionName))
        {
            await Serve404(context);
            return;
        }


        _logger.LogInformation("Rendering function page: {FunctionName}", functionName);
        HtmlBuilder html = new(2048);

        html
            .BeginPage(functionName)
            .Raw(_renderer.GetDocumentation(functionName))
            .EndPage();

        context.Response.ContentType = "text/html; charset=utf-8";
        await context.Response.WriteAsync(html.ToString(), context.RequestAborted);
        await context.Response.Body.FlushAsync();
    }

    public async Task RenderCommandsPage(HttpContext context)
    {
        string commandName = context.Request.RouteValues["commandName"]?.ToString() ?? string.Empty;
        _logger.LogInformation("Rendering command page: {CommandName}", commandName);

        HtmlBuilder html = new(2048);

        html
            .BeginPage(commandName);

        if (!_commandInfos.TryGetValue(commandName, out CommandInfo? commandInfo))
        {
            await Serve404(context);
            return;
        }

        html
            .H1(commandName)
            .Paragraph(commandInfo.Description, DynamicEvaluator.Commands.Color.Black)
            .H2("Arguments");

        if (commandInfo.Arguments.Length == 0)
        {
            html.Paragraph("This command does not take any arguments.", DynamicEvaluator.Commands.Color.DarkGray);

        }
        else
        {
            html.BeginTable("Argument name", "Description");
            foreach (var argument in commandInfo.Arguments)
            {
                html.AddTableRow(new string[]
                {
                    WebUtility.HtmlEncode(argument.Name),
                    WebUtility.HtmlEncode(argument.Description),
                }, false);
            }
            html.EndTable();
        }

        html.EndPage();
        context.Response.ContentType = "text/html; charset=utf-8";
        await context.Response.WriteAsync(html.ToString(), context.RequestAborted);
        await context.Response.Body.FlushAsync();
    }

    private static async Task Serve404(HttpContext context)
    {
        context.Response.StatusCode = 404;
        await context.Response.WriteAsync("404 Not Found", context.RequestAborted);
    }
}

