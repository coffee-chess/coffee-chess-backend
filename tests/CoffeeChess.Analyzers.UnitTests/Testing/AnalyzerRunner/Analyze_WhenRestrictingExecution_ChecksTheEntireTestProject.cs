namespace CoffeeChess.Analyzers.UnitTests.Testing.AnalyzerRunner;

using CoffeeChess.Analyzers.UnitTests.Help;

public sealed class Analyze_WhenRestrictingExecution_ChecksTheEntireTestProject
{
    [Test]
    [Arguments("[TUnit.Core.Explicit] class Tests { }", "CC2004")]
    [Arguments("[TUnit.Core.Skip(\"reason\")] class Tests { }", "CC2004")]
    [Arguments("[assembly: TUnit.Core.Skip(\"reason\")]", "CC2004")]
    [Arguments("class CustomAttribute() : TUnit.Core.SkipAttribute(\"reason\");", "CC2004")]
    [Arguments("using S = TUnit.Core.Skip; class Helper { void Run() => S.Test(\"reason\"); }", "CC2004")]
    [Arguments("using static TUnit.Core.Skip; class Helper { void Run() => When(true, \"reason\"); }", "CC2004")]
    [Arguments("class Helper { void Run() => TUnit.Core.Skip.Unless(false, \"reason\"); }", "CC2004")]
    [Arguments("class Skip { static void Test() { } void Run() => Skip.Test(); }", "")]
    [Arguments("class ExplicitAttribute : System.Attribute { } [Explicit] class Tests { }", "")]
    [DisplayName("only TUnit execution restrictions are rejected across the test project")]
    public async Task Check(string source, string expected)
    {
        // Given
        var analyzer = new TestExecutionAnalyzer();
        // When
        var diagnostics = await AnalyzerRunner.Analyze(analyzer, source);
        // Then
        await Assert
            .That(diagnostics)
            .IsEqualTo(expected);
    }
}
