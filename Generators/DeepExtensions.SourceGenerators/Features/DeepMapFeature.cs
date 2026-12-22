using static DeepExtensions.SourceGenerators.DeepExtensionsGenerator;

namespace DeepExtensions.SourceGenerators.Features;

internal class DeepMapFeature : DeepFeatureBase
{
    private readonly INamedTypeSymbol deepMapAttribute;
    private readonly INamedTypeSymbol deepMapIgnoreAttribute;
    private readonly INamedTypeSymbol deepMapPropertyAttribute;
    private readonly INamedTypeSymbol deepMapListPropertyAttribute;

    public DeepMapFeature(GeneratorContext context, string featureName, DeepFeatureTypes featureType) : base(context, featureName, featureType)
    {
        deepMapAttribute = Compilation.GetTypeByMetadataName("DeepExtensions.DeepMapAttribute")!;
        deepMapPropertyAttribute = Compilation.GetTypeByMetadataName("DeepExtensions.DeepMapPropertyAttribute")!;
        deepMapIgnoreAttribute = Compilation.GetTypeByMetadataName("DeepExtensions.DeepMapIgnoreAttribute")!;
        deepMapListPropertyAttribute = Compilation.GetTypeByMetadataName("DeepExtensions.DeepMapListPropertyAttribute")!;
    }

    public override void CollectClasses(List<INamedTypeSymbol> allClasses, Dictionary<INamedTypeSymbol, GenData> classCollection)
    {
        ClassCollector.Collect(allClasses, classCollection, Propagate.PropagateClassOnly, FeatureType, deepMapAttribute, deepMapIgnoreAttribute);


        //foreach (var cl in allClasses.Where(cl => cl.GetAttributes().Any(attr => SymbolEqualityComparer.Default.Equals(attr.AttributeClass, DeepMapAttribute))))
        //{
        //    // already in the collection with this flag
        //    if (Contains(classCollection, cl, DeepFeatureTypes.Map)) continue;

        //    // add to collection
        //    GetOrCreate(classCollection, cl).FeatureTypes |= DeepFeatureTypes.Map;
        //}
    }

    public override bool CheckForErrorsAndWarnings(INamedTypeSymbol cl, GenData data)
    {
        if (!IsPartial(cl))
        {
            var location = cl.Locations.FirstOrDefault() ?? Location.None;
            Context.ReportDiagnostic(Diagnostic.Create(DiagnosticDescriptors.DeepMapNoPartialModifieryError, location, cl.ToDisplayString()));
            return false;
        }
        return true;
    }

    public override void CreateBody(StringBuilder sb, INamedTypeSymbol cl, string className, bool hasLocalBaseClass)
    {
        var attr = GetAttribute(cl, deepMapAttribute!);
        string modelType = attr != null ? attr.ConstructorArguments.FirstOrDefault().Value?.ToString() ?? "" : string.Empty;
        INamedTypeSymbol? modelSymbol = Compilation.GetTypeByMetadataName(modelType);

        List<PropData> propertyList = [.. LoopOverProperties(cl, deepMapIgnoreAttribute)];
        // add constructor

        sb.Append(
            $$"""
            
                public readonly {{modelType}} Model;
                
                public {{className}}({{modelType}} model)
                {
                    Model = model;

            """);

        foreach (var p in propertyList)
        {
            var propAttr = GetAttribute(p.Prop, deepMapListPropertyAttribute);
            if (propAttr != null)
            {
                PropertyData propertyData = FindData(p.Prop, propAttr, modelSymbol);
                propertyData.DataType = DataType.Special;
                sb.AppendLine(CreateMapConstructorLine(propertyData));
            }
            else
            {
                propAttr = GetAttribute(p.Prop, deepMapPropertyAttribute);
                if (propAttr != null)
                {
                    PropertyData propertyData = FindData(p.Prop, propAttr, modelSymbol);
                    sb.AppendLine(CreateMapConstructorLine(propertyData));
                }
            }
        }

        sb.AppendLine(
            $$"""
                    Initialize(model);
                }

                partial void Initialize({{modelType}} model);

            """);

        foreach (var p in propertyList)
        {
            var propAttr = GetAttribute(p.Prop, deepMapListPropertyAttribute);
            if (propAttr != null)
            {
                PropertyData propertyData = FindData(p.Prop, propAttr, modelSymbol);
                propertyData.DataType = DataType.Special;
                sb.AppendLine(CreateMapSetterMethods(propertyData));
            }
            else
            {
                propAttr = GetAttribute(p.Prop, deepMapPropertyAttribute);
                if (propAttr != null)
                {
                    PropertyData propertyData = FindData(p.Prop, propAttr, modelSymbol);
                    sb.AppendLine(CreateMapSetterMethods(propertyData));
                }
            }
        }
    }

