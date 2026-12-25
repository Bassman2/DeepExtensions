using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace DeepExtensionsCompilerUnitTests;

[TestClass]
public sealed class DeepCopyCompilerTests
{
        
    [TestMethod]
    public void NonPartialClass_ReportsDiagnosticError()
    {
        // 1. Fehlerhaften Eingabecode definieren
        const string source = """
        using DeepExtensions;

        namespace TestNamespace;

        [DeepCopy]
        public class InvalidCustomer 
        {
            public string Name { get; set; }
        }
        """;

        // 2. Generator im Speicher ausführen
        var (diagnostics, generatedTrees) = RunGenerator(source);

        // 3. Moderne MSTest-Assertions nutzen
        var error = Assert.ContainsSingle(d => d.Id == "DEEP001", diagnostics);
        Assert.AreEqual(DiagnosticSeverity.Error, error.Severity);

        // Optional: Fehlermeldung und Position prüfen
        Assert.Contains("InvalidCustomer", error.GetMessage());
        Assert.AreEqual(5, error.Location.GetLineSpan().StartLinePosition.Line); // 0-basiert -> Zeile 6

        // Sicherstellen, dass kein Code generiert wurde
        Assert.IsEmpty(generatedTrees);
    }

    private static (ImmutableArray<Diagnostic> Diagnostics, ImmutableArray<SyntaxTree> GeneratedTrees) RunGenerator(string source)
    {
        var syntaxTree = CSharpSyntaxTree.ParseText(source);

        var references = AppDomain.CurrentDomain.GetAssemblies()
            .Where(a => !a.IsDynamic && !string.IsNullOrWhiteSpace(a.Location))
            .Select(a => MetadataReference.CreateFromFile(a.Location))
            .Cast<MetadataReference>()
            .Append(MetadataReference.CreateFromFile(typeof(DeepCopyAttribute).Assembly.Location));

        var compilation = CSharpCompilation.Create(
            assemblyName: "TestAssembly",
            syntaxTrees: [syntaxTree],
            references: references,
            options: new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));

        var generator = new DeepExtensionsGenerator(); // Dein IIncrementalGenerator
        GeneratorDriver driver = CSharpGeneratorDriver.Create(generator);

        driver = driver.RunGeneratorsAndUpdateCompilation(compilation, out var outputCompilation, out var diagnostics);

        var generatedTrees = outputCompilation.SyntaxTrees.Skip(1).ToImmutableArray();

        return (diagnostics, generatedTrees);
    }
}