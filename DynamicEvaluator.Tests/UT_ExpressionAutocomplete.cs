namespace DynamicEvaluator.Tests;

[TestFixture]
public class UT_ExpressionAutocomplete
{
    private readonly ExpressionAutocomplete _sut = new();

    [Test]
    public void EnsureThat_GetSuggestions_Infix_ReturnsMatchingVariablesAndFunctions()
    {
        var variables = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "sideLength",
            "width",
        };

        string[] suggestions = _sut.GetSuggestions("side + si", 9, isRpn: false, variables).ToArray();

        using(Assert.EnterMultipleScope())
        {
            Assert.That(suggestions, Does.Contain("sideLength"));
            Assert.That(suggestions, Does.Contain("Sin"));
            Assert.That(suggestions, Does.Not.Contain("width"));
        }
    }

    [Test]
    public void EnsureThat_GetSuggestions_Infix_UsesTextBeforeCursorAsPrefix()
    {
        var variables = new HashSet<string> { "width", "height" };

        var suggestions = _sut.GetSuggestions("widXYZ", 3, isRpn: false, variables).ToArray();

        Assert.That(suggestions, Is.EqualTo(new[] { "width" }));
    }

    [Test]
    public void EnsureThat_GetSuggestions_Infix_MatchesWithoutCaseSensitivity()
    {
        var variables = new HashSet<string> { "SideLength" };

        var suggestions = _sut.GetSuggestions("SIDE", 4, isRpn: false, variables).ToArray();

        Assert.That(suggestions, Is.EqualTo(["SideLength"]));
    }

    [Test]
    public void EnsureThat_GetSuggestions_Rpn_ReturnsMatchingVariablesAndFunctions()
    {
        var variables = new HashSet<string> { "sideLength", "width" };

        var suggestions = _sut.GetSuggestions("2 side si", 9, isRpn: true, variables).ToArray();

        using (Assert.EnterMultipleScope())
        {
            Assert.That(suggestions, Does.Contain("sideLength"));
            Assert.That(suggestions, Does.Contain("Sin"));
            Assert.That(suggestions, Does.Not.Contain("width"));
        }
    }

    [Test]
    public void EnsureThat_GetSuggestions_Rpn_DoesNotSuggestWithinNonIdentifierToken()
    {
        var variables = new HashSet<string> { "width" };

        var suggestions = _sut.GetSuggestions("\"wi dth\"", 4, isRpn: true, variables);

        Assert.That(suggestions, Is.Empty);
    }
}
