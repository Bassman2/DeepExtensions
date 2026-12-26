using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using DeepExtensions;
using DeepExtensions.SourceGenerators;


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

        //// 3. Moderne MSTest-Assertions nutzen
        //var error = Assert.ContainsSingle(d => d.Id == "DEEPGEN0100", diagnostics);
        //Assert.AreEqual(DiagnosticSeverity.Error, error.Severity);

        // 3. MSTest-Assertions nutzen
        var error = diagnostics.SingleOrDefault(d => d.Id == "DEEPGEN0100");
        Assert.IsNotNull(error, "Expected diagnostic DEEPGEN0100 was not reported.");
        Assert.AreEqual(DiagnosticSeverity.Error, error.Severity);


        // Fehlermeldung und Position prüfen
        StringAssert.Contains(error.GetMessage(), "InvalidCustomer");
        Assert.AreEqual(5, error.Location.GetLineSpan().StartLinePosition.Line); // 0-basiert -> Zeile 6

        // Sicherstellen, dass kein Code generiert wurde
        Assert.AreEqual(0, generatedTrees.Length);
    }

    private static (ImmutableArray<Diagnostic> Diagnostics, ImmutableArray<SyntaxTree> GeneratedTrees) RunGenerator(string source)
    {
        var syntaxTree = CSharpSyntaxTree.ParseText(source);

        var references = AppDomain.CurrentDomain.GetAssemblies()
            .Where(a => !a.IsDynamic && !string.IsNullOrWhiteSpace(a.Location))
            .Select(a => MetadataReference.CreateFromFile(a.Location))
            .Cast<MetadataReference>()
            .Append(MetadataReference.CreateFromFile(typeof(DeepCopyAttribute).Assembly.Location))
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

        driver = driver.RunGeneratorsAndUpdateCompilation(compilation, out _, out var diagnostics);

        var generatedTrees = driver.GetRunResult().GeneratedTrees;

        return (diagnostics, generatedTrees);
    }

    //private static (ImmutableArray<Diagnostic> Diagnostics, ImmutableArray<SyntaxTree> GeneratedTrees) RunGenerator(string source)
    //{
    //    var syntaxTree = CSharpSyntaxTree.ParseText(source);

    //    var references = AppDomain.CurrentDomain.GetAssemblies()
    //        .Where(a => !a.IsDynamic && !string.IsNullOrWhiteSpace(a.Location))
    //        .Select(a => MetadataReference.CreateFromFile(a.Location))
    //        .Cast<MetadataReference>()
    //        .Append(MetadataReference.CreateFromFile(typeof(DeepCopyAttribute).Assembly.Location));

    //    var compilation = CSharpCompilation.Create(
    //        assemblyName: "TestAssembly",
    //        syntaxTrees: [syntaxTree],
    //        references: references,
    //        options: new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));

    //    var generator = new DeepExtensionsGenerator(); // Dein IIncrementalGenerator
    //    GeneratorDriver driver = CSharpGeneratorDriver.Create(generator);

    //    driver = driver.RunGeneratorsAndUpdateCompilation(compilation, out var outputCompilation, out var diagnostics);

    //    var generatedTrees = outputCompilation.SyntaxTrees.Skip(1).ToImmutableArray();

    //    return (diagnostics, generatedTrees);
    //}
}