    public string CreateMapConstructorLine(PropertyData propertyData)
    {
        return //$"        // {propertyData.DataType}: vmName: {propertyData.ViewModelPropertyName} vmType: {propertyData.ViewModelPropertyType.TrimEnd('?')} mName: {propertyData.ModelPropertyName} mType: {propertyData.ModelPropertyType.TrimEnd('?')} converter: {propertyData.Converter}\r\n" +
            propertyData.DataType switch
            {
                DataType.Error => string.Empty,
                DataType.Simple =>
                    $"        {propertyData.ViewModelPropertyName} = model.{propertyData.ModelPropertyName};",
                DataType.Model =>
                    $"        {propertyData.ViewModelPropertyName} = model.{propertyData.ModelPropertyName} != null ? new {propertyData.ViewModelPropertyType.TrimEnd('?')}(model.{propertyData.ModelPropertyName}) : new {propertyData.ViewModelPropertyType.TrimEnd('?')}(new ());",
                DataType.List =>
                    $$"""
                                {{propertyData.ViewModelPropertyName}} = [.. model.{{propertyData.ModelPropertyName}}];
                                {{propertyData.ViewModelPropertyName}}.CollectionChanged += On{{propertyData.ViewModelPropertyName}}CollectionChanged;
                        """,
                DataType.Special =>
                    $$"""
                                {{propertyData.ViewModelPropertyName}} = [.. (model ?? []).Select(m => new {{propertyData.ViewModelPropertyType.TrimEnd('?')}}(m))];
                                {{propertyData.ViewModelPropertyName}}.CollectionChanged += On{{propertyData.ViewModelPropertyName}}CollectionChanged;
                        """,
                DataType.ModelList =>
                      $$"""
                                {{propertyData.ViewModelPropertyName}} = [.. (model.{{propertyData.ModelPropertyName}} ?? []).Select(m => new {{propertyData.ViewModelPropertyType.TrimEnd('?')}}(m))];
                                {{propertyData.ViewModelPropertyName}}.CollectionChanged += On{{propertyData.ViewModelPropertyName}}CollectionChanged;
                        """,
                DataType.ConverterFunc =>
                    $"        {propertyData.ViewModelPropertyName} = Get{propertyData.Converter}(model.{propertyData.ModelPropertyName});",
                DataType.ConverterClass =>
                    $"        {propertyData.ViewModelPropertyName} = ({propertyData.ViewModelPropertyType.TrimEnd('?')})(new {propertyData.Converter}()).Convert(model.{propertyData.ModelPropertyName});",
                _ => throw new ArgumentOutOfRangeException(nameof(propertyData.DataType), propertyData.DataType, null)
            };
    }

