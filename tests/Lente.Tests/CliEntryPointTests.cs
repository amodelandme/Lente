using System.Reflection;
using Lente.Cli;

namespace Lente.Tests;

public sealed class CliEntryPointTests
{
    [Fact]
    public async Task Version_prints_informational_version_and_exits_zero()
    {
        string expected =
            typeof(LenteApp)
                .Assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()!
                .InformationalVersion + "\n";
        using StringWriter stdout = new();
        using StringWriter stderr = new();

        int exitCode = await LenteApp.RunAsync(
            ["--version"],
            stdout,
            stderr,
            TestContext.Current.CancellationToken
        );

        Assert.Equal(0, exitCode);
        Assert.Equal(expected, stdout.ToString());
        Assert.Empty(stderr.ToString());
    }

    [Fact]
    public async Task Unknown_option_writes_error_to_stderr_and_exits_one()
    {
        using StringWriter stdout = new();
        using StringWriter stderr = new();

        int exitCode = await LenteApp.RunAsync(
            ["--no-such-option"],
            stdout,
            stderr,
            TestContext.Current.CancellationToken
        );

        Assert.Equal(1, exitCode);
        Assert.Contains("--no-such-option", stderr.ToString(), StringComparison.Ordinal);
        Assert.Empty(stdout.ToString());
    }
}
