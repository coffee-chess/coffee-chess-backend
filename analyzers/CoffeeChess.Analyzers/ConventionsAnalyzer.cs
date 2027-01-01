using System;
using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace CoffeeChess.Analyzers;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class ConventionsAnalyzer : DiagnosticAnalyzer
{
    internal static DiagnosticDescriptor Rule(string id, string message) =>
        new(id, message, message, "CoffeeChess", DiagnosticSeverity.Error, true);

    private static readonly DiagnosticDescriptor Comments = Rule("CC1005", "Remove the comment");
    private static readonly DiagnosticDescriptor Qualification = Rule("CC1006", "Remove redundant this qualification");
    private static readonly DiagnosticDescriptor Event = Rule("CC3001", "Declare domain events as immutable records");
    private static readonly DiagnosticDescriptor State = Rule("CC3002", "Do not expose an aggregate setter");
    private static readonly DiagnosticDescriptor Clock = Rule("CC3003", "Pass time into the domain explicitly");
    private static readonly DiagnosticDescriptor Completed = Rule("CC3004", "End event names with a verb from event-verbs.txt");
    private static readonly DiagnosticDescriptor Command = Rule("CC3005", "End command names with Command");
    private static readonly DiagnosticDescriptor Handler = Rule("CC3006", "End command handler names with CommandHandler");
    private static readonly DiagnosticDescriptor Value = Rule("CC3007", "Keep value objects immutable");
    private static readonly DiagnosticDescriptor Dependency = Rule("CC3008", "Do not use infrastructure types in the domain");

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics =>
        ImmutableArray.Create(Comments, Qualification, Event, State, Clock, Completed, Command, Handler, Value, Dependency)
            .AddRange(Layout.Rules);

    public override void Initialize(AnalysisContext context)
    {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.EnableConcurrentExecution();
        context.RegisterSyntaxTreeAction(CheckFile);
        context.RegisterSyntaxNodeAction(CheckThis, SyntaxKind.SimpleMemberAccessExpression);
        context.RegisterCompilationStartAction(start =>
        {
            var verbs = start.Options.AdditionalFiles.FirstOrDefault(file => file.Path.EndsWith("event-verbs.txt", StringComparison.Ordinal))
                ?.GetText(start.CancellationToken)?.Lines.Select(line => line.ToString().Trim()).Where(word => word.Length > 0).ToArray();
            start.RegisterSymbolAction(c => CheckType(c, verbs), SymbolKind.NamedType);
            if (start.Compilation.AssemblyName == "CoffeeChess.Domain")
            {
                start.RegisterSyntaxNodeAction(CheckReference, SyntaxKind.IdentifierName, SyntaxKind.GenericName);
            }
        });
    }

    private static void CheckFile(SyntaxTreeAnalysisContext context)
    {
        var root = context.Tree.GetRoot(context.CancellationToken);
        var options = context.Options.AnalyzerConfigOptionsProvider.GetOptions(context.Tree);
        options.TryGetValue("max_line_length", out var limit);
        new Layout(root, int.TryParse(limit, out var width) ? width : 140,
            (rule, span, _) => context.ReportDiagnostic(Diagnostic.Create(rule, Location.Create(context.Tree, span)))).Check();
        foreach (var trivia in root.DescendantTrivia(descendIntoTrivia: true))
        {
            if (IsComment(trivia) || (trivia.IsKind(SyntaxKind.DisabledTextTrivia) &&
                SyntaxFactory.ParseSyntaxTree(trivia.ToString()).GetRoot().DescendantTrivia(descendIntoTrivia: true).Any(IsComment)))
            {
                context.ReportDiagnostic(Diagnostic.Create(Comments, trivia.GetLocation()));
            }
        }
    }

    private static bool IsComment(SyntaxTrivia trivia) => trivia.Kind() is
        SyntaxKind.SingleLineCommentTrivia or SyntaxKind.MultiLineCommentTrivia or
        SyntaxKind.SingleLineDocumentationCommentTrivia or SyntaxKind.MultiLineDocumentationCommentTrivia;

    private static void CheckThis(SyntaxNodeAnalysisContext context)
    {
        var access = (MemberAccessExpressionSyntax)context.Node;
        if (access.Expression is not ThisExpressionSyntax) return;
        var model = context.SemanticModel;
        var target = access.Parent is InvocationExpressionSyntax call && call.Expression == access
            ? (ExpressionSyntax)call : access;
        var original = model.GetSymbolInfo(target, context.CancellationToken).Symbol;
        var replacement = target is InvocationExpressionSyntax invocation
            ? (ExpressionSyntax)invocation.WithExpression(access.Name) : access.Name;
        var resolved = model.GetSpeculativeSymbolInfo(access.SpanStart, replacement, SpeculativeBindingOption.BindAsExpression).Symbol;
        if (original != null && SymbolEqualityComparer.Default.Equals(original, resolved))
        {
            context.ReportDiagnostic(Diagnostic.Create(Qualification, access.Expression.GetLocation()));
        }
    }

    private static void CheckReference(SyntaxNodeAnalysisContext context)
    {
        var symbol = context.SemanticModel.GetSymbolInfo(context.Node, context.CancellationToken).Symbol;
        if (symbol is IPropertySymbol { Name: "Now" or "UtcNow" } &&
            symbol.ContainingType.ToDisplayString() is "System.DateTime" or "System.DateTimeOffset")
        {
            context.ReportDiagnostic(Diagnostic.Create(Clock, context.Node.GetLocation()));
        }

        var type = symbol as INamedTypeSymbol ?? symbol?.ContainingType;
        if (type?.ContainingAssembly?.Name == "CoffeeChess.Infrastructure" ||
            (type?.ContainingNamespace?.ToDisplayString() + ".").StartsWith("CoffeeChess.Infrastructure.", StringComparison.Ordinal))
        {
            context.ReportDiagnostic(Diagnostic.Create(Dependency, context.Node.GetLocation()));
        }
    }

    private static bool IsCommand(INamedTypeSymbol type) =>
        type.ContainingNamespace.ToDisplayString().Split('.').Contains("Commands") &&
        type.AllInterfaces.Any(i => i.Name == "IRequest" && i.ContainingNamespace.ToDisplayString() == "MediatR");

    private static void CheckType(SymbolAnalysisContext context, string[]? verbs)
    {
        var type = (INamedTypeSymbol)context.Symbol;
        if (type.IsImplicitlyDeclared || type.TypeKind is not (TypeKind.Class or TypeKind.Struct)) return;
        void Report(DiagnosticDescriptor rule, ISymbol member) =>
            context.ReportDiagnostic(Diagnostic.Create(rule, member.Locations.FirstOrDefault()));

        if (IsCommand(type) && !type.Name.EndsWith("Command", StringComparison.Ordinal)) Report(Command, type);
        if (!type.Name.EndsWith("CommandHandler", StringComparison.Ordinal) &&
            type.AllInterfaces.Any(i => i.Name == "IRequestHandler" && i.ContainingNamespace.ToDisplayString() == "MediatR" &&
                i.TypeArguments.FirstOrDefault() is INamedTypeSymbol request && IsCommand(request)))
        {
            Report(Handler, type);
        }

        var isEvent = !type.IsAbstract && type.AllInterfaces.Any(i =>
            i.ToDisplayString() == "CoffeeChess.Domain.Shared.Interfaces.IDomainEvent");
        var isValue = type.ContainingNamespace.ToDisplayString().Split('.').Contains("ValueObjects");
        if (isEvent)
        {
            if (!type.IsRecord) Report(Event, type);
            if (verbs == null || !verbs.Any(v => type.Name.Length > v.Length && type.Name.EndsWith(v, StringComparison.Ordinal)))
                Report(Completed, type);
        }

        var aggregate = false;
        for (var parent = type.BaseType; parent != null; parent = parent.BaseType)
        {
            if (parent.Name == "AggregateRoot" && parent.ContainingNamespace.ToDisplayString() == "CoffeeChess.Domain.Shared.Abstractions")
                aggregate = true;
        }

        if (!aggregate && !isValue && !isEvent) return;
        foreach (var member in type.GetMembers())
        {
            if (member.IsStatic || member.IsImplicitlyDeclared) continue;
            if (aggregate && member is IPropertySymbol { SetMethod: { DeclaredAccessibility: Accessibility.Public, IsInitOnly: false } })
                Report(State, member);
            if (!isValue && !isEvent) continue;

            var mutable = member switch
            {
                IFieldSymbol f => !f.IsReadOnly || ExposesCollection(f, f.Type),
                IPropertySymbol p => p.SetMethod is { IsInitOnly: false } || ExposesCollection(p, p.Type),
                _ => false
            };
            if (mutable) Report(isEvent ? Event : Value, member);
        }
    }

    private static bool ExposesCollection(ISymbol member, ITypeSymbol type)
    {
        if (member.DeclaredAccessibility == Accessibility.Private ||
            type.ContainingNamespace?.ToDisplayString() == "System.Collections.Immutable") return false;
        return type is IArrayTypeSymbol || IsMutableCollection(type) || type.AllInterfaces.Any(IsMutableCollection);
    }

    private static bool IsMutableCollection(ITypeSymbol type)
    {
        return type.OriginalDefinition.ToDisplayString() is "System.Collections.IList" or "System.Collections.IDictionary"
            or "System.Collections.Generic.ICollection<T>";
    }
}
