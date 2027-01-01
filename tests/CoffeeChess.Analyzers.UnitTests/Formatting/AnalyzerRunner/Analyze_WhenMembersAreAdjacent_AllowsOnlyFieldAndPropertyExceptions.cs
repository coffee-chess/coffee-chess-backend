namespace CoffeeChess.Analyzers.UnitTests.Formatting.AnalyzerRunner;

using CoffeeChess.Analyzers.UnitTests.Support;

public sealed class Analyze_WhenMembersAreAdjacent_AllowsOnlyFieldAndPropertyExceptions
{
    [Test]
    [Arguments("class C {\n    int a;\n    int b;\n}", "")]
    [Arguments("class C {\n    void A() {}\n\n    void B() {}\n}", "")]
    [Arguments("class C {\n    void A() {}\n    void B() {}\n}", "CC1007")]
    [DisplayName("methods require a blank line while adjacent fields may omit it")]
    public async Task Check(string source, string expected)
    {
        // Given
        var analyzer = new MemberSpacingAnalyzer();
        // When
        var diagnostics = await AnalyzerRunner.Analyze(analyzer, source);
        // Then
        await Assert
            .That(diagnostics)
            .IsEqualTo(expected);
    }
}
