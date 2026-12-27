namespace DynamicEvaluator.Commands;

public interface IRenderer
{
    Task ClearAsync();
    Task ResultAsync(string latex, DynamicEvaluator.TypeSystem.Result calculation);
    Task ResultAsync(string latex, string errorMessage);
    Task ErrorAsync(string message);
    Task ErrorAsync(string header, string message);
    Task BeginCommandAsync(string command);
    Task EndCommandAsync();
    Task WriteLineAsync(string message, Color c = Color.Black);
    Task WriteAsync(string message, Color c = Color.Black);
}


public enum Color
{
    Black,
    DarkBlue,
    DarkGreen,
    DarkCyan,
    DarkRed,
    DarkMagenta,
    DarkYellow,
    Gray,
    DarkGray,
    Blue,
    Green,
    Cyan,
    Red,
    Magenta,
    Yellow,
    White
}
