using DeepExtensionsGeneratorUnitTests.DeepLog.Models;

namespace DeepExtensionsGeneratorUnitTests.DeepLog;

[TestClass]
public sealed class DeepLogTests
{
    [TestMethod]
    public void DeepLogTest()
    {
        var model = new LogMainModel {
            BaseName = "Paul",
            BaseValue = 15.5,
            BaseLeaf = new LogLeafModel { Name = "BaseLeaf", Value = 5.7 },
            BaseLeafNull = null,
            BaseLeaveList = [new() { Name = "BaseListLeafA", Value = 2.8 }, new() { Name = "BaseListLeafB", Value = 7.7 }],
            BaseLeaveArray = [new() { Name = "BaseArrayLeafA", Value = 9.35 }, new() { Name = "BaseArrayLeafB", Value = 3.15 }],
            Name = "Peter",
            Value = 10.5,
            Leaf = new LogLeafModel { Name = "Leaf", Value = 5.5 },
            LeafNull = null,
            LeaveList = [ new() { Name = "ListLeafA", Value = 2.5 }, new() { Name = "ListLeafB", Value = 7.3 }],
            LeaveArray = [new() { Name = "ArrayLeafA", Value = 9.5 }, new() { Name = "ArrayLeafB", Value = 3.3 }]
        };

        var log = model.ToDeepLog();

        string expectedLog =
            """
            LogMainModel: {
                LogBaseModel (Cyclic Reference)
              Name = Peter
              Value = 10,5
              LogLeafModel: {
                Name = Leaf
                Value = 5,5
                NameX = 
                ValueX = 0
              LeaveList [
              LogLeafModel: {
                Name = ListLeafA
                Value = 2,5
                NameX = 
                ValueX = 0
              LogLeafModel: {
                Name = ListLeafB
                Value = 7,3
                NameX = 
                ValueX = 0
              ]  LeaveArray [
              LogLeafModel: {
                Name = ArrayLeafA
                Value = 9,5
                NameX = 
                ValueX = 0
              LogLeafModel: {
                Name = ArrayLeafB
                Value = 3,3
                NameX = 
                ValueX = 0
              ]  Password = ******
            LogMainModel: {
                LogBaseModel (Cyclic Reference)
              Name = Peter
              Value = 10,5
              LogLeafModel: {
                Name = Leaf
                Value = 5,5
                NameX = 
                ValueX = 0
              LeaveList [
              LogLeafModel: {
                Name = ListLeafA
                Value = 2,5
                NameX = 
                ValueX = 0
              LogLeafModel: {
                Name = ListLeafB
                Value = 7,3
                NameX = 
                ValueX = 0
              ]  LeaveArray [
              LogLeafModel: {
                Name = ArrayLeafA
                Value = 9,5
                NameX = 
                ValueX = 0
              LogLeafModel: {
                Name = ArrayLeafB
                Value = 3,3
                NameX = 
                ValueX = 0
              ]  Password = ******
            """;

        Assert.AreEqual(expectedLog, log, nameof(log));
        
    }
}

