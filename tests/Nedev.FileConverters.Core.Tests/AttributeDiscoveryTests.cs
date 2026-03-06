using System.IO;
using Nedev.FileConverters;
using Nedev.FileConverters.Core;
using Xunit;

namespace Nedev.FileConverters.Core.Tests
{
    [FileConverter("a", "b")]
    internal class Auto : IFileConverter
    {
        public Stream Convert(Stream input) => input;
    }

    public class AttributeDiscoveryTests
    {
        [Fact]
        public void ConverterWithAttribute_IsAutoRegistered()
        {
            // first access triggers lazy scanning and auto-registration
            var conv = ConverterRegistry.Get("a", "b");
            Assert.NotNull(conv);
            Assert.IsType<Auto>(conv);
        }
    }
}