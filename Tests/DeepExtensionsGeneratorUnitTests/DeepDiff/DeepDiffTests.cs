using DeepExtensionsGeneratorUnitTests.DeepDiff.Models;

namespace DeepExtensionsGeneratorUnitTests.DeepDiff;

[TestClass]
public sealed class DeepDiffTests
{
    private static DiffMainModel CreateSampleModel()
    {
        return new DiffMainModel
        {
            // BaseModel Properties
            BaseName = "Base",
            BaseValue = 10.5,
            BaseLeaf = new DiffLeafModel { Name = "BaseLeaf", Value = 1.1, NameX = "IgnoreBase", ValueX = 99 },
            BaseLeafNull = null,
            BaseLeaveList = [new DiffLeafModel { Name = "BaseList1", Value = 2.2 }],
            BaseLeaveArray = [new DiffLeafModel { Name = "BaseArray1", Value = 3.3 }],
            BaseNameX = "BaseX",
            BaseValueX = 100.0,

            // MainModel Properties
            Name = "Main",
            NullableName = "NullableMain",
            Value = 42.0,
            NullableValue = 84.0,
            Leaf = new DiffLeafModel { Name = "Leaf1", Value = 5.5, NameX = "IgnoreLeaf", ValueX = 88 },
            NullableLeaf = new DiffLeafModel { Name = "NullableLeaf1", Value = 6.6 },

            LeaveArray = [new DiffLeafModel { Name = "Arr1", Value = 7.7 }],
            LeaveNullableArray = [new DiffLeafModel { Name = "NullArr1", Value = 8.8 }],
            NullableLeaveArray = [null, new DiffLeafModel { Name = "ArrNullItem", Value = 9.9 }],
            NullableLeaveNullableArray = null,

            LeaveList = [new DiffLeafModel { Name = "List1", Value = 11.1 }],
            LeaveNullableList = null,
            NullableLeaveList = [new DiffLeafModel { Name = "ListNullItem", Value = 12.2 }, null],
            NullableLeaveNullableList = [null],

            // Ignored Properties
            NameX = "IgnoreMe",
            ValueX = 999.9
        };
    }

    [TestMethod]
    public void DeepDiff_IdenticalObjects_ReturnsNoDifferences()
    {
        // Arrange
        var model1 = CreateSampleModel();
        var model2 = CreateSampleModel();

        // Act
        // TODO: Aufruf an deine generierte Methode anpassen (z.B. model1.DeepDiff(model2))
        var diffs = model1.DeepDiff(model2);

        // Assert
        Assert.IsNotNull(diffs);
        Assert.IsEmpty(diffs, "Identische Objekte sollten keine Unterschiede liefern.");
    }

    [TestMethod]
    public void DeepDiff_IgnoredPropertiesChanged_ReturnsNoDifferences()
    {
        // Arrange
        var model1 = CreateSampleModel();
        var model2 = CreateSampleModel();

        // Änderungen nur an [DeepDiffIgnore] Properties vornehmen
        model2.NameX = "ChangedIgnoredName";
        model2.ValueX = -1.0;
        model2.Leaf.NameX = "ChangedLeafIgnoredName";
        model2.Leaf.ValueX = -2.0;

        // Act
        var diffs = model1.DeepDiff(model2);

        // Assert
        Assert.IsEmpty(diffs, "Mit [DeepDiffIgnore] markierte Properties müssen ignoriert werden.");
    }

    [TestMethod]
    public void DeepDiff_BaseClassPropertiesChanged_DetectsDifferences()
    {
        // Arrange
        var model1 = CreateSampleModel();
        var model2 = CreateSampleModel();

        model2.BaseName = "ModifiedBase";
        model2.BaseValue = 99.9;
        model2.BaseLeaf.Name = "ModifiedBaseLeaf";
        model2.BaseLeafNull = new DiffLeafModel { Name = "NowNotNull", Value = 1.0 };

        // Act
        var diffs = model1.DeepDiff(model2);

        // Assert
        Assert.HasCount(4, diffs);
        // Optional: Prüfen der Property-Namen/Pfade je nach Rückgabestruktur
        // Assert.IsTrue(diffs.Any(d => d.PropertyName == nameof(DiffMainModel.BaseName)));
    }

    [TestMethod]
    public void DeepDiff_PrimitiveAndNullablePropertiesChanged_DetectsDifferences()
    {
        // Arrange
        var model1 = CreateSampleModel();
        var model2 = CreateSampleModel();

        model2.Name = "NewName";
        model2.NullableName = null;
        model2.Value = 0.0;
        model2.NullableValue = 123.45;

        // Act
        var diffs = model1.DeepDiff(model2);

        // Assert
        Assert.HasCount(4, diffs);
    }

    [TestMethod]
    public void DeepDiff_NestedLeafObjectsChanged_DetectsDifferences()
    {
        // Arrange
        var model1 = CreateSampleModel();
        var model2 = CreateSampleModel();

        model2.Leaf.Value = 555.5;
        model2.NullableLeaf = null; // War vorher instanziiert

        // Act
        var diffs = model1.DeepDiff(model2);

        // Assert
        Assert.HasCount(2, diffs);
    }

    [TestMethod]
    public void DeepDiff_ArraysChanged_DetectsDifferences()
    {
        // Arrange
        var model1 = CreateSampleModel();
        var model2 = CreateSampleModel();

        // 1. Wert innerhalb eines Array-Elements ändern
        model2.LeaveArray[0].Name = "ChangedArr1";

        // 2. Nullable Array von Instanz auf null setzen
        model2.LeaveNullableArray = null;

        // 3. Element in Array mit null-Werten austauschen
        model2.NullableLeaveArray[0] = new DiffLeafModel { Name = "WasNull", Value = 1.0 };

        // 4. Nullable Array von null auf leeres Array setzen
        model2.NullableLeaveNullableArray = [];

        // Act
        var diffs = model1.DeepDiff(model2);

        // Assert
        Assert.HasCount(4, diffs);
    }

    [TestMethod]
    public void DeepDiff_ListsChanged_DetectsDifferences()
    {
        // Arrange
        var model1 = CreateSampleModel();
        var model2 = CreateSampleModel();

        // 1. Neues Element hinzufügen (unterschiedliche Listenlänge)
        model2.LeaveList.Add(new DiffLeafModel { Name = "AddedItem", Value = 20.0 });

        // 2. Nullable Liste von null auf befüllt ändern
        model2.LeaveNullableList = [new DiffLeafModel { Name = "NewList", Value = 30.0 }];

        // 3. Bestehendes Element auf null setzen
        model2.NullableLeaveList[0] = null;

        // 4. Null-Element in Liste durch Objekt ersetzen
        model2.NullableLeaveNullableList![0] = new DiffLeafModel { Name = "ReplacedNull", Value = 40.0 };

        // Act
        var diffs = model1.DeepDiff(model2);

        // Assert
        Assert.HasCount(4, diffs);
    }

    [TestMethod]
   
}

