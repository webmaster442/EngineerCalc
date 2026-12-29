namespace DynamicEvaluator.Commands;

public interface IRenderer
{
    Task RenderFrondendCommand(FrontendCommand frontendCommand);
    Task ResultAsync(string latex, DynamicEvaluator.TypeSystem.Result calculation);
    Task ResultAsync(string latex, string errorMessage);
    Task ErrorAsync(string message);
    Task ErrorAsync(string header, string message);
    Task BeginCommandAsync(string command);
    Task EndCommandAsync();
    Task WriteLineAsync(string message, Color c = Color.Black);
    Task WriteAsync(string message, Color c = Color.Black);
    Task WriteTableAsync(Table table);
    Task RenderLatexAsync(string latex);
}