    public string CreateMapSetterMethods(PropertyData propertyData)
    {
        return //$"    // {propertyData.DataType}: vmName: {propertyData.ViewModelPropertyName} vmType: {propertyData.ViewModelPropertyType} mName: {propertyData.ModelPropertyName} mType: {propertyData.ModelPropertyType} converter: {propertyData.Converter}\r\n" +
            propertyData.DataType switch
            {
                DataType.Error => string.Empty,
                DataType.Simple =>
                    $$"""
                            partial void On{{propertyData.ViewModelPropertyName}}Changed({{propertyData.ViewModelPropertyType}} value)
                            {
                                Model.{{propertyData.ModelPropertyName}} = value;
                            }

                        """,
                DataType.Model =>
                    $$"""
                            partial void On{{propertyData.ViewModelPropertyName}}Changed({{propertyData.ViewModelPropertyType}} value)
                            {
                                Model.{{propertyData.ModelPropertyName}} = value.Model;
                            }

                        """,
                DataType.List =>
                    $$"""
                            private void On{{propertyData.ViewModelPropertyName}}CollectionChanged(object? sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
                            {
                                Model.{{propertyData.ModelPropertyName}} ??= [];
                                switch (e.Action)
                                {
                                case System.Collections.Specialized.NotifyCollectionChangedAction.Add when e.NewItems != null:
                                    int index = e.NewStartingIndex;
                                    foreach ({{propertyData.ViewModelPropertyType}} item in e.NewItems)
                                    {
                                        Model.{{propertyData.ModelPropertyName}}.Insert(index++, item);
                                    }
                                    break;
                                case System.Collections.Specialized.NotifyCollectionChangedAction.Remove when e.OldItems != null:
                                    foreach ({{propertyData.ViewModelPropertyType}} item in e.OldItems)
                                    {
                                         Model.{{propertyData.ModelPropertyName}}.Remove(item);
                                    }
                                    break;
                                case System.Collections.Specialized.NotifyCollectionChangedAction.Move:
                                    var modelToMove =  Model.{{propertyData.ModelPropertyName}}[e.OldStartingIndex];
                                    Model.{{propertyData.ModelPropertyName}}.RemoveAt(e.OldStartingIndex);
                                    Model.{{propertyData.ModelPropertyName}}.Insert(e.NewStartingIndex, modelToMove);
                                    break;
                                case System.Collections.Specialized.NotifyCollectionChangedAction.Replace when e.NewItems != null:
                                    int replaceIndex = e.NewStartingIndex;
                                    foreach ({{propertyData.ViewModelPropertyType}} item in e.NewItems)
                                    {
                                        Model.{{propertyData.ModelPropertyName}}[replaceIndex++] = item;
                                    }
                                    break;
                                case System.Collections.Specialized.NotifyCollectionChangedAction.Reset:
                                    Model.{{propertyData.ModelPropertyName}}.Clear();
                                    foreach ({{propertyData.ViewModelPropertyType}} item in {{propertyData.ViewModelPropertyName}})
                                    {
                                        Model.{{propertyData.ModelPropertyName}}.Add(item);
                                    }
                                    break;
                                }   
                            }
                         """,
                DataType.Special =>
                    $$"""
                             private void On{{propertyData.ViewModelPropertyName}}CollectionChanged(object? sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
                             {
                                 switch (e.Action)
                                 {
                                 case System.Collections.Specialized.NotifyCollectionChangedAction.Add when e.NewItems != null:
                                     int index = e.NewStartingIndex;
                                     foreach ({{propertyData.ViewModelPropertyType}} vm in e.NewItems)
                                     {
                                         Model.Insert(index++, vm.Model);
                                     }
                                     break;
                                 case System.Collections.Specialized.NotifyCollectionChangedAction.Remove when e.OldItems != null:
                                     foreach ({{propertyData.ViewModelPropertyType}} vm in e.OldItems)
                                     {
                                          Model.Remove(vm.Model);
                                     }
                                     break;
                                 case System.Collections.Specialized.NotifyCollectionChangedAction.Move:
                                     var modelToMove =  Model[e.OldStartingIndex];
                                     Model.RemoveAt(e.OldStartingIndex);
                                     Model.Insert(e.NewStartingIndex, modelToMove);
                                     break;
                                 case System.Collections.Specialized.NotifyCollectionChangedAction.Replace when e.NewItems != null:
                                     int replaceIndex = e.NewStartingIndex;
                                     foreach ({{propertyData.ViewModelPropertyType}} vm in e.NewItems)
                                     {
                                         Model[replaceIndex++] = vm.Model;
                                     }
                                     break;
                                 case System.Collections.Specialized.NotifyCollectionChangedAction.Reset:
                                     Model.Clear();
                                     foreach ({{propertyData.ViewModelPropertyType}} vm in {{propertyData.ViewModelPropertyName}})
                                     {
                                         Model.Add(vm.Model);
                                     }
                                     break;
                                 }   
                             }
                        """,
                DataType.ModelList =>
                        $$"""
                             private void On{{propertyData.ViewModelPropertyName}}CollectionChanged(object? sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
                             {
                                Model.{{propertyData.ModelPropertyName}} ??= [];
                                 switch (e.Action)
                                 {
                                 case System.Collections.Specialized.NotifyCollectionChangedAction.Add when e.NewItems != null:
                                     int index = e.NewStartingIndex;
                                     foreach ({{propertyData.ViewModelPropertyType}} vm in e.NewItems)
                                     {
                                         Model.{{propertyData.ModelPropertyName}}.Insert(index++, vm.Model);
                                     }
                                     break;
                                 case System.Collections.Specialized.NotifyCollectionChangedAction.Remove when e.OldItems != null:
                                     foreach ({{propertyData.ViewModelPropertyType}} vm in e.OldItems)
                                     {
                                          Model.{{propertyData.ModelPropertyName}}.Remove(vm.Model);
                                     }
                                     break;
                                 case System.Collections.Specialized.NotifyCollectionChangedAction.Move:
                                     var modelToMove =  Model.{{propertyData.ModelPropertyName}}[e.OldStartingIndex];
                                     Model.{{propertyData.ModelPropertyName}}.RemoveAt(e.OldStartingIndex);
                                     Model.{{propertyData.ModelPropertyName}}.Insert(e.NewStartingIndex, modelToMove);
                                     break;
                                 case System.Collections.Specialized.NotifyCollectionChangedAction.Replace when e.NewItems != null:
                                     int replaceIndex = e.NewStartingIndex;
                                     foreach ({{propertyData.ViewModelPropertyType}} vm in e.NewItems)
                                     {
                                         Model.{{propertyData.ModelPropertyName}}[replaceIndex++] = vm.Model;
                                     }
                                     break;
                                 case System.Collections.Specialized.NotifyCollectionChangedAction.Reset:
                                     Model.{{propertyData.ModelPropertyName}}.Clear();
                                     foreach ({{propertyData.ViewModelPropertyType}} vm in {{propertyData.ViewModelPropertyName}})
                                     {
                                         Model.{{propertyData.ModelPropertyName}}.Add(vm.Model);
                                     }
                                     break;
                                 }   
                             }
                         """,
                DataType.ConverterFunc =>
                    $$"""
                            partial void On{{propertyData.ViewModelPropertyName}}Changed({{propertyData.ViewModelPropertyType}} value)
                            {
                                Model.{{propertyData.ModelPropertyName}} = Set{{propertyData.Converter}}(value);
                            }
                        """,
                DataType.ConverterClass =>
                    $$"""
                            partial void On{{propertyData.ViewModelPropertyName}}Changed({{propertyData.ViewModelPropertyType}} value)
                            {
                                Model.{{propertyData.ModelPropertyName}} = ({{propertyData.ModelPropertyType}})new {{propertyData.Converter}}().ConvertBack({{propertyData.ViewModelPropertyName}});
                            }
                        """,
                _ => throw new ArgumentOutOfRangeException(nameof(propertyData.DataType), propertyData.DataType, null)
            };
    }
    public enum DataType { Error, Simple, Model, List, Special, ModelList, ConverterFunc, ConverterClass }

