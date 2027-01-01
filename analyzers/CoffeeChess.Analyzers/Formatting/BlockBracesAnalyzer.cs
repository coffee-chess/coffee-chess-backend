using System;
using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace CoffeeChess.Analyzers;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class BlockBracesAnalyzer : RuleAnalyzer
{
    private static readonly DiagnosticDescriptor Rule = Error("CC1008", "Place block braces on separate lines");

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => ImmutableArray.Create(Rule);

    protected override void Register(AnalysisContext context)
    {
        context.RegisterSyntaxNodeAction(
            Check,
            SyntaxKind.Block,
            SyntaxKind.ClassDeclaration,
            SyntaxKind.StructDeclaration,
            SyntaxKind.RecordDeclaration,
            SyntaxKind.RecordStructDeclaration,
            SyntaxKind.InterfaceDeclaration,
            SyntaxKind.EnumDeclaration,
            SyntaxKind.SwitchStatement);
    }

    private static void Check(SyntaxNodeAnalysisContext context)
    {
        var layout = new Layout(context, Rule);
        var (open, close) = context.Node switch
        {
            BlockSyntax block => (block.OpenBraceToken, block.CloseBraceToken),
            BaseTypeDeclarationSyntax type => (type.OpenBraceToken, type.CloseBraceToken),
            SwitchStatementSyntax statement => (statement.OpenBraceToken, statement.CloseBraceToken),
            _ => default,
        };
        if (open.RawKind == 0)
        {
            return;
        }
        if (open.IsMissing || close.IsMissing)
        {
            return;
        }
        var previous = open.GetPreviousToken();
        if (previous.RawKind != 0 && layout.Line(previous.Span.End).Start == layout.Line(open.SpanStart).Start)
        {
            layout.Gap(open, "\n");
        }
        if (layout.Line(open.SpanStart).Start == layout.Line(open.GetNextToken().SpanStart).Start)
        {
            layout.Gap(open.GetNextToken(), "\n");
        }
        if (layout.Line(close.GetPreviousToken().Span.End).Start == layout.Line(close.SpanStart).Start)
        {
            layout.Gap(close, "\n");
        }
    }
}
