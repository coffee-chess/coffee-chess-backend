using System;
using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;
using static CoffeeChess.Analyzers.ConventionsAnalyzer;

namespace CoffeeChess.Analyzers;

internal sealed class Layout(SyntaxNode root, int limit, Action<DiagnosticDescriptor, TextSpan, string> report)
{
    private static readonly DiagnosticDescriptor Arguments = Rule("CC1001", "Wrap arguments according to max_line_length");
    private static readonly DiagnosticDescriptor Parameters = Rule("CC1002", "Wrap parameters according to max_line_length");
    private static readonly DiagnosticDescriptor Chain = Rule("CC1003", "Place each chained call on a separate line");
    private static readonly DiagnosticDescriptor Primary = Rule("CC1004", "Put primary constructor parameters on separate lines and keep the base list after the closing parenthesis");
    private static readonly DiagnosticDescriptor Formatting = Rule("CC1007", "Use LF, four-space indentation and one blank line between members");

    internal static readonly ImmutableArray<DiagnosticDescriptor> Rules =
        ImmutableArray.Create(Arguments, Parameters, Chain, Primary, Formatting);

    private readonly SourceText text = root.SyntaxTree.GetText();

    internal void Check()
    {
        foreach (var node in root.DescendantNodes())
        {
            switch (node)
            {
                case BlockSyntax block:
                    CheckBraces(block.OpenBraceToken, block.CloseBraceToken);
                    break;
                case BaseTypeDeclarationSyntax typeBlock when !typeBlock.OpenBraceToken.IsKind(SyntaxKind.None):
                    CheckBraces(typeBlock.OpenBraceToken, typeBlock.CloseBraceToken);
                    if (typeBlock is TypeDeclarationSyntax declaration)
                    {
                        foreach (var member in declaration.Members.Skip(1))
                        {
                            Gap(member.GetFirstToken(), "\n" + Continuation(declaration.SpanStart), Formatting);
                        }
                    }
                    break;
                case SwitchStatementSyntax statement:
                    CheckBraces(statement.OpenBraceToken, statement.CloseBraceToken);
                    break;
                case ArgumentListSyntax args when args.Parent is InvocationExpressionSyntax or BaseObjectCreationExpressionSyntax:
                    CheckList(args, args.Arguments, Arguments);
                    break;
                case ParameterListSyntax parameters when parameters.Parent is TypeDeclarationSyntax type:
                    CheckList(parameters, parameters.Parameters, Primary);
                    if (type.BaseList != null)
                        Gap(type.BaseList.ColonToken, " ", Primary);
                    break;
                case ParameterListSyntax parameters when parameters.Parent is BaseMethodDeclarationSyntax or LocalFunctionStatementSyntax:
                    CheckList(parameters, parameters.Parameters, Parameters);
                    break;
                case TypeParameterConstraintClauseSyntax constraint:
                    Gap(constraint.WhereKeyword, Continuation(constraint.Parent!.SpanStart), Formatting);
                    break;
                case InvocationExpressionSyntax call when call.Expression is MemberAccessExpressionSyntax access:
                    CheckChain(call, access);
                    break;
                case AccessorListSyntax list when list.Accessors.All(a => a.Body == null && a.ExpressionBody == null):
                    Gap(list.OpenBraceToken, " ", Formatting);
                    foreach (var item in list.Accessors) Gap(item.GetFirstToken(), " ", Formatting);
                    Gap(list.CloseBraceToken, " ", Formatting);
                    break;
            }
        }

        foreach (var trivia in root.DescendantTrivia())
        {
            if (trivia.IsKind(SyntaxKind.EndOfLineTrivia) && trivia.ToString() != "\n")
                report(Formatting, trivia.Span, "\n");
            if (trivia.IsKind(SyntaxKind.WhitespaceTrivia) && trivia.ToString().Contains('\t'))
                report(Formatting, trivia.Span, trivia.ToString().Replace("\t", "    "));
        }
    }

