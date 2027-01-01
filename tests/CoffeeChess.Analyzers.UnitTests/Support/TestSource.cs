namespace CoffeeChess.Analyzers.UnitTests.Support;

internal static class TestSource
{
    internal const string Name = "Increment_WhenCalled_IncreasesValue";

    internal static string Create(
        string name = Name,
        string? display = "increment increases the value",
        string attributes = "[Test]",
        string method = "Check",
        string given = "var counter = new Counter();",
        string when = "counter.Increment();",
        string assertion = "await Assert.That(counter.Value).IsEqualTo(1);")
    {
        var description = display == null ? "" : $"[DisplayName(\"{display}\")]";
        return $$"""
            using System.Threading.Tasks;
            using TUnit.Assertions;
            using TUnit.Assertions.Extensions;
            using TUnit.Core;

            namespace Tests.Counter;

            using Model;

            public sealed class {{name}}
            {
                {{attributes}}
                {{description}}
                public async Task {{method}}()
                {
                    // Given
                    {{given}}
                    // When
                    {{when}}
                    // Then
                    {{assertion}}
                }
            }
            """;
    }

    internal const string Counter = """
        namespace Model;

        public class Counter
        {
            public int Value { get; private set; }

            public void Increment() => Value++;
        }
        """;
}
