# Deep Extensions

Deep Extensions is a zero-reflection, AOT-compatible, and trimmable .NET library powered by Roslyn Source Generation.
It eliminates boilerplate code with this core features:

### Core Class Features

* [DeepCopy](DeepCopy.md): Recursive object cloning with automatic circular reference handling.
* [DeepDiff](DeepDiff.md): Recursive value-based difference comparisons with automatic circular reference handling.
* [DeepDto](DeepDto.md): Recursive value-based dto handling with automatic circular reference handling.
* [DeepEqual](DeepEqual.md): Recursive value-based equality comparisons with automatic circular reference handling.
* [DeepLog](DeepLog.md): Recursive value-based logging with automatic circular reference handling.
* [DeepMerge](DeepMerge.md): Recursive value-based merging with automatic circular reference handling.
* [DeepPatch](DeepPatch.md): Recursive value-based patching with automatic circular reference handling.
* [DeepReset](DeepReset.md): Recursive value-based resetting with automatic circular reference handling.

### Mode-View-ViewModel Synchronization Features
* [DeepMap](DeepMap.md): Explicit Model-to-ViewModel synchronization supporting collections, custom property names, and value converters..
* [DeepValidate](DeepValidate.md): Explicit Model-to-ViewModel validation supporting collections, custom property names, and value converters.

### Special Features

* [DeepDb](DeepDb.md): Explicit database synchronization.
* [DeepLdap](DeepLdap.md): Explicit LDAP synchronization.

## Table of Contents

- [Features](#features)
- [Installation](#installation)
- [Built-in Roslyn analyzers & clear compiler diagnostics](#built-in-roslyn-analyzers--clear-compiler-diagnostics)
- [Problems and Sulution](#problems-and-sulution)
- [DeepCopy](DeepCopy.md#deepcopy)
  - [Attributes](DeepCopy.md#attributes)
  - [Examples](DeepCopy.md#examples)
  - [Undo and Redo with DeepCopy](DeepCopy.md#undo-and-redo-with-deepcopy)
- [DeepEqual](DeepEqual.md#deepequal)
  - [Attributes](DeepEqual.md#attributes)
  - [Examples](DeepEqual.md#examples)
- [DeepMap](DeepMap.md#deepmap)
  - [Attributes](DeepMap.md#attributes)
  - [Examples](DeepMap.md#examples)
  - [Examples of use](DeepMap.md#examples-of-use)
- [DeepDb](DeepDb.md#deepdb)
  - [Attributes](DeepDb.md#attributes)
  - [Examples](DeepDb.md#examples)
- [DeepLdap](DeepLdap.md#deepldap)
  - [Attributes](DeepLdap.md#attributes)
  - [Examples](DeepLdap.md#examples)

## Features
* Roslyn Code Generator
* AOT-compatible
* Trimmable
* CommunityToolkit.Mvvm compatible.
* WPF, WinUI, and Avalonia compatible.
* Resolving circular references during deep copy and deep equality comparison.

## Installation

#### Nuget Link
[https://www.nuget.org/packages/DeepExtensions](https://www.nuget.org/packages/DeepExtensions)

#### PackageReference

```xml
<PackageReference Include="DeepExtensions" />
```

#### .NET CLI-Befehl 

```bash
> dotnet add package DeepExtensions
```

## Built-in Roslyn analyzers & clear compiler diagnostics

* DEEPGEN001 Class is not partial

## Problems and Solutions

* In the event of issues caused by duplicate generation in nested libraries, the following may help:

```xml
<PackageReference Include="DeepExtensions" PrivateAssets="all" />
```

* On: error CS0757: A partial method may not have multiple implementing declarations

Use:

```cs
partial void OnPropertyNameChanged(string oldValue, string newValue)
```

instead of:

```cs
partial void OnPropertyNameChanged(string oldValue)
```

