using DeepExtensionsGeneratorUnitTests.DeepReset.Models;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace DeepExtensionsGeneratorUnitTests.DeepReset;

[TestClass]
public class DeepResetTests
{
    private static ResetMainModel CreatePopulatedModel()
    {
        return new ResetMainModel
        {
            // BaseModel properties
            BaseName = "ModifiedBase",
            BaseValue = 10.5,
            BaseLeaf = new ResetLeafModel { Name = "BaseLeaf", Value = 1.1, NameX = "KeepBaseLeafX", ValueX = 99.0 },
            BaseLeafNull = new ResetLeafModel { Name = "BaseLeafNull", Value = 2.2 },
            BaseLeaveList = [new ResetLeafModel { Name = "BaseList1", Value = 3.3 }],
            BaseLeaveArray = [new ResetLeafModel { Name = "BaseArray1", Value = 4.4 }],
            BaseNameX = "KeepBaseNameX",
            BaseValueX = 100.0,

            // MainModel primitive & nullable properties
            Name = "ModifiedMain",
            NullableName = "ModifiedNullableMain",
            Value = 42.0,
            NullableValue = 84.0,

            // Nested objects
            Leaf = new ResetLeafModel { Name = "Leaf1", Value = 5.5, NameX = "KeepLeafX", ValueX = 88.0 },
            NullableLeaf = new ResetLeafModel { Name = "NullableLeaf1", Value = 6.6 },

            // Arrays
            LeaveArray = [new ResetLeafModel { Name = "Arr1", Value = 7.7 }],
            LeaveNullableArray = [new ResetLeafModel { Name = "NullArr1", Value = 8.8 }],
            NullableLeaveArray = [null, new ResetLeafModel { Name = "ArrNullItem", Value = 9.9 }],
            NullableLeaveNullableArray = [new ResetLeafModel { Name = "NullNullArr", Value = 10.1 }],

            // Lists
            LeaveList = [new ResetLeafModel { Name = "List1", Value = 11.1 }],
            LeaveNullableList = [new ResetLeafModel { Name = "NullList1", Value = 12.2 }],
            NullableLeaveList = [new ResetLeafModel { Name = "ListNullItem", Value = 13.3 }, null],
            NullableLeaveNullableList = [null, new ResetLeafModel { Name = "NullNullList", Value = 14.4 }],

            // Ignored properties
            NameX = "KeepMainNameX",
            ValueX = 999.9,

            // Custom default value properties
            DefaultName = "OverriddenDefaultName",
            DefaultValue = 123.45
        };
    }

    [TestMethod]
    public void DeepReset_PrimitivesAndNullables_ResetsToDefaultValues()
    {
        // Arrange
        var model = CreatePopulatedModel();

        // Act
        model.DeepReset();

        // Assert - MainModel primitives
        Assert.AreEqual("", model.Name);
        Assert.IsNull(model.NullableName);
        Assert.AreEqual(0.0, model.Value);
        Assert.IsNull(model.NullableValue);

        // Assert - BaseModel primitives
        Assert.AreEqual("", model.BaseName);
        Assert.AreEqual(0.0, model.BaseValue);
    }

    [TestMethod]
    public void DeepReset_CustomResetProperties_ResetsToConfiguredAttributeValues()
    {
        // Arrange
        var model = CreatePopulatedModel();

        // Act
        model.DeepReset();

        // Assert - Verify [DeepResetProperty] values are applied
        Assert.AreEqual("Default", model.DefaultName);
        Assert.AreEqual(9.9, model.DefaultValue);
    }

    [TestMethod]
    public void DeepReset_IgnoredProperties_RetainsOriginalValues()
    {
        // Arrange
        var model = CreatePopulatedModel();

        // Act
        model.DeepReset();

        // Assert - Verify [DeepResetIgnore] properties on MainModel
        Assert.AreEqual("KeepMainNameX", model.NameX);
        Assert.AreEqual(999.9, model.ValueX);

        // Assert - Verify [DeepResetIgnore] properties on BaseModel
        Assert.AreEqual("KeepBaseNameX", model.BaseNameX);
        Assert.AreEqual(100.0, model.BaseValueX);

        // Assert - Verify [DeepResetIgnore] properties on nested Leaf objects
        Assert.AreEqual("KeepLeafX", model.Leaf.NameX);
        Assert.AreEqual(88.0, model.Leaf.ValueX);
        Assert.AreEqual("KeepBaseLeafX", model.BaseLeaf.NameX);
        Assert.AreEqual(99.0, model.BaseLeaf.ValueX);
    }

    [TestMethod]
    public void DeepReset_NestedLeafObjects_ResetsPropertiesAndNullables()
    {
        // Arrange
        var model = CreatePopulatedModel();

        // Act
        model.DeepReset();

        // Assert - Non-nullable nested objects are recursively reset
        Assert.IsNotNull(model.Leaf);
        Assert.AreEqual("", model.Leaf.Name);
        Assert.AreEqual(0.0, model.Leaf.Value);

        Assert.IsNotNull(model.BaseLeaf);
        Assert.AreEqual("", model.BaseLeaf.Name);
        Assert.AreEqual(0.0, model.BaseLeaf.Value);

        // Assert - Nullable nested objects are reset to null
        Assert.IsNull(model.NullableLeaf);
        Assert.IsNull(model.BaseLeafNull);
    }

    [TestMethod]
    public void DeepReset_Arrays_ResetsOrClearsAccordingToNullability()
    {
        // Arrange
        var model = CreatePopulatedModel();

        // Act
        model.DeepReset();

        // Assert - Non-nullable arrays are reset to empty arrays
        Assert.IsNotNull(model.LeaveArray);
        Assert.IsEmpty(model.LeaveArray);

        Assert.IsNotNull(model.NullableLeaveArray);
        Assert.IsEmpty(model.NullableLeaveArray);

        Assert.IsNotNull(model.BaseLeaveArray);
        Assert.IsEmpty(model.BaseLeaveArray);

        // Assert - Nullable arrays are reset to null (or empty depending on initializer behavior)
        // Adjust if your generator resets initialized nullable properties to their initializer instead of null
        Assert.IsNull(model.LeaveNullableArray);
        Assert.IsNotNull(model.NullableLeaveNullableArray);
        Assert.IsEmpty(model.NullableLeaveNullableArray);
    }

    [TestMethod]
    public void DeepReset_Lists_ResetsOrClearsAccordingToNullability()
    {
        // Arrange
        var model = CreatePopulatedModel();

        // Act
        model.DeepReset();

        // Assert - Non-nullable lists are cleared/empty
        Assert.IsNotNull(model.LeaveList);
        Assert.IsEmpty(model.LeaveList);

        Assert.IsNotNull(model.NullableLeaveList);
        Assert.IsEmpty(model.NullableLeaveList);

        Assert.IsNotNull(model.BaseLeaveList);
        Assert.IsEmpty(model.BaseLeaveList);

        // Assert - Initialized nullable list vs uninitialized nullable list
        Assert.IsNotNull(model.LeaveNullableList);
        Assert.IsEmpty(model.LeaveNullableList);
        Assert.IsNull(model.NullableLeaveNullableList);
    }
}
