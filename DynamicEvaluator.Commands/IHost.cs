namespace DynamicEvaluator.Commands;

public interface ICommandHost
{
    string SessionId { get; }
    SessionData Session { get; }
    IRenderer Renderer { get; }
    void UpdateSession();
}
