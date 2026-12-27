namespace DynamicEvaluator.Commands;

public interface ICommandHost
{
    string SessionId { get; }
    SessionData Session { get; }
    IRenderer Renderer { get; }
    Version Version { get; }
    void UpdateSession();
    IExpression Parse(string expression);
}
