using System;
using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace CoffeeChess.Analyzers;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class MemberSpacingAnalyzer : RuleAnalyzer
{
    private static readonly DiagnosticDescriptor Rule = Error(
        "CC1007",
        "Separate members with one blank line, optional between fields or between properties");

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => ImmutableArray.Create(Rule);

    protected override void Register(AnalysisContext context)
    {
        context.RegisterSyntaxNodeAction(
            Check,
            SyntaxKind.ClassDeclaration,
            SyntaxKind.StructDeclaration,
            SyntaxKind.RecordDeclaration,
            SyntaxKind.RecordStructDeclaration,
            SyntaxKind.InterfaceDeclaration);
    }

    private static void Check(SyntaxNodeAnalysisContext context)
    {
        var type = (TypeDeclarationSyntax)context.Node;
        var layout = new Layout(context, Rule);
        for (var index = 1; index < type.Members.Count; index++)
        {
            var member = type.Members[index];
            var previous = type.Members[index - 1];
            var optional = member.Kind() == previous.Kind() && member is FieldDeclarationSyntax or PropertyDeclarationSyntax;
            var first = member.GetFirstToken();
            var lines = layout.Line(first.SpanStart).LineNumber - layout.Line(previous.Span.End).LineNumber;
            if (optional && lines == 1)
            {
                continue;
            }
            layout.Gap(first, "\n" + layout.Continuation(type.SpanStart));
        }
    }
}