    public DataType GetDataType(IPropertySymbol prop, AttributeData propAttr)
    {
        if (HasNamedArgument(propAttr, "Converter"))
        {
            return DataType.ConverterFunc;
        }
        else if (HasNamedArgument(propAttr, "ConverterType"))
        {
            return DataType.ConverterClass;
        }
        else if (IsObservableCollection(prop.Type))
        {
            var innerType = GetInnerType(prop.Type)!;
            if (ImplementsInterface(innerType, "System.ComponentModel.INotifyPropertyChanged"))
            {
                // type is a ViewModel type, because it implements INotifyPropertyChanged
                return DataType.ModelList;
            }
            else
            {
                return DataType.List;
            }
        }
        else
        {
            if (ImplementsInterface(prop.Type, "System.ComponentModel.INotifyPropertyChanged"))
            {
                return DataType.Model;
            }
            else
            {
                return DataType.Simple;
            }
        }
    }

    public struct PropertyData
    {
        public DataType DataType { get; set; }
        public string ViewModelPropertyName { get; set; }
        public string ViewModelPropertyType { get; set; }
        public string ModelPropertyName { get; set; }
        public string ModelPropertyType { get; set; }
        public string? Converter { get; set; }
    }

    private PropertyData FindData(IPropertySymbol prop, AttributeData propAttr, INamedTypeSymbol? modelSymbol)
    {
        DataType dataType = GetDataType(prop, propAttr);
        string viewModelPropertyName = prop.Name;
        string viewModelPropertyType = IsObservableCollection(prop.Type) ? GetInnerType(prop.Type)!.ToDisplayString() : prop.Type.ToDisplayString();

        string modelPropertyName = propAttr.ConstructorArguments.FirstOrDefault().Value?.ToString() ?? prop.Name;
        //string modelPropertyType = modelSymbol?.GetMembers(modelPropertyName).OfType<IPropertySymbol>().FirstOrDefault()?.Type.ToDisplayString()!;
        string modelPropertyType = GetPropertyTypeRecursive(modelSymbol!, modelPropertyName);

        //string test = modelSymbol?.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat) ?? "null";
        //debugString += $"\r\n    //{modelPropertyName} = {modelPropertyType} -------- {test}";

        string? converterName = GetNamedArgument(propAttr, "Converter")?.Value.Value as string ?? null;
        string? converterClassName = null; // = GetNamedArgument(propAttr, "ConverterType")?.Value.ToString() ?? null;

        var converterArgument = GetNamedArgument(propAttr, "ConverterType");
        if (converterArgument.HasValue && converterArgument.Value.Value.Value is ITypeSymbol typeSymbol)
        {
            // 3. Den vollständig qualifizierten Namen ermitteln
            converterClassName = typeSymbol.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat);
        }

