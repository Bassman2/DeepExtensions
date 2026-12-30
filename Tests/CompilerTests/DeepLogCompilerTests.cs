using DeepExtensions;
using Microsoft.CodeAnalysis;


namespace DeepExtensionsCompilerUnitTests;

[TestClass]
public sealed class DeepLogCompilerTests
{
        
    [TestMethod]
    public void DeepLogNonPartialClassTest()
    {
        // 1. Fehlerhaften Eingabecode definieren
        const string source = """
        using DeepExtensions;

        namespace TestNamespace;

        [DeepLog]
        public class InvalidCustomer 
        {
            public string Name { get; set; }
        }
        """;

        var (diagnostics, generatedTrees, _) = GeneratorTestHelper.RunGenerator<DeepCopyAttribute>(source);
        GeneratorTestHelper.AssertDiagnostic(diagnostics, "DEEPGEN0700", DiagnosticSeverity.Error, "InvalidCustomer", 5);
        Assert.IsEmpty(generatedTrees);
    }
}