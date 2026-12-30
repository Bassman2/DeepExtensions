using GeneratorTests.DeepCopy.Models;

namespace GeneratorTests.DeepCopy;

[TestClass]
public sealed class DeepCopyTests
{
    [TestMethod]
    public void DeepCopyTest()
    {
        var model = new CopyMainModel {
            BaseName = "Paul",
            BaseValue = 15.5,
            BaseLeaf = new CopyLeafModel { Name = "BaseLeaf", Value = 5.7 },
            BaseLeafNull = null,
            BaseLeafList = [new() { Name = "BaseListLeafA", Value = 2.8 }, new() { Name = "BaseListLeafB", Value = 7.7 }],
            BaseLeafArray = [new() { Name = "BaseArrayLeafA", Value = 9.35 }, new() { Name = "BaseArrayLeafB", Value = 3.15 }],
            Name = "Peter",
            Value = 10.5,
            Leaf = new CopyLeafModel { Name = "Leaf", Value = 5.5 },
            NullableLeaf = null,
            LeafList = [ new() { Name = "ListLeafA", Value = 2.5 }, new() { Name = "ListLeafB", Value = 7.3 }],
            LeafArray = [new() { Name = "ArrayLeafA", Value = 9.5 }, new() { Name = "ArrayLeafB", Value = 3.3 }]
        };

        var copy = model.DeepCopy();

        Assert.AreEqual(model.BaseName, copy.BaseName, nameof(copy.BaseName));
        Assert.AreEqual(model.BaseValue, copy.BaseValue, nameof(copy.BaseValue));
        Assert.AreEqual(model.BaseLeaf?.Name, copy.BaseLeaf?.Name, nameof(copy.BaseLeaf));
        Assert.AreEqual(model.BaseLeafNull, copy.BaseLeafNull, nameof(copy.BaseLeafNull));
        Assert.HasCount(model.BaseLeafList.Count, copy.BaseLeafList, nameof(copy.BaseLeafList));
        Assert.HasCount(model.BaseLeafArray.Length, copy.BaseLeafArray, nameof(copy.BaseLeafArray));
        Assert.AreEqual(model.Name, copy.Name, nameof(copy.Name));
        Assert.AreEqual(model.Value, copy.Value, nameof(copy.Value));
        Assert.AreEqual(model.Leaf?.Name, copy.Leaf?.Name, nameof(copy.Leaf));
        Assert.AreEqual(model.NullableLeaf, copy.NullableLeaf, nameof(copy.NullableLeaf));
        Assert.HasCount(model.LeafList.Count, copy.LeafList, nameof(copy.LeafList));
        Assert.HasCount(model.LeafArray.Length, copy.LeafArray, nameof(copy.LeafArray));
    }

