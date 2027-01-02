#:property PublishAot=false

using System.Text.Json;
using System.Xml.Linq;

var directory = args.Single();
using var discovery = JsonDocument.Parse(File.ReadAllText(Path.Combine(directory, "tests.json")));
var expected = discovery.RootElement
    .GetProperty("testContainers")
    .EnumerateArray()
    .Sum(container => container.GetProperty("tests").GetArrayLength());
var report = XDocument.Load(Path.Combine(directory, "results.trx"));
var counters = report
    .Descendants()
    .Single(element => element.Name.LocalName == "Counters");
var passed = (int?)counters.Attribute("passed");
var total = (int?)counters.Attribute("total");
if (expected == 0 || passed != expected || passed != total)
{
    Console.Error.WriteLine($"::error::Discovered {expected} tests, reported {total}, passed {passed}");
    return 1;
}
return 0;
