namespace DeepExtensions.SourceGenerators;


internal enum Propagate { PropagateClassOnly = 0, PropagateToBase = 1, PropagateToProperties = 2, PropagateToAll = 3 }

internal static class ClassCollector
{

    public static void Collect(
        List<INamedTypeSymbol> allClasses,
        Dictionary<INamedTypeSymbol, ClassData> classCollection,
        Propagate propagate,
        DeepFeatureTypes featureType,
        INamedTypeSymbol featureAttribute,
        INamedTypeSymbol? ignoreAttribute = null)
    {
        foreach (var cl in allClasses.Where(c => HasAttribute(c, featureAttribute)))
        {
            RecursiveScan(classCollection, cl, propagate, featureType, ignoreAttribute);
        }
    }

    #region private

    private static void RecursiveScan(Dictionary<INamedTypeSymbol, ClassData> classCollection, INamedTypeSymbol cl, Propagate propagate, DeepFeatureTypes flag, INamedTypeSymbol? ignoreAttr)
    {
        // already in the collection with this flag
        if (Contains(classCollection, cl, flag)) return;

        // add to collection
        GetOrCreate(classCollection, cl).FeatureTypes |= flag;

        if (propagate.HasFlag(Propagate.PropagateToBase))
        {
            // loop over all base classes inside this assembly (DeclaringSyntaxReferences.Length > 0)
            for (var current = cl.BaseType; current != null && IsScannableClass(current); current = current.BaseType)
            {
                RecursiveScan(classCollection, current, propagate, flag, ignoreAttr);
            }
        }

        if (propagate.HasFlag(Propagate.PropagateToProperties))
        { 
            // loop over all properties without the ignoreAttr attribute
            var filteredProperties = cl.GetMembers().OfType<IPropertySymbol>()
            .Where(p => !p.GetAttributes().Any(a => SymbolEqualityComparer.Default.Equals(a.AttributeClass, ignoreAttr)));

            foreach (var prop in filteredProperties)
            {
                ScanType(classCollection, prop.Type, propagate, flag, ignoreAttr);
            }
        }
    }

    private static void ScanType(Dictionary<INamedTypeSymbol, ClassData> classCollection, ITypeSymbol type, Propagate propagate, DeepFeatureTypes flag, INamedTypeSymbol? ignoreAttr)
    {
        if (type is IArrayTypeSymbol arrayType)
        {
            // Unwrap array element type
            ScanType(classCollection, arrayType.ElementType, propagate, flag, ignoreAttr);
        }
        else if (type is INamedTypeSymbol namedType)
        {
            if (namedType.IsGenericType)
            {
                // Recursively inspect generic type arguments (e.g., List<T>, Dictionary<K, V>)
                foreach (var typeArg in namedType.TypeArguments)
                {
                    ScanType(classCollection, typeArg, propagate, flag, ignoreAttr);
                }
            }
            else if (namedType.TypeKind == TypeKind.Class
                  && namedType.SpecialType != SpecialType.System_String
                  && IsScannableClass(namedType))
            {
                // Scan custom reference types defined in the current compilation
                RecursiveScan(classCollection, namedType, propagate, flag, ignoreAttr);
            }
        }
    }

    private static bool HasAttribute(ISymbol symbol, INamedTypeSymbol attribute)
        => symbol.GetAttributes().Any(a => SymbolEqualityComparer.Default.Equals(a.AttributeClass, attribute));

    private static bool Contains(Dictionary<INamedTypeSymbol, ClassData> classCollection, INamedTypeSymbol cl, DeepFeatureTypes flag)
        => classCollection.TryGetValue(cl, out var data) && data.FeatureTypes.HasFlag(flag);

    private static bool IsScannableClass(INamedTypeSymbol cl)
        => cl.DeclaringSyntaxReferences.Length > 0;
    
    private static ClassData GetOrCreate(Dictionary<INamedTypeSymbol, ClassData> classCollection, INamedTypeSymbol cl)
    {
        if (!classCollection.TryGetValue(cl, out var data))
        {
            data = new();
            classCollection.Add(cl, data);
        }
        return data;
    }

    #endregion
}
