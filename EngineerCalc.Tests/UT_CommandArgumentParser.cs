using System.Reflection;

using DynamicEvaluator.Commands;

namespace EngineerCalc.Tests;

[TestFixture]
public class UT_CommandArgumentParser
{
    public sealed class TestSettings : SettingsBase
    {
        public override void Parse(IArgumentParser argumentParser) { }
    }

    private static IArgumentParser CreateParser(IEnumerable<string> tokens)
    {
        Type parserType = typeof(CommandBase<TestSettings>)
            .GetNestedType("ArgumentParser", BindingFlags.NonPublic)!
            .MakeGenericType(typeof(TestSettings));
        return (IArgumentParser)Activator.CreateInstance(parserType, [tokens])!;
    }

    private static IArgumentParser CreateParser(string input)
    {
        return CreateParser(CommandRunner.Tokenize(input));
    }

    [Test]
    public void EnsureThat_SeparatesOptionsAndSwitchesInOnePass()
    {
        int enumerationCount = 0;
        IEnumerable<string> Tokens()
        {
            ++enumerationCount;
            yield return "--verbose";
            yield return "--filter";
            yield return "example";
            yield return "-n";
            yield return "-12";
            yield return "--last";
        }

        IArgumentParser parser = CreateParser(Tokens());

        using (Assert.EnterMultipleScope())
        {
            Assert.That(enumerationCount, Is.EqualTo(1));
            Assert.That(parser.GetSwitch("--VERBOSE"), Is.True);
            Assert.That(parser.GetOption("--FILTER", "missing"), Is.EqualTo("example"));
            Assert.That(parser.GetOption("-N", "missing"), Is.EqualTo("-12"));
            Assert.That(parser.GetSwitch("--last"), Is.True);
            Assert.That(parser.GetSwitch("--filter"), Is.False);
            Assert.That(parser.GetOption("--missing", "fallback"), Is.EqualTo("fallback"));
        }
    }

    [Test]
    public void EnsureThat_LastOccurrenceDeterminesOptionOrSwitch()
    {
        IArgumentParser parser = CreateParser(["--value", "first", "--VALUE", "second", "--flag", "old", "--FLAG"]);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(parser.GetOption("--value", "missing"), Is.EqualTo("second"));
            Assert.That(parser.GetSwitch("--flag"), Is.True);
            Assert.That(parser.GetOption("--flag", "fallback"), Is.EqualTo("fallback"));
        }
    }

    [Test]
    public void EnsureThat_AcceptsEmptyOptionValues()
    {
        IArgumentParser parser = CreateParser(["--value", ""]);
        Assert.That(parser.GetOption("--value", "fallback"), Is.Empty);
    }

    [TestCase("--foo bar baz", "baz")]
    [TestCase("baz --foo", "baz")]
    public void EnsureThat_Arguments_AreCorrectlyFiltered(string input, string expectedArgument)
    {
        IArgumentParser parser = CreateParser(input);

        Assert.That(parser.GetArgument(0), Is.EqualTo(expectedArgument));
    }
}
