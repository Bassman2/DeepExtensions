using DeepExtensions.SourceGenerators;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using System.Collections.Immutable;


namespace DeepExtensionsCompilerUnitTests;

public static class GeneratorTestHelper
{
    public static (ImmutableArray<Diagnostic> Diagnostics, ImmutableArray<SyntaxTree> GeneratedTrees, Compilation OutputCompilation) RunGenerator<TAttribute>(string source) where TAttribute : Attribute
    {
        var syntaxTree = CSharpSyntaxTree.ParseText(source);

        var references = AppDomain.CurrentDomain.GetAssemblies()
            .Where(a => !a.IsDynamic && !string.IsNullOrWhiteSpace(a.Location))
            .Select(a => MetadataReference.CreateFromFile(a.Location))
            .Cast<MetadataReference>()
            .Append(MetadataReference.CreateFromFile(typeof(TAttribute).Assembly.Location))
            .Distinct();

        var compilation = CSharpCompilation.Create(
            assemblyName: "TestAssembly",
            syntaxTrees: [syntaxTree],
            references: references,
            options: new CSharpCompilationOptions(
                OutputKind.DynamicallyLinkedLibrary,
                nullableContextOptions: NullableContextOptions.Enable));

        var generator = new DeepExtensionsGenerator();
        GeneratorDriver driver = CSharpGeneratorDriver.Create(generator);

        driver = driver.RunGeneratorsAndUpdateCompilation(compilation, out var outputCompilation, out var diagnostics);

        var generatedTrees = driver.GetRunResult().GeneratedTrees;

        return (diagnostics, generatedTrees, outputCompilation);
    }

    public static Diagnostic AssertDiagnostic(
        ImmutableArray<Diagnostic> diagnostics,
        string expectedId,
        DiagnosticSeverity expectedSeverity,
        string expectedMessagePart,
        int? expectedLine = null)
    {
        var diagnostic = diagnostics.SingleOrDefault(d => d.Id == expectedId);
        Assert.IsNotNull(diagnostic, $"Expected diagnostic '{expectedId}' was not reported.");
        Assert.AreEqual(expectedSeverity, diagnostic.Severity);
        StringAssert.Contains(diagnostic.GetMessage(), expectedMessagePart);

        if (expectedLine.HasValue)
        {
            Assert.AreEqual(expectedLine.Value, diagnostic.Location.GetLineSpan().StartLinePosition.Line);
        }

        return diagnostic;
    }
}

