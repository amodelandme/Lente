using System.CommandLine;
using System.CommandLine.Invocation;
using System.Reflection;

namespace Lente.Cli;

/// <summary>
/// Prints Lente.Cli's informational version. The built-in action reads the entry assembly,
/// which is the test host when the CLI runs in-process.
/// </summary>
internal sealed class PrintVersionAction : SynchronousCommandLineAction
{
    private static readonly string _version = typeof(PrintVersionAction)
        .Assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()!
        .InformationalVersion;

    public override int Invoke(ParseResult parseResult)
    {
        // An explicit LF keeps stdout byte-identical across operating systems.
        parseResult.InvocationConfiguration.Output.Write(_version + "\n");
        return 0;
    }
}
