using GeneratorTests.DeepReset.Models;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace GeneratorTests.DeepReset;

[TestClass]
public class DeepResetTests
{
    [TestMethod]
    public void DeepReset_ResetsAllPropertiesAndRespectsNullabilityAndAttributes()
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
            BaseLeafNull = new ResetLeafModel
            {
                Name = "ModifiedBaseLeafNull",
                Value = 33.3,
                NameX = "KeepBaseLeafNullName",
                ValueX = 44.4
            },
            BaseLeaveList = [new ResetLeafModel { Name = "BaseListItem" }],
            BaseLeaveArray = [new ResetLeafModel { Name = "BaseArrItem" }],

            // Main Value properties
            Name = "ModifiedMain",
            NullableName = "ModifiedNullableMain",
            Value = 123.45,
            NullableValue = 67.89,

            // Main Value Arrays
            ValueArray = [1.0, 2.0],
            ValueNullableArray = [3.0, 4.0],
            NullableValueArray = [5.0, null],
            NullableValueNullableArray = [6.0, null],

            // Main Value Lists
            ValueList = [10.0, 20.0],
            ValueNullableList = [30.0, 40.0],
            NullableValueList = [50.0, null],
            NullableValueNullableList = [60.0, null],

            // Main Reference properties
            Leaf = new ResetLeafModel
            {
                Name = "ModifiedLeaf",
                Value = 55.5,
                NameX = "KeepLeafName",
                ValueX = 66.6
            },
            NullableLeaf = new ResetLeafModel
            {
                Name = "ModifiedNullableLeaf",
                Value = 77.7,
                NameX = "KeepNullableLeafName",
                ValueX = 88.8
            },

            // Main Reference Arrays
            LeaveArray = [new ResetLeafModel { Name = "Arr1" }],
            LeaveNullableArray = [new ResetLeafModel { Name = "Arr2" }],
            NullableLeaveArray = [new ResetLeafModel { Name = "Arr3" }, null],
            NullableLeaveNullableArray = [new ResetLeafModel { Name = "Arr4" }, null],

            // Main Reference Lists
            LeaveList = [new ResetLeafModel { Name = "List1" }],
            LeaveNullableList = [new ResetLeafModel { Name = "List2" }],
            NullableLeaveList = [new ResetLeafModel { Name = "List3" }, null],
            NullableLeaveNullableList = [new ResetLeafModel { Name = "List4" }, null],

            // Ignored properties
            NameX = "KeepMainName",
            ValueX = 77.7,

