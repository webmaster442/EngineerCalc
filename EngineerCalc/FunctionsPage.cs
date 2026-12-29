using System.Net;
using System.Web;

using DynamicEvaluator.Documentation;

namespace EngineerCalc;

internal sealed class FunctionsPage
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

    public FunctionsPage(ILogger logger)
    {
        _documentation = new DocumentationProvider();
        _renderer = new(new Fomatter(), _documentation);
        _logger = logger;
    }

    public async Task RenderIndexPage(HttpContext context)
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
}

