using DeepExtensions.SourceGenerators.Features;

namespace DeepExtensions.SourceGenerators;

[Generator(LanguageNames.CSharp)]
public partial class DeepExtensionsGenerator : IIncrementalGenerator
{
    
    private ClassCollection? copyClassCollection;
    private ClassCollection? equalClassCollection;
    private ClassCollection? dtoClassCollection;
    private ClassCollection? ldapClassCollection;
    private ClassCollection? dbClassCollection;
    private ClassCollection? mapClassCollection;

    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        //context.RegisterPostInitializationOutput(postInitializationContext => CreateAttributes(postInitializationContext));

        var provider = context.SyntaxProvider.CreateSyntaxProvider(
                predicate: static (node, _) => IsSyntaxTargetForGeneration(node),           //node is ClassDeclarationSyntax || node is EnumDeclarationSyntax,
                transform: static (ctx, _) => (BaseTypeDeclarationSyntax)ctx.Node           // (ClassDeclarationSyntax)ctx.Node
                ).Where(m => m is not null).Collect();

        var compilation = context.CompilationProvider.Combine(provider);

        context.RegisterSourceOutput(compilation, Execute);
    }

    private static bool IsSyntaxTargetForGeneration(SyntaxNode node)
     => (node is ClassDeclarationSyntax c && c.AttributeLists.Count > 0); // || (node is EnumDeclarationSyntax e && e.AttributeLists.Count > 0);


    public static readonly SymbolDisplayFormat FormatWithoutNullable = SymbolDisplayFormat.CSharpErrorMessageFormat.WithMiscellaneousOptions(
            SymbolDisplayFormat.CSharpErrorMessageFormat.MiscellaneousOptions & ~SymbolDisplayMiscellaneousOptions.IncludeNullableReferenceTypeModifier);

    private void Execute(SourceProductionContext context, (Compilation Left, ImmutableArray<BaseTypeDeclarationSyntax> Right) tuple)
    {
        GeneratorContext generatorContext = new(context, tuple.Left, tuple.Right);
        DeepFeatureDispatcher featureDispatcher = new(generatorContext);

        CreateAttributeSymbols(tuple.Left);
        
        copyClassCollection = ClassCollection.Collect(context, tuple, DeepCopyAttribute, DeepCopyIgnoreAttribute, true);
        equalClassCollection = ClassCollection.Collect(context, tuple, DeepEqualAttribute, DeepEqualIgnoreAttribute, true);
        dtoClassCollection = ClassCollection.Collect(context, tuple, DeepDtoAttribute, DeepDtoIgnoreAttribute, false);
        ldapClassCollection = ClassCollection.Collect(context, tuple, DeepLdapAttribute, DeepLdapIgnoreAttribute, false);
        dbClassCollection = ClassCollection.Collect(context, tuple, DeepDbAttribute, DeepDbIgnoreAttribute, false);
        mapClassCollection = ClassCollection.Collect(context, tuple, DeepMapAttribute, DeepMapIgnoreAttribute, false);

        Context = context;
        Compilation = tuple.Left;
        Syntax = tuple.Right;
        Classes = [.. tuple.Right.Where(i => i is ClassDeclarationSyntax).Cast<ClassDeclarationSyntax>()];         // OfType<string>();

        var classCollection = Collect();
        Generate(classCollection);

        //try
        //{
        //    context.AddSource("Statistc.g.cs",
        //        $$"""
        //        /*
        //        Copy:  {{copyClassCollection?.Classes.Count() ?? 0}} 
        //            {{string.Join("\r\n    ", copyClassCollection?.Classes.Select(c => c.ToDisplayString()) ?? [])}}
        //        Equal: {{equalClassCollection?.Classes.Count() ?? 0}} 
        //            {{string.Join("\r\n    ", equalClassCollection?.Classes.Select(c => c.ToDisplayString()) ?? [])}}
        //        Map:   {{mapClassCollection?.Classes.Count() ?? 0}} 
        //            {{string.Join("\r\n    ", mapClassCollection?.Classes.Select(c => c.ToDisplayString()) ?? [])}}
        //        */
        //        """);

        //    GenerateDeepCopy();
        //    GenerateDeepEqual();
        //    GenerateDeepMap();
        //}
        //catch (Exception ex)
        //{
        //    var message = ex.ToString().Replace("/*", "/ *").Replace("*/", "* /");
        //    context.AddSource($"Error_{Guid.NewGuid():N}.g.cs", $"/*\r\n{message}\r\n*/");
        //}
    }

    protected SourceProductionContext Context { get; private set; }

    protected Compilation Compilation { get; private set; } = null!;

    protected ImmutableArray<BaseTypeDeclarationSyntax> Syntax { get; private set; }

    //protected ImmutableArray<ClassDeclarationSyntax> Classes { get; private set; }
    protected ClassDeclarationSyntax[] Classes { get; private set; } = [];

    //protected EnumDeclarationSyntax[] Enums { get; private set; } = [];

    
    public void AddSource(string hintName, string source) => Context.AddSource(hintName, source);

    //public override IEnumerable<Attribute> Attributes => Compilation.Assembly.GetAttributes().Select(a => new Attribute(a));

    public static string? FirstLetterToLower(string? str)
    {
        if (str == null)
        {
            return null;
        }

        if (str.Length == 1)
        {
            return str.ToLower();
        }

        return char.ToLower(str[0]) + str.Substring(1);
    }

    public static string? FirstLetterToUpper(string? str)
    {
        if (str == null)
        {
            return null;
        }

        if (str.Length == 1)
        {
            return str.ToLower();
        }

        return char.ToUpper(str[0]) + str.Substring(1);
    }
}
