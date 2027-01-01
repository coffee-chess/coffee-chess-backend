using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace CoffeeChess.Analyzers;

internal sealed class TestSections(
    StatementSyntax[] when,
    StatementSyntax[] then)
{
    internal StatementSyntax[] When { get; } = when;

    internal StatementSyntax[] Then { get; } = then;

    internal InvocationExpressionSyntax? Assertion => Then.Length == 1 &&
        Then[0] is ExpressionStatementSyntax { Expression: AwaitExpressionSyntax { Expression: InvocationExpressionSyntax call } } ? call : null;

    internal static TestSections? Parse(BlockSyntax body)
    {
        var markers = body.SyntaxTree
            .GetRoot()
            .DescendantTrivia()
            .Where(IsComment)
            .ToArray();
        if (!markers
            .Select(m => m.ToString())
            .SequenceEqual(new[] { "// Given", "// When", "// Then" }))
        {
            return null;
        }
        var text = body.SyntaxTree.GetText();
        foreach (var marker in markers)
        {
            var line = text.Lines.GetLineFromPosition(marker.SpanStart);
            if (!body.Span.Contains(marker.Span) || line
                .ToString()
                .Trim() != marker.ToString() ||
                body.Statements.Any(s => s.Span.Contains(marker.Span)))
            {
                return null;
            }
        }
        if (body.Statements.Any(s => s.SpanStart < markers[0].SpanStart))
        {
            return null;
        }
        return new TestSections(
            body.Statements
                .Where(s => s.SpanStart > markers[1].SpanStart && s.SpanStart < markers[2].SpanStart)
                .ToArray(),
            body.Statements
                .Where(s => s.SpanStart > markers[2].SpanStart)
                .ToArray());
    }

    private static bool IsComment(SyntaxTrivia trivia)
    {
        return trivia.Kind() is SyntaxKind.SingleLineCommentTrivia or SyntaxKind.MultiLineCommentTrivia
            or SyntaxKind.SingleLineDocumentationCommentTrivia or SyntaxKind.MultiLineDocumentationCommentTrivia;
    }
}
