namespace DeepExtensions.SourceGenerators.Features;

internal class DeepValidateFeature : DeepFeatureBase
{
    private readonly INamedTypeSymbol deepValidateAttribute = null!;
    private readonly INamedTypeSymbol deepValidateIgnoreAttribute = null!;
    private readonly INamedTypeSymbol notifyDataErrorInfoSymbol;


    public DeepValidateFeature(GeneratorContext context, string featureName, DeepFeatureTypes featureType) : base(context, featureName, featureType)
    {
        deepValidateAttribute = Compilation.GetTypeByMetadataName("DeepExtensions.DeepValidateAttribute")!;
        deepValidateIgnoreAttribute = Compilation.GetTypeByMetadataName("DeepExtensions.DeepValidateIgnoreAttribute")!;

        notifyDataErrorInfoSymbol = Compilation.GetTypeByMetadataName("System.ComponentModel.INotifyDataErrorInfo")!;
    }

    public override void CollectClasses(List<INamedTypeSymbol> allClasses, Dictionary<INamedTypeSymbol, GenData> classCollection)
    {
        foreach (var cl in allClasses.Where(cl => cl.GetAttributes().Any(attr => SymbolEqualityComparer.Default.Equals(attr.AttributeClass, deepValidateAttribute))))
        {
            // recursive over all base and property classes
            RecursiveScan(classCollection, cl, deepValidateIgnoreAttribute, DeepFeatureTypes.Copy);
        }
    }

    public override bool CheckForErrorsAndWarnings(INamedTypeSymbol cl, GenData data)
    {
        if (!IsPartial(cl))
        {
            var location = cl.Locations.FirstOrDefault() ?? Location.None;
            Context.ReportDiagnostic(Diagnostic.Create(DiagnosticDescriptors.DeepValidateNoPartialModifieryError, location, cl.ToDisplayString()));
            return false;
        }
        //if (!ImplementsINotifyDataErrorInfo(cl))
        //{
        //    var location = cl.Locations.FirstOrDefault() ?? Location.None;
        //    Context.ReportDiagnostic(Diagnostic.Create(DiagnosticDescriptors.DeepValidateNoINotifyDataErrorInfoError, location, cl.ToDisplayString()));
        //    return false;
        //}
        return true;
    }

    public override string[] GetUsings() => [ "CommunityToolkit.Mvvm.ComponentModel", "System.ComponentModel" ];

    public override string[] GetInterfaces(string className) => [ "INotifyDataErrorInfo" ];

    public override void CreateBody(StringBuilder sb, INamedTypeSymbol cl, string className, bool hasLocalBaseClass)
    {
        using var _ = new Region(sb, FeatureName);
        sb.Append(
            $$"""
                private readonly Dictionary<string, List<string>> _deepErrors = new();

                public event EventHandler<DataErrorsChangedEventArgs>? ErrorsChanged;

                public bool HasErrors => _deepErrors.Count > 0;

                public IEnumerable GetErrors(string? propertyName)
                {
                    if (string.IsNullOrEmpty(propertyName))
                    {
                        return _deepErrors.Values.SelectMany(x => x);
                    }

                    return _deepErrors.TryGetValue(propertyName, out var errors) 
                        ? errors 
                        : Enumerable.Empty<string>();
                }

                public bool ValidateDeep()
                {
                    _deepErrors.Clear();

                    if (Customer is INotifyDataErrorInfo customerValidatable)
                    {
                        if (customerValidatable.HasErrors)
                        {
                            var childErrors = customerValidatable.GetErrors(null)
                                .Cast<object>()
                                .Select(e => $"Customer: {e}")
                                .ToList();

                            if (childErrors.Count > 0)
                                _deepErrors[nameof(Customer)] = childErrors;
                        }
                    }

                    if (Items != null)
                    {
                        var itemErrors = new List<string>();
                        int index = 0;
                        foreach (var item in Items)
                        {
                            if (item is INotifyDataErrorInfo itemValidatable && itemValidatable.HasErrors)
                            {
                                itemErrors.AddRange(
                                    itemValidatable.GetErrors(null).Cast<object>().Select(e => $"Items[{index}]: {e}")
                                );
                            }
                            index++;
                        }

                        if (itemErrors.Count > 0)
                            _deepErrors[nameof(Items)] = itemErrors;
                    }

                    OnErrorsChanged(nameof(Customer));
                    OnErrorsChanged(nameof(Items));
                    OnErrorsChanged(string.Empty); // Für globale HasErrors-Bindings

                    return !HasErrors;
                }

                private void OnErrorsChanged(string? propertyName)
                {
                    ErrorsChanged?.Invoke(this, new DataErrorsChangedEventArgs(propertyName));
                }
            """);
    }
    #region private methods

    private bool ImplementsINotifyDataErrorInfo(INamedTypeSymbol cl)
        => cl.AllInterfaces.Contains(notifyDataErrorInfoSymbol, SymbolEqualityComparer.Default);

    #endregion
}
