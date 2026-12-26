using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using System.Collections.Immutable;
using System.Composition;
using System.Linq;
using System.Reflection.Metadata;
using System.Threading;
using System.Threading.Tasks;
using Document = Microsoft.CodeAnalysis.Document;

namespace DeepExtensions.SourceGenerators;

[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(AddPartialCodeFixProvider)), Shared]
public sealed class AddPartialCodeFixProvider : CodeFixProvider
{
    // Hier alle Diagnostic-IDs eintragen, die "partial" benötigen (z. B. DeepCopy, DeepEqual, DeepDiff)
    public override ImmutableArray<string> FixableDiagnosticIds => [
        DiagnosticDescriptors.DeepCopyNoPartialModifieryError.Id,
        DiagnosticDescriptors.DeepEqualNoPartialModifieryError.Id,
        DiagnosticDescriptors.DeepDiffNoPartialModifieryError.Id
        // Hier einfach alle weiteren NoPartial-Descriptoren ergänzen
    ];

    // Ermöglicht "Fix all in Document / Project / Solution"
    public override FixAllProvider GetFixAllProvider() => WellKnownFixAllProviders.BatchFixer;

    public override async Task RegisterCodeFixesAsync(CodeFixContext context)
    {
        var root = await context.Document.GetSyntaxRootAsync(context.CancellationToken).ConfigureAwait(false);
        if (root is null)
        {
            return;
        }

        var diagnostic = context.Diagnostics.First();
        var diagnosticSpan = diagnostic.Location.SourceSpan;

        // Die Typdeklaration (class, struct, record) an der Fehlerposition finden
        var typeDeclaration = root.FindToken(diagnosticSpan.Start)
            .Parent?
            .AncestorsAndSelf()
            .OfType<TypeDeclarationSyntax>()
            .FirstOrDefault();

        if (typeDeclaration is null)
        {
            return;
        }

        const string title = "Add 'partial' modifier";

        context.RegisterCodeFix(
            CodeAction.Create(
                title: title,
                createChangedDocument: ct => AddPartialModifierAsync(context.Document, typeDeclaration, ct),
                equivalenceKey: title),
            diagnostic);
    }

    private static async Task<Document> AddPartialModifierAsync(
        Document document,
        TypeDeclarationSyntax typeDeclaration,
        CancellationToken cancellationToken)
    {
        // Falls aus irgendeinem Grund schon "partial" da ist, nichts tun
        if (typeDeclaration.Modifiers.Any(SyntaxKind.PartialKeyword))
        {
            return document;
        }

        var partialToken = SyntaxFactory.Token(SyntaxKind.PartialKeyword);

        // In C# muss "partial" immer als letzter Modifizierer direkt vor "class"/"struct"/"record" stehen
        var newModifiers = typeDeclaration.Modifiers.Add(partialToken);
        var updatedTypeDeclaration = typeDeclaration.WithModifiers(newModifiers);

        var root = await document.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false);
        if (root is null)
        {
            return document;
        }

        var newRoot = root.ReplaceNode(typeDeclaration, updatedTypeDeclaration);
        return document.WithSyntaxRoot(newRoot);
    }
}
