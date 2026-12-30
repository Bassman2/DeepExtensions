using DeepExtensionsGeneratorNullableDisabledUnitTests.DeepReset.Models;

namespace DeepExtensionsGeneratorNullableDisabledUnitTests.DeepReset;

[TestClass]
public class DeepResetTests
{
    [TestMethod]
    public void DeepReset_ResetsAllPropertiesAndRespectsAttributes()
    {
        // Arrange
        var model = new ResetMainModel
        {
            // Base properties
            BaseName = "ModifiedBase",
            BaseValue = 42.5,
            BaseNameX = "KeepBaseName",
            BaseValueX = 99.9,
            BaseLeaf = new ResetLeafModel
            {
                Name = "ModifiedBaseLeaf",
                Value = 11.1,
                NameX = "KeepBaseLeafName",
                ValueX = 22.2
            },
            BaseLeaveList = [new ResetLeafModel { Name = "Item1" }],
            BaseLeaveArray = [new ResetLeafModel { Name = "Item2" }],

            // Main Value & Collection properties
            Name = "ModifiedMain",
            Value = 123.45,
            ValueArray = [1.0, 2.0, 3.0],
            ValueList = [10.0, 20.0],

            // Main Reference properties
            Leaf = new ResetLeafModel
            {
                Name = "ModifiedLeaf",
                Value = 55.5,
                NameX = "KeepLeafName",
                ValueX = 66.6
            },
            LeaveArray = [new ResetLeafModel { Name = "ArrItem" }],
            LeaveList = [new ResetLeafModel { Name = "ListItem" }],

            // Ignored properties
            NameX = "KeepMainName",
            ValueX = 77.7,

            // Custom [DeepResetProperty] overrides
            DefaultName = "OverriddenName",
            DefaultValue = 1.23,
            DefaultValueArray = [9.9, 8.8]
        };

        var originalLeafRef = model.Leaf;
        var originalBaseLeafRef = model.BaseLeaf;

        // Act
        model.DeepReset();

        // Assert - Base class values & collections
        Assert.IsNull(model.BaseName);
        Assert.AreEqual(0.0, model.BaseValue);
        Assert.AreEqual("KeepBaseName", model.BaseNameX);
        Assert.AreEqual(99.9, model.BaseValueX);
        Assert.IsEmpty(model.BaseLeaveList);
        Assert.IsEmpty(model.BaseLeaveArray);

        // Assert - Base nested reference (stays same instance, inner values reset)
        Assert.AreSame(originalBaseLeafRef, model.BaseLeaf);
        Assert.IsNull(model.BaseLeaf.Name);
        Assert.AreEqual(0.0, model.BaseLeaf.Value);
        Assert.AreEqual("KeepBaseLeafName", model.BaseLeaf.NameX);
        Assert.AreEqual(22.2, model.BaseLeaf.ValueX);

        // Assert - Main class values & collections
        Assert.IsNull(model.Name);
        Assert.AreEqual(0.0, model.Value);
        Assert.IsEmpty(model.ValueArray);
        Assert.IsEmpty(model.ValueList);

        // Assert - Main nested reference
        Assert.AreSame(originalLeafRef, model.Leaf);
        Assert.IsNull(model.Leaf.Name);
        Assert.AreEqual(0.0, model.Leaf.Value);
        Assert.AreEqual("KeepLeafName", model.Leaf.NameX);
        Assert.AreEqual(66.6, model.Leaf.ValueX);

        // Assert - Main reference collections
        Assert.IsEmpty(model.LeaveArray);
        Assert.IsEmpty(model.LeaveList);

        // Assert - Ignored properties remain untouched
        Assert.AreEqual("KeepMainName", model.NameX);
        Assert.AreEqual(77.7, model.ValueX);

        // Assert - [DeepResetProperty] overrides
        Assert.AreEqual("Default", model.DefaultName);
        Assert.AreEqual(9.9, model.DefaultValue);
        CollectionAssert.AreEqual(new[] { 4.6, 1.3, 4.7 }, model.DefaultValueArray);
    }

