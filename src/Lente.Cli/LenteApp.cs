using System.CommandLine;
using System.CommandLine.Parsing;

namespace Lente.Cli;

public static class LenteApp
{
    private const int UsageError = 1;

    public static async Task<int> RunAsync(
        string[] args,
        TextWriter stdout,
        TextWriter stderr,
        CancellationToken cancellationToken
    )
    {
        RootCommand root = new("Lente helps developers understand C#/.NET codebases.");
        root.Options.OfType<VersionOption>().Single().Action = new PrintVersionAction();

        ParseResult parseResult = root.Parse(args);
        if (parseResult.Errors.Count > 0)
        {
            // The built-in parse-error action also writes to stdout, which carries only the command's output.
            await WriteUsageErrorsAsync(parseResult.Errors, stderr, cancellationToken);
            return UsageError;
        }

        return await parseResult.InvokeAsync(
            new InvocationConfiguration { Output = stdout, Error = stderr },
            cancellationToken
        );
    }

    private static async Task WriteUsageErrorsAsync(
        IReadOnlyList<ParseError> errors,
        TextWriter stderr,
        CancellationToken cancellationToken
    )
    {
        foreach (ParseError error in errors)
        {
            await stderr.WriteAsync((error.Message + "\n").AsMemory(), cancellationToken);
        }

        await stderr.WriteAsync("Run 'lente --help' for usage.\n".AsMemory(), cancellationToken);
    }
}
