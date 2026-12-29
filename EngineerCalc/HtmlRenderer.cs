using System.Xml;

using CSharpMath.VectSharp;

using DynamicEvaluator.Commands;

using VectSharp;
using VectSharp.SVG;

namespace EngineerCalc;

internal sealed class HtmlRenderer : IRenderer
{
    private readonly HttpResponse _response;
    private readonly HtmlBuilder _htmlBuilder;

    public HtmlRenderer(HttpResponse response)
    {
        _response = response;
        _htmlBuilder = new HtmlBuilder(1024);
    }

    private async Task TransmitAsync(string html)
    {
        await _response.WriteAsync(html);
        await _response.Body.FlushAsync();
    }

    private static string RenderLatexToSvg(string latex)
    {
        var painter = new MathPainter
        {
            LaTeX = latex,
        };
        Page page = painter.DrawToPage();
        XmlDocument svg = page.SaveAsSVG();

        return svg.OuterXml;
    }

    public async Task ErrorAsync(string message)
    {
        string html = _htmlBuilder
            .Clear()
            .Paragraph("error", message)
            .ToString();

        await TransmitAsync(html);
    }

    public async Task ErrorAsync(string header, string message)
    {
        string html = _htmlBuilder
            .Clear()
            .Details("lastResult",
                    summary => summary.Paragraph("expression", header),
                    content => content.Paragraph("error", message),
                    true)
            .ToString();

        await TransmitAsync(html);
    }

    public Task RenderLatexAsync(string latex)
    {
        string html = _htmlBuilder
            .Clear()
            .Paragraph("expression", RenderLatexToSvg(latex), encode: false)
            .ToString();

        return TransmitAsync(html); 
    }

    public async Task ResultAsync(string latex, DynamicEvaluator.TypeSystem.Result calculation)
    {
        string html = _htmlBuilder
            .Clear()
            .Details("lastResult",
                    summary => summary.Paragraph("expression", RenderLatexToSvg(latex), encode: false),
                     content => content.Paragraph("result", calculation.ToString()),
                     true)
            .ToString();

        await TransmitAsync(html);
    }

    public async Task ResultAsync(string latex, string errorMessage)
    {
        string html = _htmlBuilder
            .Clear()
            .Details("lastResult",
                    summary => summary.Paragraph("expression", RenderLatexToSvg(latex), encode: false),
                    content => content.Paragraph("error", errorMessage),
                    true)
            .ToString();

        await TransmitAsync(html);
    }

    public async Task BeginCommandAsync(string command)
    {
        string html = _htmlBuilder
            .Clear()
            .BeginDetails("lastResult", command, true)
            .ToString();

        await TransmitAsync(html);
    }

    public async Task EndCommandAsync()
    {
        string html = _htmlBuilder
            .Clear()
            .EndDetails()
            .ToString();

        await TransmitAsync(html);
    }

    public async Task WriteLineAsync(string message, Color c = Color.Black)
    {
        string html = _htmlBuilder
            .Clear()
            .Paragraph(message, c)
            .ToString();

        await TransmitAsync(html);
    }

    public async Task WriteAsync(string message, Color c = Color.Black)
    {
        string html = _htmlBuilder
            .Clear()
            .Span(message, c)
            .ToString();

        await TransmitAsync(html);
    }

    public async Task WriteTableAsync(Table table)
    {
        _htmlBuilder
            .Clear()
            .BeginTable(table.Headers);

        foreach (var row in table.Rows)
        {
            _htmlBuilder.AddTableRow(row);
        }

        string html = _htmlBuilder
            .EndTable()
            .ToString();

        await TransmitAsync(html);
    }

    public async Task RenderFrondendCommand(FrontendCommand frontendCommand)
    {
        static string Map(FrontendCommand command) => command switch
        {
            FrontendCommand.ClearScreen => "clear",
            FrontendCommand.ClearHistory => "clearHistory",
            _ => throw new ArgumentOutOfRangeException(nameof(command), command, null)
        };

        string cmd = Map(frontendCommand);
        await TransmitAsync($"<div class=\"cmd\" data-cmd=\"{cmd}\"/>");
    }
}
