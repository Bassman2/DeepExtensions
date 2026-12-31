using GeneratorTests.DeepDiff.Models;

namespace GeneratorTests.DeepDiff;

[TestClass]
public class DeepDiffTests
{
    private static DiffMainModel CreatePopulatedModel()
    {
        return new DiffMainModel
        {
            // Base
            BaseName = "Base",
            BaseValue = 1.5,
            BaseLeaf = new DiffLeafModel { Name = "BaseLeaf", Value = 2.5, NameX = "Ignore1", ValueX = 99 },
            BaseLeafNull = new DiffLeafModel { Name = "BaseLeafNull", Value = 3.5 },
            BaseLeafList = [new DiffLeafModel { Name = "BaseList1", Value = 4.5 }],
            BaseLeafArray = [new DiffLeafModel { Name = "BaseArr1", Value = 5.5 }],
            BaseNameX = "BaseIgnore",
            BaseValueX = 111,

            // Value
            Name = "Main",
            NullableName = "NullableMain",
            Value = 10.0,
            NullableValue = 20.0,
            ValueArray = [1.0, 2.0],
            ValueNullableArray = [3.0, 4.0],
            NullableValueArray = [5.0, null],
            NullableValueNullableArray = [null, 6.0],
            ValueList = [7.0, 8.0],
            ValueNullableList = [9.0, 10.0],
            NullableValueList = [11.0, null],
            NullableValueNullableList = [null, 12.0],

            // Reference
            Leaf = new DiffLeafModel { Name = "Leaf", Value = 30.0, NameX = "Ignore2", ValueX = 88 },
            NullableLeaf = new DiffLeafModel { Name = "NullableLeaf", Value = 40.0 },
            LeafArray = [new DiffLeafModel { Name = "LeafArr1", Value = 50.0 }],
            LeafNullableArray = [new DiffLeafModel { Name = "LeafNullArr1", Value = 60.0 }],
            NullableLeafArray = [new DiffLeafModel { Name = "NullLeafArr1", Value = 70.0 }, null],
            NullableLeafNullableArray = [null, new DiffLeafModel { Name = "NullLeafNullArr1", Value = 80.0 }],
            LeafList = [new DiffLeafModel { Name = "LeafList1", Value = 90.0 }],
            LeafNullableList = [new DiffLeafModel { Name = "LeafNullList1", Value = 100.0 }],
            NullableLeafList = [new DiffLeafModel { Name = "NullLeafList1", Value = 110.0 }, null],
            NullableLeafNullableList = [null, new DiffLeafModel { Name = "NullLeafNullList1", Value = 120.0 }],

            // Ignore
            NameX = "MainIgnore",
            ValueX = 222
        };
    }

    [TestMethod]
    public void DeepDiff_SameReference_ReturnsNoDifferences()
    {
        var model = CreatePopulatedModel();

        var diffs = model.DeepDiff(model);

        Assert.AreEqual(0, diffs.Count);
    }

    [TestMethod]
    public void DeepDiff_ComparedWithNull_ReturnsDifference()
    {
        var model = CreatePopulatedModel();

        var diffs = model.DeepDiff(null);

        Assert.IsTrue(diffs.Count > 0);
    }

    [TestMethod]
    public void DeepDiff_DefaultInstances_ReturnsNoDifferences()
    {
        var a = new DiffMainModel();
        var b = new DiffMainModel();

        var diffs = a.DeepDiff(b);

        Assert.AreEqual(0, diffs.Count);
    }

    [TestMethod]
    public void DeepDiff_DeepCopiedInstance_ReturnsNoDifferences()
    {
        var original = CreatePopulatedModel();
        var copy = original.DeepCopy();

        var diffs = original.DeepDiff(copy);

        Assert.AreEqual(0, diffs.Count);
    }

    [TestMethod]
    public void DeepDiff_IgnoredPropertiesDiffer_ReturnsNoDifferences()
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

        var diffs = original.DeepDiff(copy);

