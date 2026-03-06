using System.IO;
using Nedev.FileConverters;
using Nedev.FileConverters.Core;
using Xunit;

namespace Nedev.FileConverters.Core.Tests
{
    public class ConverterTests
    {
        private class Dummy : IFileConverter
        {
            public Stream Convert(Stream input) => input;
        }

        [Fact]
        public void Convert_ResolvesByFormats_AndReturnsConvertedStream()
        {
            var dummy = new Dummy();
            ConverterRegistry.Register("doc", "docx", dummy);

            var entry = new Converter();
            using var ms = new MemoryStream();
            var result = entry.Convert(ms, "doc", "docx");
            Assert.Same(ms, result);
        }
    }
}