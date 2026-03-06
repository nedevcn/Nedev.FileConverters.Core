using System.IO;
using Nedev.FileConverters;
using Nedev.FileConverters.Core;
using Xunit;

namespace Nedev.FileConverters.Core.Tests
{
    public class ConverterRegistryTests
    {
        private class Dummy : IFileConverter
        {
            public Stream Convert(Stream input) => input;
        }

        [Fact]
        public void RegisterAndRetrieveConverter()
        {
            var dummy = new Dummy();
            ConverterRegistry.Register("a", "b", dummy);
            var fetched = ConverterRegistry.Get("a", "b");
            Assert.Same(dummy, fetched);
        }

        [Fact]
        public void Get_Unregistered_ReturnsNull()
        {
            var fetched = ConverterRegistry.Get("no", "where");
            Assert.Null(fetched);
        }
    }
}