        return new PropertyData
        {
            DataType = dataType,
            ViewModelPropertyName = viewModelPropertyName,
            ViewModelPropertyType = viewModelPropertyType,
            ModelPropertyName = modelPropertyName,
            ModelPropertyType = modelPropertyType,
            Converter = converterName ?? converterClassName
        };
    }

    public string GetPropertyTypeRecursive(ITypeSymbol symbol, string propertyName)
    {
        var currentSymbol = symbol;

        // Schleife wandert die Vererbungskette nach oben (bis zu Object)
        while (currentSymbol != null)
        {
            var property = currentSymbol.GetMembers(propertyName).OfType<IPropertySymbol>().FirstOrDefault();
            if (property != null)
            {
                return property.Type.ToDisplayString();
            }

            // Eine Ebene nach oben in der Vererbung gehen
            currentSymbol = currentSymbol.BaseType;
        }

        return string.Empty;
    }

    public bool IsObservableCollection(ITypeSymbol symbol) => symbol is INamedTypeSymbol namedType && namedType.IsGenericType && namedType.OriginalDefinition.ToDisplayString() == "System.Collections.ObjectModel.ObservableCollection<T>";

    public ITypeSymbol? GetInnerType(ITypeSymbol symbol, int index = 0)
    {
        if (symbol is INamedTypeSymbol named && named.TypeArguments.Length > index)
        {
            var arg = named.TypeArguments[index];
            // If the symbol is an unbound generic (type parameter) there's no concrete inner type:
            if (arg is ITypeParameterSymbol)
                return null;
            return arg;
        }

        if (symbol is IArrayTypeSymbol arr)
            return arr.ElementType;

        if (symbol is IPointerTypeSymbol ptr)
            return ptr.PointedAtType;
        return null;
    }

    public bool ImplementsInterface(ITypeSymbol symbol, string interfaceFullyQualifiedName)
    {
        if (symbol.AllInterfaces.Any(i => i.ToDisplayString() == interfaceFullyQualifiedName))
        {
            return true;
        }

        if (symbol is INamedTypeSymbol namedType && namedType.ToDisplayString() == interfaceFullyQualifiedName)
        {
            return true;
        }
        return false;
    }

    public bool HasNamedArgument(AttributeData data, string name) => data.NamedArguments.Any(a => a.Key == name);

    public KeyValuePair<string, TypedConstant>? GetNamedArgument(AttributeData data, string name) => data.NamedArguments.FirstOrDefault(a => a.Key == name);

}
