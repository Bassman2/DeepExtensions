using GeneratorNoNullableTests.DeepEqual.Models;

namespace GeneratorNoNullableTests.DeepEqual;

[TestClass]
public class DeepEqualNoNullableTests
{
    private static EqualMainModel CreatePopulatedModel()
    {
        return new EqualMainModel
        {
            // Base
            BaseName = "Base",
            BaseValue = 1.5,
            BaseLeaf = new EqualLeafModel { Name = "BaseLeaf", Value = 2.5, NameX = "Ignore1", ValueX = 99 },
            BaseLeafList = [new EqualLeafModel { Name = "BaseList1", Value = 4.5 }],
            BaseLeafArray = [new EqualLeafModel { Name = "BaseArr1", Value = 5.5 }],
            BaseNameX = "BaseIgnore",
            BaseValueX = 111,

            // Value
            Name = "Main",
            Value = 10.0,
            ValueArray = [1.0, 2.0],
            ValueList = [7.0, 8.0],

            // Reference
            Leaf = new EqualLeafModel { Name = "Leaf", Value = 30.0, NameX = "Ignore2", ValueX = 88 },
            LeafArray = [new EqualLeafModel { Name = "LeafArr1", Value = 50.0 }],
            LeafList = [new EqualLeafModel { Name = "LeafList1", Value = 90.0 }],

            // Ignore
            NameX = "MainIgnore",
            ValueX = 222
        };
    }

    [TestMethod]
    public void IsDeepEqual_SameReference_ReturnsTrue()
    {
        var model = CreatePopulatedModel();

        Assert.IsTrue(model.IsDeepEqual(model));
    }

    [TestMethod]
    public void IsDeepEqual_ComparedWithNull_ReturnsFalse()
    {
        var model = CreatePopulatedModel();

        Assert.IsFalse(model.IsDeepEqual(null));
    }

    [TestMethod]
    public void IsDeepEqual_DefaultInstances_ReturnsTrue()
    {
        var a = new EqualMainModel();
        var b = new EqualMainModel();

        Assert.IsTrue(a.IsDeepEqual(b));
    }

    [TestMethod]
    public void IsDeepEqual_DeepCopiedInstance_ReturnsTrue()
    {
        var original = CreatePopulatedModel();
        var copy = original.DeepCopy();

        Assert.IsTrue(original.IsDeepEqual(copy));
        Assert.IsTrue(copy.IsDeepEqual(original));
    }

    [TestMethod]
    public void IsDeepEqual_IgnoredPropertiesDiffer_ReturnsTrue()
    {
        var original = CreatePopulatedModel();
        var copy = original.DeepCopy();

        copy.BaseNameX = "ChangedBaseIgnore";
        copy.BaseValueX = -999;
        copy.NameX = "ChangedMainIgnore";
        copy.ValueX = -888;
        copy.Leaf.NameX = "ChangedLeafIgnore";
        copy.Leaf.ValueX = -777;
        copy.BaseLeaf.NameX = "ChangedBaseLeafIgnore";
        copy.BaseLeaf.ValueX = -666;

        Assert.IsTrue(original.IsDeepEqual(copy));
    }

    [TestMethod]
    public void IsDeepEqual_WhenAllReferencePropertiesAreNull_ReturnsTrueWithoutThrowing()
    {
        var a = new EqualMainModel
        {
            BaseName = null,
            BaseLeaf = null,
            BaseLeafList = null,
            BaseLeafArray = null,
            Name = null,
            ValueArray = null,
            ValueList = null,
            Leaf = null,
            LeafArray = null,
            LeafList = null
        };
        var b = a.DeepCopy();

        Assert.IsTrue(a.IsDeepEqual(b));
        Assert.IsTrue(b.IsDeepEqual(a));
    }

    [TestMethod]
    public void IsDeepEqual_OneReferencePropertyIsNullAndOtherIsNot_ReturnsFalse()
    {
        var a = CreatePopulatedModel();
        var b = a.DeepCopy();
        b.Leaf = null;

        Assert.IsFalse(a.IsDeepEqual(b));
        Assert.IsFalse(b.IsDeepEqual(a));
    }

