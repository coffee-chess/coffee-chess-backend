#:property PublishAot=false
#:package Microsoft.CodeAnalysis.CSharp@4.11.0

using System.Formats.Tar;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

var original = ReadTests(args[0]);
var updated = ReadTests(args[1]);
var duplicates = original.GroupBy(test => test.Name)
    .Concat(updated.GroupBy(test => test.Name))
    .Where(group => group.Count() > 1)
    .Select(group => group.Key)
    .ToHashSet();
string Key(Test test) => duplicates.Contains(test.Name) ? $"{test.Name} ({test.Namespace})" : test.Name;
var before = original.ToDictionary(Key, test => test.Cases);
var after = updated.ToDictionary(Key, test => test.Cases);
var changes = new List<string>();
foreach (var (test, previous) in before.OrderBy(entry => entry.Key))
{
    if (!after.TryGetValue(test, out var current))
    {
        changes.Add($"Removed test: {test}");
        continue;
    }
    var added = new List<string>(current);
    var removed = new List<string>();
    foreach (var value in previous)
    {
        if (!added.Remove(value))
        {
            removed.Add(value);
        }
    }
    if (removed.Count == 1 && added.Count == 1)
    {
        changes.Add($"Changed case: {test} {removed[0]} → {added[0]}");
        continue;
    }
    foreach (var value in removed)
    {
        changes.Add($"Removed case: {test} {value}");
    }
}
File.WriteAllLines(args[2], changes);

static List<Test> ReadTests(string archive)
{
    var tests = new List<Test>();
    if (!File.Exists(archive))
    {
        return tests;
    }
    using var stream = File.OpenRead(archive);
    using var reader = new TarReader(stream);
    while (reader.GetNextEntry() is { } entry)
    {
        var path = entry.Name.Split('/');
        if (entry.EntryType != TarEntryType.RegularFile || entry.DataStream == null || path.Length < 3 || path[0] != "tests" ||
            !path[1].EndsWith(".UnitTests", StringComparison.Ordinal) || !entry.Name.EndsWith(".cs", StringComparison.Ordinal))
        {
            continue;
        }
        using var source = new StreamReader(entry.DataStream);
        var root = CSharpSyntaxTree.ParseText(source.ReadToEnd()).GetRoot();
        foreach (var method in root.DescendantNodes().OfType<MethodDeclarationSyntax>())
        {
            var attributes = method.AttributeLists.SelectMany(list => list.Attributes).ToArray();
            if (method.Parent is not ClassDeclarationSyntax type || !attributes.Any(attribute => IsAttribute(attribute, "Test")))
            {
                continue;
            }
            var name = $"{path[1]}/{type.Identifier.ValueText}";
            var scope = type.Ancestors().OfType<BaseNamespaceDeclarationSyntax>().Reverse().Select(node => node.Name.ToString());
            var cases = attributes
                .Where(attribute => IsAttribute(attribute, "Arguments"))
                .Select(attribute => $"[Arguments{attribute.ArgumentList?.WithoutTrivia().NormalizeWhitespace(eol: " ")}]")
                .Select(value => value.ReplaceLineEndings("\\n"))
                .ToList();
            tests.Add(new Test(name, string.Join(".", scope), cases));
        }
    }
    return tests;
}

static bool IsAttribute(AttributeSyntax attribute, string name)
{
    var identifier = attribute.Name.GetLastToken().ValueText;
    return identifier == name || identifier == name + "Attribute";
}

internal sealed record Test(string Name, string Namespace, List<string> Cases);
