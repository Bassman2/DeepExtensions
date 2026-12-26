using DeepExtensions;
using Microsoft.CodeAnalysis;


namespace DeepExtensionsCompilerUnitTests;

[TestClass]
public sealed class DeepEqualCompilerTests
{
        
    [TestMethod]
    public void DeepEqualNonPartialClassTest()
    {
        const string source = """
        using DeepExtensions;

        namespace TestNamespace;

        [DeepEqual]
        public class InvalidCustomer 
        {
            public string Name { get; set; }
        }
        """;

        var (diagnostics, generatedTrees, _) = GeneratorTestHelper.RunGenerator<DeepCopyAttribute>(source);
        GeneratorTestHelper.AssertDiagnostic(diagnostics, "DEEPGEN0500", DiagnosticSeverity.Error, "InvalidCustomer", 5);
        Assert.IsEmpty(generatedTrees);
    }
}