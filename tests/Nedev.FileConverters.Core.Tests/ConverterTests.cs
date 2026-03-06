using System.IO;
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
        public void Convert_DelegatesToInner()
        {
            var dummy = new Dummy();
            var wrapper = new Converter(dummy);
            using var ms = new MemoryStream();
            var result = wrapper.Convert(ms);
            Assert.Same(ms, result);
        }
    }
}