    [TestMethod]
    public void DeepCopy_CopiesAllPropertiesDeeplyAndRespectsIgnoreAndNullability()
    {
        // Arrange
        var original = new CopyMainModel
        {
            // Base properties
            BaseName = "BaseA",
            BaseValue = 10.5,
            BaseNameX = "IgnoredBaseName",
            BaseValueX = 99.1,
            BaseLeaf = new CopyLeafModel
            {
                Name = "BaseLeaf1",
                Value = 1.1,
                NameX = "IgnoredBaseLeafName",
                ValueX = 2.2
            },
            BaseLeafNull = new CopyLeafModel
            {
                Name = "BaseLeafNull1",
                Value = 3.3,
                NameX = "IgnoredBaseLeafNullName",
                ValueX = 4.4
            },
            BaseLeafList = [new CopyLeafModel { Name = "BaseListItem", Value = 5.5 }],
            BaseLeafArray = [new CopyLeafModel { Name = "BaseArrItem", Value = 6.6 }],

            // Main Value properties
            Name = "MainA",
            NullableName = "NullableMainA",
            Value = 20.5,
            NullableValue = 30.5,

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
            Leaf = new CopyLeafModel
            {
                Name = "MainLeaf",
                Value = 7.7,
                NameX = "IgnoredLeafName",
                ValueX = 8.8
            },
            NullableLeaf = new CopyLeafModel
            {
                Name = "MainNullableLeaf",
                Value = 9.9,
                NameX = "IgnoredNullableLeafName",
                ValueX = 11.1
            },

            // Main Reference Arrays
            LeafArray = [new CopyLeafModel { Name = "Arr1", Value = 12.1 }],
            LeafNullableArray = [new CopyLeafModel { Name = "Arr2", Value = 13.1 }],
            NullableLeafArray = [new CopyLeafModel { Name = "Arr3", Value = 14.1 }, null],
            NullableLeafNullableArray = [new CopyLeafModel { Name = "Arr4", Value = 15.1 }, null],

            // Main Reference Lists
            LeafList = [new CopyLeafModel { Name = "List1", Value = 16.1 }],
            LeafNullableList = [new CopyLeafModel { Name = "List2", Value = 17.1 }],
            NullableLeafList = [new CopyLeafModel { Name = "List3", Value = 18.1 }, null],
            NullableLeafNullableList = [new CopyLeafModel { Name = "List4", Value = 19.1 }, null],

            // Ignored properties
            NameX = "IgnoredMainName",
            ValueX = 88.8
        };

        // Act
        var copy = original.DeepCopy();

        // Assert - Root instance must be a new object
        Assert.AreNotSame(original, copy);

        // Assert - Base class values & ignored properties
        Assert.AreEqual("BaseA", copy.BaseName);
        Assert.AreEqual(10.5, copy.BaseValue);
        Assert.AreEqual("", copy.BaseNameX);
        Assert.AreEqual(0.0, copy.BaseValueX);

        // Assert - Base class references (new instances, copied values, ignored defaults)
        Assert.AreNotSame(original.BaseLeaf, copy.BaseLeaf);
        Assert.AreEqual("BaseLeaf1", copy.BaseLeaf.Name);
        Assert.AreEqual(1.1, copy.BaseLeaf.Value);
        Assert.AreEqual("", copy.BaseLeaf.NameX);
        Assert.AreEqual(0.0, copy.BaseLeaf.ValueX);

        Assert.IsNotNull(copy.BaseLeafNull);
        Assert.AreNotSame(original.BaseLeafNull, copy.BaseLeafNull);
        Assert.AreEqual("BaseLeafNull1", copy.BaseLeafNull!.Name);
        Assert.AreEqual(3.3, copy.BaseLeafNull.Value);
        Assert.AreEqual("", copy.BaseLeafNull.NameX);
        Assert.AreEqual(0.0, copy.BaseLeafNull.ValueX);

        Assert.AreNotSame(original.BaseLeafList, copy.BaseLeafList);
        Assert.HasCount(1, copy.BaseLeafList);
        Assert.AreNotSame(original.BaseLeafList[0], copy.BaseLeafList[0]);
        Assert.AreEqual("BaseListItem", copy.BaseLeafList[0].Name);

        Assert.AreNotSame(original.BaseLeafArray, copy.BaseLeafArray);
        Assert.HasCount(1, copy.BaseLeafArray);
        Assert.AreNotSame(original.BaseLeafArray[0], copy.BaseLeafArray[0]);
        Assert.AreEqual("BaseArrItem", copy.BaseLeafArray[0].Name);

        // Assert - Main Value properties
        Assert.AreEqual("MainA", copy.Name);
        Assert.AreEqual("NullableMainA", copy.NullableName);
        Assert.AreEqual(20.5, copy.Value);
        Assert.AreEqual(30.5, copy.NullableValue);

        // Assert - Main Value Arrays (distinct instances, equal elements)
        Assert.AreNotSame(original.ValueArray, copy.ValueArray);
        CollectionAssert.AreEqual(original.ValueArray, copy.ValueArray);

        Assert.AreNotSame(original.ValueNullableArray, copy.ValueNullableArray);
        CollectionAssert.AreEqual(original.ValueNullableArray, copy.ValueNullableArray);

        Assert.AreNotSame(original.NullableValueArray, copy.NullableValueArray);
        CollectionAssert.AreEqual(original.NullableValueArray, copy.NullableValueArray);

        Assert.AreNotSame(original.NullableValueNullableArray, copy.NullableValueNullableArray);
        CollectionAssert.AreEqual(original.NullableValueNullableArray, copy.NullableValueNullableArray);

        // Assert - Main Value Lists (distinct instances, equal elements)
        Assert.AreNotSame(original.ValueList, copy.ValueList);
        CollectionAssert.AreEqual(original.ValueList, copy.ValueList);

        Assert.AreNotSame(original.ValueNullableList, copy.ValueNullableList);
        CollectionAssert.AreEqual(original.ValueNullableList, copy.ValueNullableList);

        Assert.AreNotSame(original.NullableValueList, copy.NullableValueList);
        CollectionAssert.AreEqual(original.NullableValueList, copy.NullableValueList);

        Assert.AreNotSame(original.NullableValueNullableList, copy.NullableValueNullableList);
        CollectionAssert.AreEqual(original.NullableValueNullableList, copy.NullableValueNullableList);

        // Assert - Main Reference properties
        Assert.AreNotSame(original.Leaf, copy.Leaf);
        Assert.AreEqual("MainLeaf", copy.Leaf.Name);
        Assert.AreEqual(7.7, copy.Leaf.Value);
        Assert.AreEqual("", copy.Leaf.NameX);
        Assert.AreEqual(0.0, copy.Leaf.ValueX);

        Assert.IsNotNull(copy.NullableLeaf);
        Assert.AreNotSame(original.NullableLeaf, copy.NullableLeaf);
        Assert.AreEqual("MainNullableLeaf", copy.NullableLeaf!.Name);
        Assert.AreEqual(9.9, copy.NullableLeaf.Value);
        Assert.AreEqual("", copy.NullableLeaf.NameX);
        Assert.AreEqual(0.0, copy.NullableLeaf.ValueX);

        // Assert - Main Reference Arrays (deep element clones + null preservation)
        Assert.AreNotSame(original.LeafArray, copy.LeafArray);
        Assert.AreNotSame(original.LeafArray[0], copy.LeafArray[0]);
        Assert.AreEqual("Arr1", copy.LeafArray[0].Name);

        Assert.AreNotSame(original.LeafNullableArray, copy.LeafNullableArray);
        Assert.AreNotSame(original.LeafNullableArray![0], copy.LeafNullableArray![0]);
        Assert.AreEqual("Arr2", copy.LeafNullableArray[0].Name);

        Assert.AreNotSame(original.NullableLeafArray, copy.NullableLeafArray);
        Assert.AreNotSame(original.NullableLeafArray[0], copy.NullableLeafArray[0]);
        Assert.AreEqual("Arr3", copy.NullableLeafArray[0]!.Name);
        Assert.IsNull(copy.NullableLeafArray[1]);

        Assert.AreNotSame(original.NullableLeafNullableArray, copy.NullableLeafNullableArray);
        Assert.AreNotSame(original.NullableLeafNullableArray![0], copy.NullableLeafNullableArray![0]);
        Assert.AreEqual("Arr4", copy.NullableLeafNullableArray[0]!.Name);
        Assert.IsNull(copy.NullableLeafNullableArray[1]);

        // Assert - Main Reference Lists (deep element clones + null preservation)
        Assert.AreNotSame(original.LeafList, copy.LeafList);
        Assert.AreNotSame(original.LeafList[0], copy.LeafList[0]);
        Assert.AreEqual("List1", copy.LeafList[0].Name);

        Assert.AreNotSame(original.LeafNullableList, copy.LeafNullableList);
        Assert.AreNotSame(original.LeafNullableList![0], copy.LeafNullableList![0]);
        Assert.AreEqual("List2", copy.LeafNullableList[0].Name);

        Assert.AreNotSame(original.NullableLeafList, copy.NullableLeafList);
        Assert.AreNotSame(original.NullableLeafList[0], copy.NullableLeafList[0]);
        Assert.AreEqual("List3", copy.NullableLeafList[0]!.Name);
        Assert.IsNull(copy.NullableLeafList[1]);

        Assert.AreNotSame(original.NullableLeafNullableList, copy.NullableLeafNullableList);
        Assert.AreNotSame(original.NullableLeafNullableList![0], copy.NullableLeafNullableList![0]);
        Assert.AreEqual("List4", copy.NullableLeafNullableList[0]!.Name);
        Assert.IsNull(copy.NullableLeafNullableList[1]);

        // Assert - Main Ignored properties remain at default
        Assert.AreEqual("", copy.NameX);
        Assert.AreEqual(0.0, copy.ValueX);
    }

