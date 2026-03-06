# Nedev.FileConverters.Core

This library provides the core interfaces and registration mechanisms for the `Nedev.FileConverters` family of converters.

## Features

- `IFileConverter` interface for converting streams from one format to another
- `Nedev.FileConverters.Converter` as the consumer-facing conversion entry
- `Nedev.FileConverters.Core.ConverterRegistry` for in-memory lookup of registered converters
- `ServiceCollection` extension to register converters in DI containers

## Getting Started

Install the package (once published) via NuGet:

```powershell
Install-Package Nedev.FileConverters.Core
```

### Implementing a converter

Create a class that implements `IFileConverter` and adorn it with
`FileConverterAttribute` to indicate the formats it handles:

```csharp
using Nedev.FileConverters.Core;

[FileConverter("doc", "docx")]
public class MyConverter : IFileConverter
{
    public Stream Convert(Stream input)
    {
        // perform conversion
    }
}
```

When the registry is first accessed it automatically scans all loaded assemblies,
instantiates each attributed converter, and caches it. No manual registration is
required in the common case; the format pair in the attribute is used for lookup.

### Manual registration (optional)

You can still register converters explicitly if they’re created at runtime or for
unit tests:

```csharp
using Nedev.FileConverters.Core;

ConverterRegistry.Register("doc", "docx", new MyConverter());
```

### Using dependency injection

```csharp
using Nedev.FileConverters.Core;

services.AddFileConverter("doc", "docx", new MyConverter());
```

### Consumer entry (recommended)

`Converter` is the main consumer-facing entry point:

```csharp
using Nedev.FileConverters;

var entry = new Converter();
using var outStream = entry.Convert(inStream, "doc", "docx");
```

### Retrieving a converter directly (advanced)

```csharp
using Nedev.FileConverters.Core;

var converter = ConverterRegistry.Get("doc", "docx");
using var outStream = converter!.Convert(inStream);
```

## Contributing

Feel free to open issues or pull requests to add new converters or improve the core.

## License

This project is released under the [MIT License](LICENSE).
