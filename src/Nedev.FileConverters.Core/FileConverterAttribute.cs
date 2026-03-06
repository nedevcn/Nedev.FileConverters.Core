using System;

namespace Nedev.FileConverters.Core
{
    /// <summary>
    /// Marks a converter implementation with the source/target formats it handles.
    /// Classes decorated with this attribute will be automatically discovered and
    /// registered by <see cref="ConverterRegistry"/> when the registry initializes.
    /// </summary>
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = true, Inherited = false)]
    public sealed class FileConverterAttribute : Attribute
    {
        /// <summary>
        /// The source format handled by the converter.
        /// </summary>
        public string SourceFormat { get; }

        /// <summary>
        /// The target format handled by the converter.
        /// </summary>
        public string TargetFormat { get; }

        public FileConverterAttribute(string sourceFormat, string targetFormat)
        {
            SourceFormat = sourceFormat ?? throw new ArgumentNullException(nameof(sourceFormat));
            TargetFormat = targetFormat ?? throw new ArgumentNullException(nameof(targetFormat));
        }
    }
}