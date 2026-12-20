# Deep Extensions

Deep Extensions is a zero-reflection, AOT-compatible, and trimmable .NET library powered by Roslyn Source Generation. It eliminates boilerplate code with three core features:

* DeepCopy: Recursive object cloning with automatic circular reference handling.
* DeepEqual: Recursive value-based equality comparisons.
* DeepMap: Explicit Model-to-ViewModel synchronization supporting collections, custom property names, and value converters.
 
Designed for seamless integration with CommunityToolkit.Mvvm, WPF, WinUI, and Avalonia, complete with built-in Roslyn analyzers for clear compiler diagnostics.

## Table of Contents

- [Features](#features)
- [Installation](#installation)
- [Built-in Roslyn analyzers & clear compiler diagnostics](#built-in-roslyn-analyzers--clear-compiler-diagnostics)
- [Problems and Sulution](#problems-and-sulution)
- [DeepCopy](#deepcopy)
  - [Attributes](#attributes)
  - [Examples](#examples)
- [DeepEqual](#deepequal)
  - [Attributes](#attributes-1)
  - [Examples](#examples-1)
- [DeepMap](#deepmap)
  - [Attributes](#attributes-2)
  - [Examples](#examples-2)
  - [Examples of use](#examples-of-use)
  - [Undo and Redo with DeepCopy](#undo-and-redo-with-deepcopy)
 

## Features

* Roslyn Code Generator
* AOT-compatible
* Trimmable
* CommunityToolkit.Mvvm compatible.
* WPF, WinUI, and Avalonia compatible.
* Resolving circular references during deep copy

## Installation

#### Nuget Link

[https://www.nuget.org/packages/DeepExtensions](https://www.nuget.org/packages/DeepExtensions)

#### PackageReference

```xml
<PackageReference Include="DeepExtensions" Version="0.5.0" />
```

#### .NET CLI-Befehl 

```bash
> dotnet add package DeepExtensions
```

## Built-in Roslyn analyzers & clear compiler diagnostics

* DEEPGEN001 Class is not partial

## Problems and Sulution

* In the event of issues caused by duplicate generation in nested libraries, the following may help:

```xml
<PackageReference Include="DeepExtensions" Version="0.5.0" PrivateAssets="all" />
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