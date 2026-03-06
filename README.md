# Nedev.FileConverters.Core

This library provides the core interfaces and registration mechanisms for the `Nedev.FileConverters` family of converters.

## Features

- `IFileConverter` interface for converting streams from one format to another
- `Nedev.FileConverters.Converter` as the consumer-facing conversion entry
- Automatic discovery of attributed converters through the Core infrastructure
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

When conversion is first requested, the Core infrastructure automatically scans
loaded assemblies, instantiates each attributed converter, and caches it. In the
common case no extra registration code is required.

### Using dependency injection (host side)

This is intended for the application or library that hosts converter implementations.
Regular consumers should prefer the static `Nedev.FileConverters.Converter` entry shown below.

```csharp
using Nedev.FileConverters.Core;

services.AddFileConverter("doc", "docx", new MyConverter());
```

### Consumer entry (recommended)

`Converter` is the main consumer-facing entry point:

```csharp
using Nedev.FileConverters;

using var outStream = Converter.Convert(inStream, "doc", "docx");
```

## Contributing

Feel free to open issues or pull requests to add new converters or improve the core.

## License

This project is released under the [MIT License](LICENSE).