    [TestMethod]
    public void DeepReset_WhenReferencePropertiesAreNull_DoesNotThrow()
    {
        // Arrange
        var model = new ResetMainModel
        {
            BaseName = null,
            BaseLeaf = null,
            BaseLeaveList = null,
            BaseLeaveArray = null,
            Name = null,
            ValueArray = null,
            ValueList = null,
            Leaf = null,
            LeaveArray = null,
            LeaveList = null,
            DefaultName = null,
            DefaultValueArray = null
        };

        // Act
        model.DeepReset();

        // Assert
        Assert.IsNull(model.BaseLeaf);
        Assert.IsNull(model.Leaf);
        Assert.IsEmpty(model.ValueArray); // Arrays werden auf [] gesetzt
        Assert.IsNull(model.ValueList);   // Listen machen ?.Clear() und bleiben null
        Assert.AreEqual("Default", model.DefaultName);
        CollectionAssert.AreEqual(new[] { 4.6, 1.3, 4.7 }, model.DefaultValueArray);
    }

    [TestMethod]
    public void DeepReset_CalledViaBaseClassReference_ResetsDerivedPropertiesPolymorphically()
    {
        // Arrange
        var derived = new ResetMainModel
        {
            BaseName = "BaseModified",
            Name = "DerivedModified",
            DefaultValue = 12.34
        };
        ResetBaseModel baseRef = derived;

        // Act
        baseRef.DeepReset();

        // Assert
        Assert.IsNull(derived.BaseName);
        Assert.IsNull(derived.Name);
        Assert.AreEqual(9.9, derived.DefaultValue);
    }

    [TestMethod]
    public void DeepReset_CreatesFreshArrayInstanceForDefaultValueArray()
    {
        // Arrange
        var model = new ResetMainModel();
        model.DeepReset();

        // Act
        model.DefaultValueArray[0] = 999.9;
        model.DeepReset();

        // Assert
        CollectionAssert.AreEqual(new[] { 4.6, 1.3, 4.7 }, model.DefaultValueArray);
    }

    //[TestMethod]
    //public void DeepReset_ResetsAllPropertiesAndRespectsAttributes()
    //{
    //    // Arrange
    //    var model = new ResetMainModel
    //    {
    //        // Base properties
    //        BaseName = "ModifiedBase",
    //        BaseValue = 42.5,
    //        BaseNameX = "KeepBaseName",
    //        BaseValueX = 99.9,
    //        BaseLeaf = new ResetLeafModel
    //        {
    //            Name = "ModifiedBaseLeaf",
    //            Value = 11.1,
    //            NameX = "KeepBaseLeafName",
    //            ValueX = 22.2
    //        },
    //        BaseLeaveList = [new ResetLeafModel { Name = "Item1" }],
    //        BaseLeaveArray = [new ResetLeafModel { Name = "Item2" }],

    //        // Main Value & Collection properties
    //        Name = "ModifiedMain",
    //        Value = 123.45,
    //        ValueArray = [1.0, 2.0, 3.0],
    //        ValueList = [10.0, 20.0],

    //        // Main Reference properties
    //        Leaf = new ResetLeafModel
    //        {
    //            Name = "ModifiedLeaf",
    //            Value = 55.5,
    //            NameX = "KeepLeafName",
    //            ValueX = 66.6
    //        },
    //        LeaveArray = [new ResetLeafModel { Name = "ArrItem" }],
    //        LeaveList = [new ResetLeafModel { Name = "ListItem" }],

    //        // Ignored properties
    //        NameX = "KeepMainName",
    //        ValueX = 77.7,

    //        // Custom [DeepResetProperty] overrides
    //        DefaultName = "OverriddenName",
    //        DefaultValue = 1.23,
    //        DefaultValueArray = [9.9, 8.8]
    //    };

    //    var originalLeafRef = model.Leaf;
    //    var originalBaseLeafRef = model.BaseLeaf;

    //    // Act
    //    model.DeepReset();

    //    // Assert - Base class values & collections
    //    Assert.IsNull(model.BaseName);
    //    Assert.AreEqual(0.0, model.BaseValue);
    //    Assert.AreEqual("KeepBaseName", model.BaseNameX);
    //    Assert.AreEqual(99.9, model.BaseValueX);
    //    Assert.IsNull(model.BaseLeaveList);
    //    Assert.IsNull(model.BaseLeaveArray);

