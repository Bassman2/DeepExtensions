using GeneratorTests.DeepEqual.Models;

namespace GeneratorTests.DeepEqual;

//[TestClass]
//public sealed class DeepEqualTests
//{
//    [TestMethod]
//    public void DeepEqualTest()
//    {
//        var model = new EqualMainModel
//        {
//            BaseName = "Paul",
//            BaseValue = 15.5,
//            BaseLeaf = new EqualLeafModel { Name = "BaseLeaf", Value = 5.7 },
//            BaseLeafNull = null,
//            BaseLeaveList = [new() { Name = "BaseListLeafA", Value = 2.8 }, new() { Name = "BaseListLeafB", Value = 7.7 }],
//            BaseLeaveArray = [new() { Name = "BaseArrayLeafA", Value = 9.35 }, new() { Name = "BaseArrayLeafB", Value = 3.15 }],
//            Name = "Peter",
//            Value = 10.5,
//            Leaf = new EqualLeafModel { Name = "Leaf", Value = 5.5 },
//            LeafNull = null,
//            LeaveList = [new() { Name = "ListLeafA", Value = 2.5 }, new() { Name = "ListLeafB", Value = 7.3 }],
//            LeaveArray = [new() { Name = "ArrayLeafA", Value = 9.5 }, new() { Name = "ArrayLeafB", Value = 3.3 }]
//        };

//        var copy = model.DeepCopy();

//        Assert.IsTrue(model.IsDeepEqual(copy), "DeepEqual failed");
//    }
//}

[TestClass]
public class DeepEqualTests
{
    private static EqualMainModel CreatePopulatedModel()
    {
        return new EqualMainModel
        {
            // Base
            BaseName = "Base",
            BaseValue = 1.5,
            BaseLeaf = new EqualLeafModel { Name = "BaseLeaf", Value = 2.5, NameX = "Ignore1", ValueX = 99 },
            BaseLeafNull = new EqualLeafModel { Name = "BaseLeafNull", Value = 3.5 },
            BaseLeaveList = [new EqualLeafModel { Name = "BaseList1", Value = 4.5 }],
            BaseLeaveArray = [new EqualLeafModel { Name = "BaseArr1", Value = 5.5 }],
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
            Leaf = new EqualLeafModel { Name = "Leaf", Value = 30.0, NameX = "Ignore2", ValueX = 88 },
            NullableLeaf = new EqualLeafModel { Name = "NullableLeaf", Value = 40.0 },
            LeafArray = [new EqualLeafModel { Name = "LeafArr1", Value = 50.0 }],
            LeafNullableArray = [new EqualLeafModel { Name = "LeafNullArr1", Value = 60.0 }],
            NullableLeafArray = [new EqualLeafModel { Name = "NullLeafArr1", Value = 70.0 }, null],
            NullableLeafNullableArray = [null, new EqualLeafModel { Name = "NullLeafNullArr1", Value = 80.0 }],
            LeafList = [new EqualLeafModel { Name = "LeafList1", Value = 90.0 }],
            LeafNullableList = [new EqualLeafModel { Name = "LeafNullList1", Value = 100.0 }],
            NullableLeafList = [new EqualLeafModel { Name = "NullLeafList1", Value = 110.0 }, null],
            NullableLeafNullableList = [null, new EqualLeafModel { Name = "NullLeafNullList1", Value = 120.0 }],

            // Ignore
            NameX = "MainIgnore",
            ValueX = 222
        };
    }

    [TestMethod]
    public void DeepEqual_SameReference_ReturnsTrue()
    {
        var model = CreatePopulatedModel();

        Assert.IsTrue(model.IsDeepEqual(model));
    }

    [TestMethod]
    public void DeepEqual_ComparedWithNull_ReturnsFalse()
    {
        var model = CreatePopulatedModel();

        Assert.IsFalse(model.IsDeepEqual(null));
    }

    [TestMethod]
    public void DeepEqual_DefaultInstances_ReturnsTrue()
    {
        var a = new EqualMainModel();
        var b = new EqualMainModel();

        Assert.IsTrue(a.IsDeepEqual(b));
    }

    [TestMethod]
    public void DeepEqual_DeepCopiedInstance_ReturnsTrue()
    {
        var original = CreatePopulatedModel();
        var copy = original.DeepCopy();

        Assert.IsTrue(original.IsDeepEqual(copy));
        Assert.IsTrue(copy.IsDeepEqual(original));
    }

