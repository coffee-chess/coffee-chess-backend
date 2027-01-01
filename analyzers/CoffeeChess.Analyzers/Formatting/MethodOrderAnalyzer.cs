using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace CoffeeChess.Analyzers;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class MethodOrderAnalyzer : RuleAnalyzer
{
    private static readonly DiagnosticDescriptor Rule = Error(
        "CC1015",
        "Place synchronous methods before asynchronous methods of the same access and static category");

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
        var groupsWithAsyncMethods = new HashSet<(Accessibility, bool)>();
        foreach (var declaration in ((TypeDeclarationSyntax)context.Node).Members.OfType<MethodDeclarationSyntax>())
        {
            var method = context.SemanticModel.GetDeclaredSymbol(declaration, context.CancellationToken);
            if (method == null)
            {
                continue;
            }
            var group = (method.DeclaredAccessibility, method.IsStatic);
            if (HasAsynchronousReturnType(method.ReturnType))
            {
                groupsWithAsyncMethods.Add(group);
            }
            else if (groupsWithAsyncMethods.Contains(group))
            {
                context.ReportDiagnostic(Diagnostic.Create(Rule, declaration.Identifier.GetLocation()));
            }
        }
    }

    private static bool HasAsynchronousReturnType(ITypeSymbol type)
    {
        return (type.ContainingNamespace?.ToDisplayString(), type.MetadataName) switch
        {
            ("System.Threading.Tasks", "Task" or "Task`1" or "ValueTask" or "ValueTask`1") => true,
            ("System.Collections.Generic", "IAsyncEnumerable`1") => true,
            _ => false,
        };
    }
}