    //    // Assert - Base nested reference (stays same instance, inner values reset)
    //    Assert.AreSame(originalBaseLeafRef, model.BaseLeaf);
    //    Assert.IsNull(model.BaseLeaf.Name);
    //    Assert.AreEqual(0.0, model.BaseLeaf.Value);
    //    Assert.AreEqual("KeepBaseLeafName", model.BaseLeaf.NameX);
    //    Assert.AreEqual(22.2, model.BaseLeaf.ValueX);

    //    // Assert - Main class values & collections
    //    Assert.IsNull(model.Name);
    //    Assert.AreEqual(0.0, model.Value);
    //    Assert.IsNull(model.ValueArray);
    //    Assert.IsNull(model.ValueList);

    //    // Assert - Main nested reference
    //    Assert.AreSame(originalLeafRef, model.Leaf);
    //    Assert.IsNull(model.Leaf.Name);
    //    Assert.AreEqual(0.0, model.Leaf.Value);
    //    Assert.AreEqual("KeepLeafName", model.Leaf.NameX);
    //    Assert.AreEqual(66.6, model.Leaf.ValueX);

    //    // Assert - Main reference collections
    //    Assert.IsNull(model.LeaveArray);
    //    Assert.IsNull(model.LeaveList);

    //    // Assert - Ignored properties remain untouched
    //    Assert.AreEqual("KeepMainName", model.NameX);
    //    Assert.AreEqual(77.7, model.ValueX);

    //    // Assert - [DeepResetProperty] overrides
    //    Assert.AreEqual("Default", model.DefaultName);
    //    Assert.AreEqual(9.9, model.DefaultValue);
    //    CollectionAssert.AreEqual(new[] { 4.6, 1.3, 4.7 }, model.DefaultValueArray);
    //}

    //[TestMethod]
    //public void DeepReset_WhenReferencePropertiesAreNull_DoesNotThrow()
    //{
    //    // Arrange: Unter <Nullable>disable</Nullable> können alle Referenztypen null sein
    //    var model = new ResetMainModel
    //    {
    //        BaseName = null,
    //        BaseLeaf = null,
    //        BaseLeaveList = null,
    //        BaseLeaveArray = null,
    //        Name = null,
    //        ValueArray = null,
    //        ValueList = null,
    //        Leaf = null,
    //        LeaveArray = null,
    //        LeaveList = null,
    //        DefaultName = null,
    //        DefaultValueArray = null
    //    };

    //    // Act
    //    model.DeepReset();

    //    // Assert
    //    Assert.IsNull(model.BaseLeaf);
    //    Assert.IsNull(model.Leaf);
    //    Assert.IsNull(model.ValueArray);
    //    Assert.IsNull(model.ValueList);
    //    Assert.AreEqual("Default", model.DefaultName);
    //    CollectionAssert.AreEqual(new[] { 4.6, 1.3, 4.7 }, model.DefaultValueArray);
    //}

    //[TestMethod]
    //public void DeepReset_CalledViaBaseClassReference_ResetsDerivedPropertiesPolymorphically()
    //{
    //    // Arrange
    //    var derived = new ResetMainModel
    //    {
    //        BaseName = "BaseModified",
    //        Name = "DerivedModified",
    //        DefaultValue = 12.34
    //    };
    //    ResetBaseModel baseRef = derived;

    //    // Act
    //    baseRef.DeepReset();

    //    // Assert: Prüft, ob override statt new korrekt greift
    //    Assert.IsNull(derived.BaseName);
    //    Assert.IsNull(derived.Name);
    //    Assert.AreEqual(9.9, derived.DefaultValue);
    //}

    //[TestMethod]
    //public void DeepReset_CreatesFreshArrayInstanceForDefaultValueArray()
    //{
    //    // Arrange
    //    var model = new ResetMainModel();
    //    model.DeepReset();

    //    // Act: Array nachträglich manipulieren und erneut resetten
    //    model.DefaultValueArray[0] = 999.9;
    //    model.DeepReset();

    //    // Assert: Muss wieder den ursprünglichen Default-Wert haben
    //    CollectionAssert.AreEqual(new[] { 4.6, 1.3, 4.7 }, model.DefaultValueArray);
    //}

}
