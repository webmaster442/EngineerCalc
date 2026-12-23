using DynamicEvaluator;
using DynamicEvaluator.Commands;

namespace EngineerCalc;

internal sealed class LogicRouteHanlder : RouteHandler
{
    private readonly CommandRunner _runner;
    private readonly ExpressionFactory _expressionFactory;

    public LogicRouteHanlder(CommandRunner runner, ExpressionFactory expressionFactory)
    {
        _runner = runner;
        _expressionFactory = expressionFactory;
    }

    public override void Map(WebApplication webApplication)
    {
        webApplication.MapPost("/execute", async (HttpContext context) => await Execute(context));
    }

    private async Task Execute(HttpContext context)
    {
        string input = await new StreamReader(context.Request.Body).ReadToEndAsync();

        context.Response.ContentType = "text/html; charset=utf-8";
        HtmlRenderer renderer = new(context.Response);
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
                    await renderer.ErrorAssync(error.Message);
                }
            }
            else
            {
                // Expression evaluation logic here
                IExpression expression = _expressionFactory.Create(input);
                var calculation = expression.Evaluate(new());

                await renderer.ResultAsync(expression, calculation);

            }
        }
        catch (Exception ex)
        {
            await renderer.ErrorAssync($"An unexpected error occurred: {ex.Message}");
        }
    }
}
