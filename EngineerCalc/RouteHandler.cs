namespace EngineerCalc;

internal abstract class RouteHandler
{
    public abstract void Map(WebApplication webApplication);

    protected static async Task SendEmbedded(HttpContext context, string resourceName, CancellationToken cancellationToken)
    {
        var assembly = typeof(RouteHandler).Assembly;
        using var stream = assembly.GetManifestResourceStream(resourceName);
        if (stream != null)
        {
            context.Response.ContentType = GetContentType(resourceName);
            await stream.CopyToAsync(context.Response.Body, cancellationToken);
        }
        else
        {
            context.Response.StatusCode = 404;
            context.Response.ContentType = "text/plain";
            await context.Response.WriteAsync($"Resource '{resourceName}' not found.", cancellationToken);
        }
    }

    private static string GetContentType(string resourceName)
    {
        var extension = Path.GetExtension(resourceName).ToLowerInvariant();
        return extension switch
        {
            ".html" => "text/html",
            ".css" => "text/css",
            ".js" => "application/javascript",
            ".json" => "application/json",
            ".png" => "image/png",
            ".jpg" or ".jpeg" => "image/jpeg",
            ".gif" => "image/gif",
            _ => "application/octet-stream",
        };
    }
}