        Assert.AreEqual(0, diffs.Count);
    }

    [TestMethod]
    public void DeepDiff_NullablePropertiesAreNull_ReturnsNoDifferences()
    {
        var a = new DiffMainModel
        {
            BaseLeafNull = null,
            NullableName = null,
            NullableValue = null,
            ValueNullableArray = null,
            NullableValueNullableArray = null,
            ValueNullableList = null,
            NullableValueNullableList = null,
            NullableLeaf = null,
            LeafNullableArray = null,
            NullableLeafNullableArray = null,
            LeafNullableList = null,
            NullableLeafNullableList = null
        };
        var b = a.DeepCopy();

        var diffs = a.DeepDiff(b);

        Assert.AreEqual(0, diffs.Count);
    }

    [TestMethod]
    public void DeepDiff_OneNullablePropertyIsNullAndOtherIsNot_ReturnsDifference()
    {
        var a = CreatePopulatedModel();
        var b = a.DeepCopy();
        b.NullableLeaf = null;

        var diffs = a.DeepDiff(b);

        Assert.AreEqual(1, diffs.Count);
    }

    [TestMethod]
    public void DeepDiff_NullableCollectionVsEmptyCollection_ReturnsDifference()
    {
        var a = CreatePopulatedModel();
        var b = a.DeepCopy();

        a.ValueNullableList = null;
        b.ValueNullableList = [];

        var diffs = a.DeepDiff(b);

        Assert.AreEqual(1, diffs.Count);
    }

    [TestMethod]
    public void DeepDiff_CollectionWithNullElementDiffers_ReturnsDifference()
    {
        var a = CreatePopulatedModel();
        var b = a.DeepCopy();

        a.NullableLeafList = [new DiffLeafModel { Name = "X", Value = 1 }, null];
        b.NullableLeafList = [new DiffLeafModel { Name = "X", Value = 1 }, new DiffLeafModel { Name = "Y", Value = 2 }];

        var diffs = a.DeepDiff(b);

        Assert.AreEqual(1, diffs.Count);
    }

    [TestMethod]
    public void DeepDiff_CollectionLengthDiffers_ReturnsDifference()
    {
        var a = CreatePopulatedModel();
        var b = a.DeepCopy();

        b.ValueArray = [1.0, 2.0, 3.0];

        var diffs = a.DeepDiff(b);

        Assert.IsTrue(diffs.Count > 0);
    }

    [TestMethod]
    public void DeepDiff_ValueAndBasePropertiesDiffer_ReturnsExpectedDifferenceCount()
    {
        var a = CreatePopulatedModel();
        var b = a.DeepCopy();

        b.BaseName = "ChangedBase";
        b.Name = "ChangedMain";
        b.Leaf.Value = 999.0;

        var diffs = a.DeepDiff(b);

        Assert.AreEqual(3, diffs.Count);
    }

    [TestMethod]
    public void DeepDiff_NestedLeafInListDiffers_ReturnsDifference()
    {
        var a = CreatePopulatedModel();
        var b = a.DeepCopy();
        b.LeafList[0].Name = "ModifiedInList";

        var diffs = a.DeepDiff(b);

        Assert.AreEqual(1, diffs.Count);
    }

    [TestMethod]
    public void DeepDiff_CalledViaBaseClassReference_DetectsDerivedDifferences()
    {
        var a = CreatePopulatedModel();
        var b = a.DeepCopy();
        b.Name = "ChangedDerivedName";

        DiffBaseModel baseA = a;
        DiffBaseModel baseB = b;

        var diffs = baseA.DeepDiff(baseB);

        Assert.AreEqual(1, diffs.Count);
    }

    [TestMethod]
    public void DeepDiff_BaseInstanceComparedWithDerivedInstance_ReturnsDifference()
    {
        var derived = new DiffMainModel { BaseName = "Same", BaseValue = 1.0 };
        var baseOnly = new DiffBaseModel { BaseName = "Same", BaseValue = 1.0 };

        var diffs = baseOnly.DeepDiff(derived);

        Assert.IsTrue(diffs.Count > 0);
    }
}
