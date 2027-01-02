using CoffeeChess.Analyzers.UnitTests.Help;
using Runner = CoffeeChess.Analyzers.UnitTests.Help.AnalyzerRunner;

namespace CoffeeChess.Analyzers.UnitTests.Testing.AnalyzerRunner;

public sealed class Analyze_WhenCheckingSectionMarkers_RequiresOrderedSections
{
    [Test]
    [Arguments("// When", "")]
    [Arguments("// Then", "CC2007")]
    [Arguments("", "CC2007")]
    [Arguments("// When\n        // extra", "CC2007")]
    [DisplayName("section markers occur exactly once in order")]
    public async Task Check(string source, string expected)
    {
        // Given
        var analyzer = new TestSectionsAnalyzer();
        var code = TestSource
            .Create()
            .Replace("// When", source);
        // When
        var diagnostics = await Runner.Analyze(analyzer, code, TestSource.Counter);
        // Then
        await Assert
            .That(diagnostics)
            .IsEqualTo(expected);
    }
}
