# DeepExtensions

Zero-reflection, AOT-compatible, and trimmable .NET source generation library that removes repetitive object boilerplate.

**[Read the Full Documentation →](https://bassman2.github.io/DeepExtensions/)**

## Core Capabilities

- **DeepCopy** – Recursive object cloning with cycle detection.
- **DeepEqual** – Recursive value-based object comparison.
- **DeepMap** – Model-to-ViewModel synchronization with collections and custom converters.
- **DeepDb** – Explicit database synchronization.
- **DeepLdap** – Explicit LDAP synchronization.
- **DeepDto** - 🚧 under construction
- **DeepDiff** - 🚧 under construction
- **DeepPath** - 🚧 under construction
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
- **[DeepEqual Guide](https://bassman2.github.io/DeepExtensions/DeepEqual.html)**
- **[DeepMap Guide](https://bassman2.github.io/DeepExtensions/DeepMap.html)**
- **[DeepDb Guide](https://bassman2.github.io/DeepExtensions/DeepDb.html)**
- **[DeepLdap Guide](https://bassman2.github.io/DeepExtensions/DeepLdap.html)**
- **[Troubleshooting & Diagnostics](https://bassman2.github.io/DeepExtensions/)**

## License

MIT
