using DeepExtensions;
using Microsoft.CodeAnalysis;


namespace DeepExtensionsCompilerUnitTests;

[TestClass]
public sealed class DeepCopyCompilerTests
{
        
    [TestMethod]
    public void DeepCopyNonPartialClassTest()
    {
        const string source = """
        using DeepExtensions;

        namespace TestNamespace;

        [DeepCopy]
        public class InvalidCustomer 
        {
            public string Name { get; set; }
        }
        """;

        var (diagnostics, generatedTrees, _) = GeneratorTestHelper.RunGenerator<DeepCopyAttribute>(source);
        GeneratorTestHelper.AssertDiagnostic(diagnostics, "DEEPGEN0100", DiagnosticSeverity.Error, "InvalidCustomer", 5);
        Assert.IsEmpty(generatedTrees);
    }
}