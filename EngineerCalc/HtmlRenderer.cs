using DynamicEvaluator;
using DynamicEvaluator.Commands;

using CSharpMath.VectSharp;

using VectSharp;
using VectSharp.SVG;

using System.Xml;

namespace EngineerCalc;

internal sealed class HtmlRenderer : IRenderer
{
    private readonly HttpResponse _response;

    public HtmlRenderer(HttpResponse response)
    {
        _response = response;
    }

    public async Task ClearAsync()
    {
        await _response.WriteAsync("<div class=\"cmd\" data-cmd=\"clear\"/>");
        await _response.Body.FlushAsync();
    }

    internal async Task ErrorAssync(string message)
    {
        await _response.WriteAsync($"<p class=\"error\">{message}</p>");
        await _response.Body.FlushAsync();
    }

    internal async Task ResultAsync(IExpression expression, DynamicEvaluator.TypeSystem.Result calculation)
    {
        var painter = new MathPainter
        {
            LaTeX = expression.ToLatex()
        };
        Page page = painter.DrawToPage();
        XmlDocument svg = page.SaveAsSVG();

        var svgText = svg.OuterXml;

        await _response.WriteAsync($"<p class=\"expression\">{svg.OuterXml}</p>");
        await _response.WriteAsync($"<p class=\"result\">{calculation}</p>");
        await _response.Body.FlushAsync();
    }
}