    [TestMethod]
    public void DeepCopy_MutatingCopy_DoesNotAffectOriginal()
    {
        // Arrange
        var original = new CopyMainModel
        {
            Name = "Original",
            ValueArray = [1.0, 2.0],
            ValueList = [3.0, 4.0],
            Leaf = new CopyLeafModel { Name = "OriginalLeaf", Value = 10.0 },
            LeafList = [new CopyLeafModel { Name = "OriginalListLeaf" }]
        };

        var copy = original.DeepCopy();
        // Act
        copy.Name = "Changed";
        copy.ValueArray[0] = 999.0;
        copy.ValueList.Add(888.0);
        copy.Leaf.Name = "ChangedLeaf";
        copy.LeafList[0].Name = "ChangedListLeaf";
        // Assert
        Assert.AreEqual("Original", original.Name);
        Assert.AreEqual(1.0, original.ValueArray[0]);
        Assert.HasCount(2, original.ValueList);
        Assert.AreEqual("OriginalLeaf", original.Leaf.Name);
        Assert.AreEqual("OriginalListLeaf", original.LeafList[0].Name);
    }
    [TestMethod]
    public void DeepCopy_WhenNullablePropertiesAreNull_PreservesNullsWithoutThrowing()
    {
        // Arrange
        var original = new CopyMainModel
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
        // Act
        var copy = original.DeepCopy();
        // Assert
        Assert.IsNull(copy.BaseLeafNull);
        Assert.IsNull(copy.NullableName);
        Assert.IsNull(copy.NullableValue);
        Assert.IsNull(copy.ValueNullableArray);
        Assert.IsNull(copy.NullableValueNullableArray);
        Assert.IsNull(copy.ValueNullableList);
        Assert.IsNull(copy.NullableValueNullableList);
        Assert.IsNull(copy.NullableLeaf);
        Assert.IsNull(copy.LeafNullableArray);
        Assert.IsNull(copy.NullableLeafNullableArray);
        Assert.IsNull(copy.LeafNullableList);
        Assert.IsNull(copy.NullableLeafNullableList);
    }

