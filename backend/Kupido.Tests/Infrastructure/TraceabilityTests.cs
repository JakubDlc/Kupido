using System.Reflection;
using System.Text.RegularExpressions;

namespace Kupido.Tests.Infrastructure;

/// <summary>
/// REQ-NF-03: Jeder Test ist über den Trait "Req" einer REQ-ID zugeordnet,
/// damit `dotnet test --filter "Req=REQ-..."` die Tests einer Anforderung findet.
/// </summary>
public sealed partial class TraceabilityTests
{
    [Fact, Trait("Req", "REQ-NF-03")]
    public void EveryTest_HasReqTraitWithValidId()
    {
        var tests = typeof(TraceabilityTests).Assembly.GetTypes()
            .SelectMany(t => t.GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.DeclaredOnly))
            .Where(m => m.GetCustomAttributes<FactAttribute>(inherit: true).Any())
            .ToList();

        Assert.NotEmpty(tests);

        var missing = tests
            .Where(m => !ReqTraits(m).Any(value => ReqIdPattern().IsMatch(value)))
            .Select(m => $"{m.DeclaringType!.Name}.{m.Name}")
            .ToList();

        Assert.True(missing.Count == 0, "Tests ohne gültigen Req-Trait: " + string.Join(", ", missing));
    }

    private static IEnumerable<string> ReqTraits(MethodInfo method) =>
        method.GetCustomAttributesData()
            .Where(a => a.AttributeType == typeof(TraitAttribute))
            .Where(a => (string?)a.ConstructorArguments[0].Value == "Req")
            .Select(a => (string?)a.ConstructorArguments[1].Value ?? string.Empty);

    [GeneratedRegex(@"^REQ-[A-Z]+-\d+$")]
    private static partial Regex ReqIdPattern();
}