            // Custom [DeepResetProperty] overrides
            DefaultName = "OverriddenName",
            DefaultValue = 1.23,
            DefaultValueArray = [9.9, 8.8]
        };

        var originalBaseLeafRef = model.BaseLeaf;
        var originalBaseLeafNullRef = model.BaseLeafNull;
        var originalLeafRef = model.Leaf;
        var originalNullableLeafRef = model.NullableLeaf;

        // Act
        model.DeepReset();

        // Assert - Base class values & collections
        Assert.IsNull(model.BaseName);
        Assert.AreEqual(0.0, model.BaseValue);
        Assert.AreEqual("KeepBaseName", model.BaseNameX);
        Assert.AreEqual(99.9, model.BaseValueX);
        Assert.IsEmpty(model.BaseLeaveList);
        Assert.IsEmpty(model.BaseLeaveArray);

        // Assert - Base nested references (stay same instance, inner values reset)
        Assert.AreSame(originalBaseLeafRef, model.BaseLeaf);
        Assert.IsNull(model.BaseLeaf.Name);
        Assert.AreEqual(0.0, model.BaseLeaf.Value);
        Assert.AreEqual("KeepBaseLeafName", model.BaseLeaf.NameX);
        Assert.AreEqual(22.2, model.BaseLeaf.ValueX);

        Assert.AreSame(originalBaseLeafNullRef, model.BaseLeafNull);
        Assert.IsNull(model.BaseLeafNull!.Name);
        Assert.AreEqual(0.0, model.BaseLeafNull.Value);
        Assert.AreEqual("KeepBaseLeafNullName", model.BaseLeafNull.NameX);
        Assert.AreEqual(44.4, model.BaseLeafNull.ValueX);

        // Assert - Main Value properties
        Assert.IsNull(model.Name);
        Assert.IsNull(model.NullableName);
        Assert.AreEqual(0.0, model.Value);
        Assert.IsNull(model.NullableValue);

        // Assert - Main Value Arrays (non-nullable => [], nullable => null)
        Assert.IsEmpty(model.ValueArray);
        Assert.IsNull(model.ValueNullableArray);
        Assert.IsEmpty(model.NullableValueArray);
        Assert.IsNull(model.NullableValueNullableArray);

        // Assert - Main Value Lists (non-nullable => Clear(), nullable => null)
        Assert.IsEmpty(model.ValueList);
        Assert.IsNull(model.ValueNullableList);
        Assert.IsEmpty(model.NullableValueList);
        Assert.IsNull(model.NullableValueNullableList);

        // Assert - Main Reference properties (?.DeepReset)
        Assert.AreSame(originalLeafRef, model.Leaf);
        Assert.IsNull(model.Leaf.Name);
        Assert.AreEqual(0.0, model.Leaf.Value);
        Assert.AreEqual("KeepLeafName", model.Leaf.NameX);
        Assert.AreEqual(66.6, model.Leaf.ValueX);

        Assert.AreSame(originalNullableLeafRef, model.NullableLeaf);
        Assert.IsNull(model.NullableLeaf!.Name);
        Assert.AreEqual(0.0, model.NullableLeaf.Value);
        Assert.AreEqual("KeepNullableLeafName", model.NullableLeaf.NameX);
        Assert.AreEqual(88.8, model.NullableLeaf.ValueX);

        // Assert - Main Reference Arrays (non-nullable => [], nullable => null)
        Assert.IsEmpty(model.LeaveArray);
        Assert.IsNull(model.LeaveNullableArray);
        Assert.IsEmpty(model.NullableLeaveArray);
        Assert.IsNull(model.NullableLeaveNullableArray);

        // Assert - Main Reference Lists (non-nullable => Clear(), nullable => null)
        Assert.IsEmpty(model.LeaveList);
        Assert.IsNull(model.LeaveNullableList);
        Assert.IsEmpty(model.NullableLeaveList);
        Assert.IsNull(model.NullableLeaveNullableList);

        // Assert - Ignored properties remain untouched
        Assert.AreEqual("KeepMainName", model.NameX);
        Assert.AreEqual(77.7, model.ValueX);

        // Assert - [DeepResetProperty] overrides
        Assert.AreEqual("Default", model.DefaultName);
        Assert.AreEqual(9.9, model.DefaultValue);
        CollectionAssert.AreEqual(new[] { 4.6, 1.3, 4.7 }, model.DefaultValueArray);
    }

    [TestMethod]
    public void DeepReset_WhenNullableReferencesAreNull_DoesNotThrow()
    {
        // Arrange
        var model = new ResetMainModel
        {
            BaseLeafNull = null,
            NullableName = null,
            NullableValue = null,
            ValueNullableArray = null,
            NullableValueNullableArray = null,
            ValueNullableList = null,
            NullableValueNullableList = null,
            NullableLeaf = null,
            LeaveNullableArray = null,
            NullableLeaveNullableArray = null,
            LeaveNullableList = null,
            NullableLeaveNullableList = null,
            DefaultValueArray = null
        };

        // Act
        model.DeepReset();

        // Assert
        Assert.IsNull(model.BaseLeafNull);
        Assert.IsNull(model.NullableLeaf);
        Assert.IsNull(model.ValueNullableArray);
        Assert.IsNull(model.ValueNullableList);
        Assert.IsNull(model.LeaveNullableArray);
        Assert.IsNull(model.LeaveNullableList);
        Assert.AreSequenceEqual(new[] { 4.6, 1.3, 4.7 }, model.DefaultValueArray);
    }

    [TestMethod]
    public void DeepReset_CalledViaBaseClassReference_ResetsDerivedPropertiesPolymorphically()
    {
        // Arrange
        var derived = new ResetMainModel
        {
            BaseName = "BaseModified",
            Name = "DerivedModified",
            NullableValue = 99.9,
            DefaultValue = 12.34
        };
        ResetBaseModel baseRef = derived;

        // Act
        baseRef.DeepReset();

        // Assert
        Assert.IsNull(derived.BaseName);
        Assert.IsNull(derived.Name);
        Assert.IsNull(derived.NullableValue);
        Assert.AreEqual(9.9, derived.DefaultValue);
    }

    [TestMethod]
    public void DeepReset_CreatesFreshArrayInstanceForDefaultValueArray()
    {
        // Arrange
        var model = new ResetMainModel();
        model.DeepReset();

        // Act
        model.DefaultValueArray![0] = 999.9;
        model.DeepReset();

        // Assert
        Assert.AreSequenceEqual(new[] { 4.6, 1.3, 4.7 }, model.DefaultValueArray);
    }
}