    [TestMethod]
    public void DeepCopy_CalledViaBaseClassReference_PreservesDerivedTypeAndProperties()
    {
        // Arrange
        var derived = new CopyMainModel
        {
            BaseName = "BaseVal",
            Name = "DerivedVal",
            Value = 42.0
        };
        CopyBaseModel baseRef = derived;
        // Act
        var copiedBase = baseRef.DeepCopy();
        // Assert
        var copiedDerived = Assert.IsInstanceOfType<CopyMainModel>(copiedBase);
        Assert.AreNotSame(derived, copiedDerived);
        Assert.AreEqual("BaseVal", copiedDerived.BaseName);
        Assert.AreEqual("DerivedVal", copiedDerived.Name);
        Assert.AreEqual(42.0, copiedDerived.Value);
    }

    [TestMethod]
    public void DeepCopy_SharedReferenceWithinGraph_PreservesReferenceIdentityInCopy()
    {
        // Arrange: Dasselbe Leaf-Objekt wird an zwei Stellen referenziert
        var sharedLeaf = new CopyLeafModel { Name = "Shared", Value = 77.0 };
        var original = new CopyMainModel
        {
            Leaf = sharedLeaf,
            BaseLeaf = sharedLeaf,
            LeafList = [sharedLeaf]
        };
        // Act
        var copy = original.DeepCopy();
        // Assert: Kopie hat eine neue Leaf-Instanz, aber an allen drei Stellen dieselbe kopierte Instanz
        Assert.AreNotSame(sharedLeaf, copy.Leaf);
        Assert.AreSame(copy.Leaf, copy.BaseLeaf);
        Assert.AreSame(copy.Leaf, copy.LeafList[0]);
    }
}


