using DeepExtensions;
using Microsoft.CodeAnalysis;


namespace DeepExtensionsCompilerUnitTests;

[TestClass]
public sealed class DeepDiffCompilerTests
{
        
    [TestMethod]
    public void DeepDiffNonPartialClassTest()
    {
        const string source = """
        using DeepExtensions;

        namespace TestNamespace;

        [DeepDiff]
        public class InvalidCustomer 
        {
            public string Name { get; set; }
        }
        """;

        var (diagnostics, generatedTrees, _) = GeneratorTestHelper.RunGenerator<DeepCopyAttribute>(source);
        GeneratorTestHelper.AssertDiagnostic(diagnostics, "DEEPGEN0300", DiagnosticSeverity.Error, "InvalidCustomer", 5);
        Assert.IsEmpty(generatedTrees);
    }
}