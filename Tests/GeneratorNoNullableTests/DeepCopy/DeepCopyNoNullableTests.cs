using GeneratorNoNullableTests.DeepCopy.Models;

namespace GeneratorNoNullableTests.DeepCopy;

[TestClass]
public class DeepCopyNoNullableTests
{
    [TestMethod]
    public void DeepCopy_CopiesAllPropertiesDeeplyAndRespectsIgnore()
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
            BaseLeafList = [new CopyLeafModel { Name = "BaseListItem", Value = 5.5 }],
            BaseLeafArray = [new CopyLeafModel { Name = "BaseArrItem", Value = 6.6 }],

            // Main Value properties
            Name = "MainA",
            Value = 20.5,
            ValueArray = [1.0, 2.0, 3.0],
            ValueList = [10.0, 20.0],

            // Main Reference properties
            Leaf = new CopyLeafModel
            {
                Name = "MainLeaf",
                Value = 7.7,
                NameX = "IgnoredLeafName",
                ValueX = 8.8
            },
            LeafArray = [new CopyLeafModel { Name = "Arr1", Value = 12.1 }],
            LeafList = [new CopyLeafModel { Name = "List1", Value = 16.1 }],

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

        Assert.AreNotSame(original.BaseLeafList, copy.BaseLeafList);
        Assert.HasCount(1, copy.BaseLeafList);
        Assert.AreNotSame(original.BaseLeafList[0], copy.BaseLeafList[0]);
        Assert.AreEqual("BaseListItem", copy.BaseLeafList[0].Name);

        Assert.AreNotSame(original.BaseLeafArray, copy.BaseLeafArray);
        Assert.HasCount(1, copy.BaseLeafArray);
        Assert.AreNotSame(original.BaseLeafArray[0], copy.BaseLeafArray[0]);
        Assert.AreEqual("BaseArrItem", copy.BaseLeafArray[0].Name);

        // Assert - Main Value properties & collections
        Assert.AreEqual("MainA", copy.Name);
        Assert.AreEqual(20.5, copy.Value);

        Assert.AreNotSame(original.ValueArray, copy.ValueArray);
        CollectionAssert.AreEqual(original.ValueArray, copy.ValueArray);

        Assert.AreNotSame(original.ValueList, copy.ValueList);
        CollectionAssert.AreEqual(original.ValueList, copy.ValueList);

        // Assert - Main Reference properties & collections
        Assert.AreNotSame(original.Leaf, copy.Leaf);
        Assert.AreEqual("MainLeaf", copy.Leaf.Name);
        Assert.AreEqual(7.7, copy.Leaf.Value);
        Assert.AreEqual("", copy.Leaf.NameX);
        Assert.AreEqual(0.0, copy.Leaf.ValueX);

        Assert.AreNotSame(original.LeafArray, copy.LeafArray);
        Assert.HasCount(1, copy.LeafArray);
        Assert.AreNotSame(original.LeafArray[0], copy.LeafArray[0]);
        Assert.AreEqual("Arr1", copy.LeafArray[0].Name);

        Assert.AreNotSame(original.LeafList, copy.LeafList);
        Assert.HasCount(1, copy.LeafList);
        Assert.AreNotSame(original.LeafList[0], copy.LeafList[0]);
        Assert.AreEqual("List1", copy.LeafList[0].Name);

        // Assert - Main Ignored properties remain at default
        Assert.AreEqual("", copy.NameX);
        Assert.AreEqual(0.0, copy.ValueX);
    }

    [TestMethod]
    public void DeepCopy_WhenReferencePropertiesAreNull_PreservesNullsWithoutThrowing()
    {
        // Arrange: Unter <Nullable>disable</Nullable> können alle Referenztypen null sein
        var original = new CopyMainModel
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

        // Act
        var copy = original.DeepCopy();

        // Assert
        Assert.IsNull(copy.BaseName);
        Assert.IsNull(copy.BaseLeaf);
        Assert.IsNull(copy.BaseLeafList);
        Assert.IsNull(copy.BaseLeafArray);
        Assert.IsNull(copy.Name);
        Assert.IsNull(copy.ValueArray);
        Assert.IsNull(copy.ValueList);
        Assert.IsNull(copy.Leaf);
        Assert.IsNull(copy.LeafArray);
        Assert.IsNull(copy.LeafList);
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
    public void DeepCopy_SharedReferenceWithinGraph_PreservesReferenceIdentityInCopy()
    {
        // Arrange: Dasselbe Leaf-Objekt wird an drei Stellen referenziert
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

    [TestMethod]
    public void DeepCopy_WithCyclicReferences_DoesNotStackOverflowAndPreservesGraphStructure()
    {
        // Arrange: Direkte Selbstreferenz + gegenseitiger Zyklus (A <-> B) + Listen-Zyklus
        var nodeA = new CopyCycleMode { Name = "NodeA" };
        var nodeB = new CopyCycleMode { Name = "NodeB" };

        nodeA.Self = nodeA;
        nodeA.Partner = nodeB;
        nodeB.Partner = nodeA;
        nodeA.Children = [nodeA, nodeB];

        // Act
        var copyA = nodeA.DeepCopy();

        // Assert: Neue Instanzen, aber exakte Zyklus-Struktur im geklonten Graphen erhalten
        Assert.AreNotSame(nodeA, copyA);
        Assert.AreEqual("NodeA", copyA.Name);

        // Selbstreferenz zeigt auf die neue Kopie (copyA), nicht auf nodeA
        Assert.AreSame(copyA, copyA.Self);

        // Gegenseitiger Zyklus zwischen copyA und copyB ist intakt
        Assert.IsNotNull(copyA.Partner);
        Assert.AreNotSame(nodeB, copyA.Partner);
        Assert.AreEqual("NodeB", copyA.Partner.Name);
        Assert.AreSame(copyA, copyA.Partner.Partner);

        // Listen-Elemente zeigen ebenfalls auf dieselben geklonten Instanzen im visited-Dictionary
        Assert.HasCount(2, copyA.Children);
        Assert.AreSame(copyA, copyA.Children[0]);
        Assert.AreSame(copyA.Partner, copyA.Children[1]);
    }
}
