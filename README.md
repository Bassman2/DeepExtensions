# DeepExtensions

Zero-reflection, AOT-compatible, and trimmable .NET source generation library that removes repetitive object boilerplate.

**[Read the Full Documentation →](https://bassman2.github.io/DeepExtensions/)**

## Core Capabilities

- **DeepCopy** – Recursive object cloning with cycle detection.
- **DeepDb** – Explicit database synchronization.
- **DeepEqual** – Recursive value-based object comparison.
- **DeepLdap** – Explicit LDAP synchronization.
- **DeepMap** – Model-to-ViewModel synchronization with collections and custom converters.
- **DeepDto** - 🚧 under construction
- **DeepDiff** - 🚧 under construction
- **DeepPatch** - 🚧 under construction
- **DeepValidate** - 🚧 under construction
- **DeepReset** - 🚧 under construction
- **DeepLog** - 🚧 under construction

Built for **CommunityToolkit.Mvvm**, **WPF**, **WinUI**, and **Avalonia**, complete with compile-time Roslyn diagnostics.

### Seamless Feature Composition

Unlike combining separate third-party tools, which often leads to friction, reflection bottlenecks, or source-generator conflicts, all **DeepExtensions** capabilities are built on a unified generation pipeline. 

You can freely combine attributes on the same class without compatibility issues. For example, a single model can simultaneously be synced from a database (`[DeepDb]`), mapped to a ViewModel (`[DeepMap]`), cloned for undo/redo states (`[DeepCopy]`), and checked for changes (`[DeepEqual]`)—all sharing one clean, zero-reflection codebase.

## Quick Start

Install via NuGet:

```bash
dotnet add package DeepExtensions
```

Annotate your `partial` class to generate the implementation at compile time:

```csharp
[DeepCopy]
public partial class Customer
{
    public string Title { get; set; } = "Acme";
    public Address? Location { get; set; }
}
```

## Documentation & Guides

Explore detailed attribute references, examples, and troubleshooting on the documentation site:

- **[Getting Started & Installation](https://bassman2.github.io/DeepExtensions/)**
- **[DeepCopy Guide](https://bassman2.github.io/DeepExtensions/DeepCopy.html)**
- **[DeepDb Guide](https://bassman2.github.io/DeepExtensions/DeepDb.html)**
- **[DeepDiff Guide](https://bassman2.github.io/DeepExtensions/DeepDiff.html)**
- **[DeepDto Guide](https://bassman2.github.io/DeepExtensions/DeepDto.html)**
- **[DeepEqual Guide](https://bassman2.github.io/DeepExtensions/DeepEqual.html)**
- **[DeepLdap Guide](https://bassman2.github.io/DeepExtensions/DeepLdap.html)**
- **[DeepLog Guide](https://bassman2.github.io/DeepExtensions/DeepLog.html)**
- **[DeepMap Guide](https://bassman2.github.io/DeepExtensions/DeepMap.html)**
- **[DeepPatch Guide](https://bassman2.github.io/DeepExtensions/DeepPatch.html)**
- **[DeepReset Guide](https://bassman2.github.io/DeepExtensions/DeepReset.html)**
- **[DeepValidate Guide](https://bassman2.github.io/DeepExtensions/DeepValidate.html)**
- **[Troubleshooting & Diagnostics](https://bassman2.github.io/DeepExtensions/)**

## License

MIT
