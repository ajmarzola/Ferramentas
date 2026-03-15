using System;
using System.IO;
using Xunit;
using Ferramentas.JuntarPdf;

namespace Ferramentas.JuntarPdf.Tests
{
    public class OutputConfigurationTests
    {
        [Fact]
        public void GetOutputFilename_ShouldReturnWaitWhenInputIsNull()
        {
            var result = OutputConfiguration.GetOutputFilename(null);
            Assert.StartsWith("Merge_Completo_", result);
            Assert.EndsWith(".pdf", result);
        }

        [Fact]
        public void GetOutputFilename_ShouldReturnWaitWhenInputIsWhitespace()
        {
            var result = OutputConfiguration.GetOutputFilename("   ");
            Assert.StartsWith("Merge_Completo_", result);
            Assert.EndsWith(".pdf", result);
        }

        [Fact]
        public void GetOutputFilename_ShouldAppendPdfExtension()
        {
            var result = OutputConfiguration.GetOutputFilename("MyFile");
            Assert.Equal("MyFile.pdf", result);
        }

        [Fact]
        public void GetOutputFilename_ShouldNotDuplicatePdfExtension()
        {
            var result = OutputConfiguration.GetOutputFilename("MyFile.pdf");
            Assert.Equal("MyFile.pdf", result);

            result = OutputConfiguration.GetOutputFilename("MyFile.PDF");
            Assert.Equal("MyFile.PDF", result); // Preserves case but checks
        }

        [Fact]
        public void GetOutputFilename_ShouldFallbackOnInvalidChars()
        {
            // Assuming invalid char, e.g. <
            // Path.GetInvalidFileNameChars contains < or > on Windows usually.
            // On Linux it's just / usually.
            // Let's create an invalid char string safely based on OS.
            
            char invalid = Path.GetInvalidFileNameChars()[0];
            string invalidName = "My" + invalid + "File";
            
            var result = OutputConfiguration.GetOutputFilename(invalidName);
            // Expect fallback
            Assert.StartsWith("Merge_Completo_", result);
        }
        
    }
}