    [TestMethod]
    public void IsDeepEqual_NullCollectionVsEmptyCollection_ReturnsFalse()
    {
        var a = CreatePopulatedModel();
        var b = a.DeepCopy();

        a.ValueList = null;
        b.ValueList = [];

        Assert.IsFalse(a.IsDeepEqual(b));
        Assert.IsFalse(b.IsDeepEqual(a));
    }

    [TestMethod]
    public void IsDeepEqual_CollectionWithNullElements_ReturnsTrueWhenEqualAndFalseWhenDifferent()
    {
        var a = CreatePopulatedModel();
        a.LeafList = [new EqualLeafModel { Name = "X", Value = 1 }, null];
        a.LeafArray = [null, new EqualLeafModel { Name = "Y", Value = 2 }];

        var b = a.DeepCopy();
        Assert.IsTrue(a.IsDeepEqual(b));

        b.LeafList = [new EqualLeafModel { Name = "X", Value = 1 }, new EqualLeafModel { Name = "Z", Value = 3 }];
        Assert.IsFalse(a.IsDeepEqual(b));
        Assert.IsFalse(b.IsDeepEqual(a));
    }

    [TestMethod]
    public void IsDeepEqual_CollectionLengthDiffers_ReturnsFalse()
    {
        var a = CreatePopulatedModel();
        var b = a.DeepCopy();

        b.ValueArray = [1.0, 2.0, 3.0];

        Assert.IsFalse(a.IsDeepEqual(b));
    }

    [TestMethod]
    public void IsDeepEqual_CollectionOrderDiffers_ReturnsFalse()
    {
        var a = CreatePopulatedModel();
        var b = a.DeepCopy();

        a.ValueList = [1.0, 2.0];
        b.ValueList = [2.0, 1.0];

        Assert.IsFalse(a.IsDeepEqual(b));
    }

    [TestMethod]
    public void IsDeepEqual_ValuePropertyDiffers_ReturnsFalse()
    {
        var a = CreatePopulatedModel();
        var b = a.DeepCopy();
        b.Value += 0.1;

        Assert.IsFalse(a.IsDeepEqual(b));
    }

    [TestMethod]
    public void IsDeepEqual_BasePropertyDiffers_ReturnsFalse()
    {
        var a = CreatePopulatedModel();
        var b = a.DeepCopy();
        b.BaseName = "DifferentBase";

        Assert.IsFalse(a.IsDeepEqual(b));
    }

    [TestMethod]
    public void IsDeepEqual_BaseNestedLeafDiffers_ReturnsFalse()
    {
        var a = CreatePopulatedModel();
        var b = a.DeepCopy();
        b.BaseLeaf.Value = 9999.0;

        Assert.IsFalse(a.IsDeepEqual(b));
    }

    [TestMethod]
    public void IsDeepEqual_NestedLeafInListDiffers_ReturnsFalse()
    {
        var a = CreatePopulatedModel();
        var b = a.DeepCopy();
        b.LeafList[0].Name = "ModifiedInList";

        Assert.IsFalse(a.IsDeepEqual(b));
    }

    [TestMethod]
    public void IsDeepEqual_CalledViaBaseClassReference_ComparesDerivedProperties()
    {
        var a = CreatePopulatedModel();
        var b = a.DeepCopy();

        EqualBaseModel baseA = a;
        EqualBaseModel baseB = b;

        Assert.IsTrue(baseA.IsDeepEqual(baseB));

        b.Name = "ChangedDerivedName";
        Assert.IsFalse(baseA.IsDeepEqual(baseB));
    }

    [TestMethod]
    public void IsDeepEqual_BaseInstanceComparedWithDerivedInstance_ReturnsFalse()
    {
        var derived = new EqualMainModel { BaseName = "Same", BaseValue = 1.0 };
        var baseOnly = new EqualBaseModel { BaseName = "Same", BaseValue = 1.0 };

        Assert.IsFalse(baseOnly.IsDeepEqual(derived));
        Assert.IsFalse(derived.IsDeepEqual(baseOnly));
    }
}

