using System;
using System.DirectoryServices.Protocols;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace DeepExtensionsGeneratorUnitTests.DeepLdap;

public static class LdapTestHelper
{
    //public static SearchResultEntry CreateEntry(string dn, params (string Name, object[] Values)[] attributes)
    //{
    //    // 1. SearchResultEntry ohne öffentlichen Konstruktor erzeugen
    //    var entry = (SearchResultEntry)RuntimeHelpers.GetUninitializedObject(typeof(SearchResultEntry));

    //    // 2. DistinguishedName setzen (Backing-Field heißt in .NET "dn")
    //    var dnField = typeof(SearchResultEntry).GetField("dn", BindingFlags.Instance | BindingFlags.NonPublic);
    //    dnField?.SetValue(entry, dn);

    //    // 3. SearchResultAttributeCollection instanziieren und zuweisen
    //    var collection = (SearchResultAttributeCollection)Activator.CreateInstance(
    //        typeof(SearchResultAttributeCollection),
    //        BindingFlags.Instance | BindingFlags.NonPublic,
    //        binder: null,
    //        args: null,
    //        culture: null)!;

    //    var attrField = typeof(SearchResultEntry).GetField("attributes", BindingFlags.Instance | BindingFlags.NonPublic);
    //    attrField?.SetValue(entry, collection);

    //    // 4. Attribute über die interne Add-Methode befüllen
    //    var addMethod = typeof(SearchResultAttributeCollection).GetMethod(
    //        "Add",
    //        BindingFlags.Instance | BindingFlags.NonPublic,
    //        [typeof(string), typeof(DirectoryAttribute)]);

    //    foreach (var (name, values) in attributes)
    //    {
    //        var dirAttr = new DirectoryAttribute(name, values);
    //        addMethod?.Invoke(collection, new object[] { name, dirAttr });
    //    }

    //    return entry;
    //}

    public static SearchResultEntry CreateEntry(string dn, params (string Name, object[] Values)[] attributes)
    {
        // 1. SearchResultAttributeCollection über internal Konstruktor erzeugen
        var collection = (SearchResultAttributeCollection)Activator.CreateInstance(
            typeof(SearchResultAttributeCollection),
            BindingFlags.Instance | BindingFlags.NonPublic,
            binder: null,
            args: null,
            culture: null)!;

        // 2. Attribute hinzufügen
        var addMethod = typeof(SearchResultAttributeCollection).GetMethod(
            "Add",
            BindingFlags.Instance | BindingFlags.NonPublic,
            new[] { typeof(string), typeof(DirectoryAttribute) });

        foreach (var (name, values) in attributes)
        {
            var dirAttr = new DirectoryAttribute(name, values);
            addMethod?.Invoke(collection, new object[] { name, dirAttr });
        }

        // 3. SearchResultEntry über den internal Konstruktor SearchResultEntry(string, SearchResultAttributeCollection) erzeugen
        var entry = (SearchResultEntry)Activator.CreateInstance(
            typeof(SearchResultEntry),
            BindingFlags.Instance | BindingFlags.NonPublic,
            binder: null,
            args: new object[] { dn, collection },
            culture: null)!;

        return entry;
    }
}

