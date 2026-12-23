namespace EngineerCalc;

internal sealed class FrontendRouteHandler : RouteHandler
{
    public override void Map(WebApplication webApplication)
    {
        webApplication.MapGet("/", async (HttpContext context) =>
        {
            await SendEmbedded(context, "EngineerCalc.EmbeddedFiles.index.html", context.RequestAborted);
        });

        webApplication.MapGet("/pico.violet.min.css", async (HttpContext context) =>
        {
            await SendEmbedded(context, "EngineerCalc.EmbeddedFiles.pico.violet.min.css", context.RequestAborted);
        });

        webApplication.MapGet("/style.css", async (HttpContext context) =>
        {
            await SendEmbedded(context, "EngineerCalc.EmbeddedFiles.style.css", context.RequestAborted);
        });
        webApplication.MapGet("/script.js", async (HttpContext context) =>
        {
            await SendEmbedded(context, "EngineerCalc.EmbeddedFiles.script.js", context.RequestAborted);
        });
    }
}
