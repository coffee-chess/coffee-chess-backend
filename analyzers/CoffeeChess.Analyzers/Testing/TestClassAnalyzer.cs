using System.IO;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace CoffeeChess.Analyzers;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class TestClassAnalyzer() : TestRuleAnalyzer(Error(
    "CC2001",
    "Keep one public sealed test class per file, matching the file name and containing only Check"))
{
    private protected override System.Action<UnitTest> CreateCheck()
    {
        return Check;
    }

    private void Check(UnitTest test)
    {
        var type = test.Type;
        if (type is not ClassDeclarationSyntax { ParameterList: null, TypeParameterList: null } ||
            !type.Modifiers.Any(SyntaxKind.PublicKeyword) || !type.Modifiers.Any(SyntaxKind.SealedKeyword) ||
            type.Modifiers.Any(SyntaxKind.PartialKeyword) || type.Members.Count != 1 ||
            Path.GetFileNameWithoutExtension(type.SyntaxTree.FilePath) != type.Identifier.ValueText ||
            type.SyntaxTree
                .GetRoot(test.Context.CancellationToken)
                .DescendantNodes()
                .OfType<BaseTypeDeclarationSyntax>()
                .Count() != 1)
        {
            Report(test);
        }
    }
}