    private void CheckBraces(SyntaxToken open, SyntaxToken close)
    {
        if (open.IsMissing || close.IsMissing) return;
        var previous = open.GetPreviousToken();
        if (previous.RawKind != 0 && Line(previous.Span.End).Start == Line(open.SpanStart).Start)
            Gap(open, "\n", Formatting);
        if (Line(open.SpanStart).Start == Line(open.GetNextToken().SpanStart).Start)
            Gap(open.GetNextToken(), "\n", Formatting);
        if (Line(close.GetPreviousToken().Span.End).Start == Line(close.SpanStart).Start)
            Gap(close, "\n", Formatting);
    }

    private void CheckChain(InvocationExpressionSyntax call, MemberAccessExpressionSyntax access)
    {
        if (call.Parent is MemberAccessExpressionSyntax { Parent: InvocationExpressionSyntax }) return;
        var chained = access.Expression is InvocationExpressionSyntax { Expression: MemberAccessExpressionSyntax };
        var separator = chained ? Continuation(call.SpanStart) : "";
        while (true)
        {
            Gap(access.OperatorToken, separator, Chain);
            if (access.Expression is not InvocationExpressionSyntax { Expression: MemberAccessExpressionSyntax previous }) break;
            access = previous;
        }
    }

    private void CheckList<T>(SyntaxNode list, SeparatedSyntaxList<T> items, DiagnosticDescriptor rule) where T : SyntaxNode
    {
        if (list.ContainsDiagnostics || list.ContainsDirectives) return;
        var close = list.GetLastToken();
        if (items.Count > 0)
        {
            var wrap = rule == Primary || items.Any(RequiresBreak) || Width(list, items) > limit;
            var separator = wrap ? Continuation(list.SpanStart) : " ";
            for (var index = 0; index < items.Count; index++)
            {
                Gap(items[index].GetFirstToken(), !wrap && index == 0 ? "" : separator, rule);
                if (index < items.SeparatorCount) Gap(items.GetSeparator(index), "", rule);
            }
        }

        Gap(close, "", rule);
    }

    private bool RequiresBreak(SyntaxNode item)
    {
        if (Line(item.SpanStart).Start != Line(item.Span.End).Start) return true;
        return item.DescendantNodesAndSelf().OfType<InvocationExpressionSyntax>().Any(call =>
            call.Expression is MemberAccessExpressionSyntax
            {
                Expression: InvocationExpressionSyntax { Expression: MemberAccessExpressionSyntax }
            });
    }

    private int Width<T>(SyntaxNode list, SeparatedSyntaxList<T> items) where T : SyntaxNode
    {
        var width = list.SpanStart - Line(list.SpanStart).Start + 2 + items.Sum(item => item.Span.Length) + (items.Count - 1) * 2;
        var end = list.Span.End;
        var lineEnd = Line(end).End;
        foreach (var parent in list.Ancestors().OfType<ArgumentListSyntax>())
        {
            if (Line(parent.SpanStart).Start == Line(parent.Span.End).Start) continue;
            var item = parent.Arguments.FirstOrDefault(a => a.Span.Contains(list.Span));
            if (item != null && item.Span.End <= lineEnd)
            {
                var last = parent.Arguments.Last() == item;
                lineEnd = Math.Min(lineEnd, last ? parent.Span.End : item.Span.End + 1);
            }
        }

        return width + lineEnd - end;
    }

    private TextLine Line(int position) => text.Lines.GetLineFromPosition(position);

    private string Continuation(int position)
    {
        var line = Line(position);
        var start = line.Start;
        while (start < line.End && text[start] == ' ') start++;
        return "\n" + new string(' ', start - line.Start + 4);
    }

    private void Gap(SyntaxToken token, string expected, DiagnosticDescriptor rule)
    {
        var previous = token.GetPreviousToken();
        if (previous.RawKind == 0 || token.IsMissing || previous.Span.End > token.SpanStart) return;
        var span = TextSpan.FromBounds(previous.Span.End, token.SpanStart);
        var gap = text.ToString(span);
        if (gap != expected && string.IsNullOrWhiteSpace(gap)) report(rule, span, expected);
    }
}
