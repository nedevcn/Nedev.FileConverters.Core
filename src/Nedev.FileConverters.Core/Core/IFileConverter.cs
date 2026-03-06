using System.IO;

namespace Nedev.FileConverters.Core
{
    /// <summary>
    /// Converts data from one format to another.
    /// </summary>
    public interface IFileConverter
    {
        /// <summary>
        /// Converts the provided input stream.
        /// </summary>
        /// <param name="input">Source stream containing the original data.</param>
        /// <returns>Stream containing the converted result.</returns>
        Stream Convert(Stream input);
    }
}