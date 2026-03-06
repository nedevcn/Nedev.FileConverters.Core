using System.IO;
using Nedev.FileConverters.Core;
using Xunit;

namespace Nedev.FileConverters.Core.Tests
{
    public class IFileConverterTests
    {
        private class DummyConverter : IFileConverter
        {
            public Stream Convert(Stream input)
            {
                return input;
            }
        }

        [Fact]
        public void DummyConverter_ReturnsSameStream()
        {
            var converter = new DummyConverter();
            using var ms = new MemoryStream();
            var result = converter.Convert(ms);
            Assert.Same(ms, result);
        }
    }
}