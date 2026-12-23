using DynamicEvaluator;
using DynamicEvaluator.Commands;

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
        await _response.WriteAsync($"<p class=\"expression\">{expression.ToLatex()}</p>");
        await _response.WriteAsync($"<p class=\"result\">{calculation}</p>");
        await _response.Body.FlushAsync();
    }
}
