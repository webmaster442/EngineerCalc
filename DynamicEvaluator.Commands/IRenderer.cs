namespace DynamicEvaluator.Commands;

public interface IRenderer
{
    Task ClearAsync();
    Task ResultAsync(string latex, DynamicEvaluator.TypeSystem.Result calculation);
    Task ResultAsync(string latex, string errorMessage);
    Task ErrorAsync(string message);
    Task ErrorAsync(string header, string message);
}