    [TestMethod]
    public void DeepEqual_IgnoredPropertiesDiffer_ReturnsTrue()
    {
        var original = CreatePopulatedModel();
        var copy = original.DeepCopy();

        // Ignorierte Properties auf Base-, Main- und Leaf-Ebene ändern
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
    public void DeepEqual_NullablePropertiesAreNull_ReturnsTrue()
    {
        var a = new EqualMainModel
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

        Assert.IsTrue(a.IsDeepEqual(b));
    }

    [TestMethod]
    public void DeepEqual_OneNullablePropertyIsNullAndOtherIsNot_ReturnsFalse()
    {
        var a = CreatePopulatedModel();
        var b = a.DeepCopy();
        b.NullableLeaf = null;

        Assert.IsFalse(a.IsDeepEqual(b));
        Assert.IsFalse(b.IsDeepEqual(a));
    }

    [TestMethod]
    public void DeepEqual_NullableCollectionVsEmptyCollection_ReturnsFalse()
    {
        var a = CreatePopulatedModel();
        var b = a.DeepCopy();

        a.ValueNullableList = null;
        b.ValueNullableList = [];

        Assert.IsFalse(a.IsDeepEqual(b));
    }

    [TestMethod]
    public void DeepEqual_CollectionWithNullElementDiffers_ReturnsFalse()
    {
        var a = CreatePopulatedModel();
        var b = a.DeepCopy();

        a.NullableLeafList = [new EqualLeafModel { Name = "X", Value = 1 }, null];
        b.NullableLeafList = [new EqualLeafModel { Name = "X", Value = 1 }, new EqualLeafModel { Name = "Y", Value = 2 }];

        Assert.IsFalse(a.IsDeepEqual(b));
        Assert.IsFalse(b.IsDeepEqual(a));
    }

    [TestMethod]
    public void DeepEqual_CollectionLengthDiffers_ReturnsFalse()
    {
        var a = CreatePopulatedModel();
        var b = a.DeepCopy();

        b.ValueArray = [1.0, 2.0, 3.0];

        Assert.IsFalse(a.IsDeepEqual(b));
    }

    [TestMethod]
    public void DeepEqual_CollectionOrderDiffers_ReturnsFalse()
    {
        var a = CreatePopulatedModel();
        var b = a.DeepCopy();

        a.ValueList = [1.0, 2.0];
        b.ValueList = [2.0, 1.0];

        Assert.IsFalse(a.IsDeepEqual(b));
    }

    [TestMethod]
    public void DeepEqual_ValuePropertyDiffers_ReturnsFalse()
    {
        var a = CreatePopulatedModel();
        var b = a.DeepCopy();
        b.Value += 0.1;

        Assert.IsFalse(a.IsDeepEqual(b));
    }

    [TestMethod]
    public void DeepEqual_BasePropertyDiffers_ReturnsFalse()
    {
        var a = CreatePopulatedModel();
        var b = a.DeepCopy();
        b.BaseName = "DifferentBase";

        Assert.IsFalse(a.IsDeepEqual(b));
    }

    [TestMethod]
    public void DeepEqual_BaseNestedLeafDiffers_ReturnsFalse()
    {
        var a = CreatePopulatedModel();
        var b = a.DeepCopy();
        b.BaseLeaf.Value = 9999.0;

        Assert.IsFalse(a.IsDeepEqual(b));
    }

    [TestMethod]
    public void DeepEqual_NestedLeafInListDiffers_ReturnsFalse()
    {
        var a = CreatePopulatedModel();
        var b = a.DeepCopy();
        b.LeafList[0].Name = "ModifiedInList";

        Assert.IsFalse(a.IsDeepEqual(b));
    }

    [TestMethod]
    public void DeepEqual_CalledViaBaseClassReference_ComparesDerivedProperties()
    {
        var a = CreatePopulatedModel();
        var b = a.DeepCopy();

        EqualBaseModel baseA = a;
        EqualBaseModel baseB = b;

        Assert.IsTrue(baseA.IsDeepEqual(baseB));

        // Eigenschaft der abgeleiteten Klasse ändern -> muss über Basisklassen-Aufruf erkannt werden
        b.Name = "ChangedDerivedName";
        Assert.IsFalse(baseA.IsDeepEqual(baseB));
    }

    [TestMethod]
    public void DeepEqual_BaseInstanceComparedWithDerivedInstance_ReturnsFalse()
    {
        var derived = new EqualMainModel { BaseName = "Same", BaseValue = 1.0 };
        var baseOnly = new EqualBaseModel { BaseName = "Same", BaseValue = 1.0 };

        Assert.IsFalse(baseOnly.IsDeepEqual(derived));
        Assert.IsFalse(derived.IsDeepEqual(baseOnly));
    }
}
