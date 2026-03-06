using System.IO;

namespace Nedev.FileConverters.Core
{
    /// <summary>
    /// Helper wrapper that invokes an <see cref="IFileConverter" /> implementation.
    /// </summary>
    public class Converter
    {
        private readonly IFileConverter _inner;

        /// <summary>
        /// Creates a new converter facade around the provided implementation.
        /// </summary>
        /// <param name="inner">The underlying file converter.</param>
        public Converter(IFileConverter inner)
        {
            _inner = inner;
        }

        /// <summary>
        /// Converts the given input stream using the wrapped converter.
        /// </summary>
        /// <param name="source">Source data to convert.</param>
        /// <returns>Converted output stream.</returns>
        public Stream Convert(Stream source)
        {
            return _inner.Convert(source);
        }
    }
}