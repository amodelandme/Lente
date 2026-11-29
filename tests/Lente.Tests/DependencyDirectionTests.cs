using System.Reflection;

namespace Lente.Tests;

public sealed class DependencyDirectionTests
{
    [Theory]
    [InlineData("Lente.Cli")]
    [InlineData("Lente.Site")]
    public void Core_does_not_reference_outer_layers(string forbidden)
    {
        IEnumerable<string?> referenced = Assembly
            .Load(new AssemblyName("Lente.Core"))
            .GetReferencedAssemblies()
            .Select(a => a.Name);

        Assert.DoesNotContain(forbidden, referenced);
    }
}
