using System;
using System.IO;
using Nedev.FileConverters.Core;

namespace Nedev.FileConverters
{
    /// <summary>
    /// Consumer-facing entry for file conversions.
    /// </summary>
    public static class Converter
    {
        /// <summary>
        /// Resolves a converter by source/target format and performs conversion.
        /// </summary>
        /// <param name="source">Source data to convert.</param>
        /// <param name="sourceFormat">Input format identifier (e.g. "doc").</param>
        /// <param name="targetFormat">Output format identifier (e.g. "docx").</param>
        /// <returns>Converted output stream.</returns>
        /// <exception cref="InvalidOperationException">Thrown when no converter is registered for the format pair.</exception>
        public static Stream Convert(Stream source, string sourceFormat, string targetFormat)
        {
            var impl = ConverterRegistry.Get(sourceFormat, targetFormat)
                ?? throw new InvalidOperationException($"No converter found for '{sourceFormat}' -> '{targetFormat}'.");

            return impl.Convert(source);
        }
    }
}