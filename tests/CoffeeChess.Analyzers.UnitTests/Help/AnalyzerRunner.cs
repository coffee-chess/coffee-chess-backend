namespace CoffeeChess.Analyzers.UnitTests.Help;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Text;

internal static class AnalyzerRunner
{
    private static readonly MetadataReference[] References =
    [
        MetadataReference.CreateFromFile(typeof(object).Assembly.Location),
        MetadataReference.CreateFromFile(typeof(TestAttribute).Assembly.Location),
        MetadataReference.CreateFromFile(typeof(Assert).Assembly.Location),
        MetadataReference.CreateFromFile(System.Reflection.Assembly.Load("System.Runtime").Location),
        MetadataReference.CreateFromFile(System.Reflection.Assembly.Load("System.Collections").Location),
    ];

    internal static async Task<string> Analyze(DiagnosticAnalyzer analyzer, params string[] sources)
    {
        var trees = sources.Select((source, index) =>
            CSharpSyntaxTree.ParseText(source, path: index == 0 ? TestSource.Name + ".cs" : $"Sample{index}.cs"));
        var compilation = CSharpCompilation.Create(
            analyzer is TestProjectAnalyzer ? "CoffeeChess.Domain.UnitTests" : "CoffeeChess.Domain",
            trees,
            References,
            new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));
        var errors = compilation
            .GetDiagnostics()
            .Where(d => d.Severity == DiagnosticSeverity.Error)
            .ToArray();
        if (errors.Length != 0)
        {
            throw new InvalidOperationException(string.Join(Environment.NewLine, errors.AsEnumerable()));
        }
        var diagnostics = await compilation
            .WithAnalyzers([analyzer], new AnalyzerOptions([new EventVerbs()]))
            .GetAnalyzerDiagnosticsAsync();
        return string.Join(", ", diagnostics.Select(d => d.Severity == DiagnosticSeverity.Error ? d.Id : d.ToString()));
    }

    private sealed class EventVerbs : AdditionalText
    {
        public override string Path => "event-verbs.txt";

        public override SourceText GetText(CancellationToken cancellationToken = default)
        {
            return SourceText.From("Accepted\nChanged");
        }
    }
}
