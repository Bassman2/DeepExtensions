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
- **[DeepCopy Guide](https://bassman2.github.io/DeepExtensions/DeepCopy.md)**
- **[DeepEqual Guide](https://bassman2.github.io/DeepExtensions/DeepEqual.md)**
- **[DeepMap Guide](https://bassman2.github.io/DeepExtensions/DeepMap.md)**
- **[DeepDb Guide](https://bassman2.github.io/DeepExtensions/DeepDb.md)**
- **[DeepLdap Guide](https://bassman2.github.io/DeepExtensions/DeepLdap.md)**
- **[Troubleshooting & Diagnostics](https://github.io)**

## License

MIT
