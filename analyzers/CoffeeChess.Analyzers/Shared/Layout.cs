using System;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Text;

namespace CoffeeChess.Analyzers;

internal sealed class Layout(
    SyntaxNodeAnalysisContext context,
    DiagnosticDescriptor rule)
{
    private readonly SourceText _text = context.Node.SyntaxTree.GetText(context.CancellationToken);

    internal void CheckList<T>(SyntaxNode list, SeparatedSyntaxList<T> items, bool primary = false)
        where T : SyntaxNode
    {
        if (list.ContainsDiagnostics || list.ContainsDirectives)
        {
            return;
        }
        var close = list.GetLastToken();
        if (items.Count > 0)
        {
            var wrap = primary || items.Any(RequiresBreak) || Width(list, items) > Limit();
            var separator = wrap ? Continuation(list.SpanStart) : " ";
            for (var index = 0; index < items.Count; index++)
            {
                Gap(items[index].GetFirstToken(), !wrap && index == 0 ? "" : separator);
                if (index < items.SeparatorCount)
                {
                    Gap(items.GetSeparator(index), "");
                }
            }
        }
        Gap(close, "");
    }

    internal TextLine Line(int position)
    {
        return _text.Lines.GetLineFromPosition(position);
    }

    internal string Continuation(int position)
    {
        var line = Line(position);
        var start = line.Start;
        while (start < line.End && _text[start] == ' ')
        {
            start++;
        }
        return "\n" + new string(' ', start - line.Start + 4);
    }

    internal void Gap(SyntaxToken token, string expected)
    {
        var previous = token.GetPreviousToken();
        if (previous.RawKind == 0 || token.IsMissing || previous.Span.End > token.SpanStart)
        {
            return;
        }
        var span = TextSpan.FromBounds(previous.Span.End, token.SpanStart);
        var gap = _text.ToString(span);
        if (gap != expected && string.IsNullOrWhiteSpace(gap))
        {
            context.ReportDiagnostic(Diagnostic.Create(rule, Location.Create(context.Node.SyntaxTree, span)));
        }
    }

    private int Limit()
    {
        var options = context.Options.AnalyzerConfigOptionsProvider.GetOptions(context.Node.SyntaxTree);
        return options.TryGetValue("max_line_length", out var value) && int.TryParse(value, out var width) ? width : 140;
    }

    private bool RequiresBreak(SyntaxNode item)
    {
        if (Line(item.SpanStart).Start != Line(item.Span.End).Start)
        {
            return true;
        }
        return item
            .DescendantNodesAndSelf()
            .OfType<InvocationExpressionSyntax>()
            .Any(
                call =>
            call.Expression is MemberAccessExpressionSyntax
            {
                Expression: InvocationExpressionSyntax { Expression: MemberAccessExpressionSyntax },
            });
    }

    private int Width<T>(SyntaxNode list, SeparatedSyntaxList<T> items)
        where T : SyntaxNode
    {
        var width = list.SpanStart - Line(list.SpanStart).Start + 2 + items.Sum(item => item.Span.Length) + (items.Count - 1) * 2;
        var end = list.Span.End;
        var lineEnd = Line(end).End;
        foreach (var parent in list
            .Ancestors()
            .OfType<ArgumentListSyntax>())
        {
            if (Line(parent.SpanStart).Start == Line(parent.Span.End).Start)
            {
                continue;
            }
            var item = parent.Arguments.FirstOrDefault(a => a.Span.Contains(list.Span));
            if (item != null && item.Span.End <= lineEnd)
            {
                var last = parent.Arguments.Last() == item;
                lineEnd = Math.Min(lineEnd, last ? parent.Span.End : item.Span.End + 1);
            }
        }
        return width + lineEnd - end;
    }
}
