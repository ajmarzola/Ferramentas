using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using PdfSharp.Pdf;
using Xunit;

namespace Ferramentas.JuntarPdf.Tests
{
    public class PdfProcessorTests : IDisposable
    {
        private readonly string _testRoot;
        private readonly PdfProcessor _processor;
        private readonly List<string> _logs;
        private readonly List<string> _errors;

        public PdfProcessorTests()
        {
            _testRoot = Path.Combine(Path.GetTempPath(), "PdfTests_" + Guid.NewGuid());
            Directory.CreateDirectory(_testRoot);
            
            _logs = new List<string>();
            _errors = new List<string>();
            
            _processor = new PdfProcessor(
                msg => _logs.Add(msg),
                err => _errors.Add(err)
            );

            // Register encoding provider
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        }

        public void Dispose()
        {
            if (Directory.Exists(_testRoot))
            {
                try { Directory.Delete(_testRoot, true); } catch { /* best effort */ }
            }
        }

        private void CreatePdf(string relativePath, string contentText = "Test")
        {
            var fullPath = Path.Combine(_testRoot, relativePath);
            var dir = Path.GetDirectoryName(fullPath);
            if (!Directory.Exists(dir!) && dir != null)
                Directory.CreateDirectory(dir);

            using var doc = new PdfDocument();
            var page = doc.AddPage();
            // Just add empty page for simplicity to avoid font dependencies on test runner environment (linux/windows)
            // Or use standard font if sure. PdfSharp usually needs fonts.
            // Let's rely on empty pages for merging test. we just check page count.
            doc.Save(fullPath);
        }

        [Fact]
        public void Execute_ShouldSortFilesAndDirectoriesIntercalated()
        {
            // Files:
            // 1.pdf
            // 2 (folder) / 2a.pdf
            // 3.pdf
            
            CreatePdf("1.pdf");
            CreatePdf(Path.Combine("2", "2a.pdf"));
            CreatePdf("3.pdf");

            var outputFile = Path.Combine(_testRoot, "output.pdf");
            using var doc = new PdfDocument();
            
            _processor.Execute(_testRoot, doc, outputFile);
            
            Assert.Equal(3, doc.PageCount);
            
            // Check logs for order
            var logText = string.Join("\n", _logs);
            var idx1 = logText.IndexOf("1.pdf");
            var idx2 = logText.IndexOf("Entrando em: 2");
            var idx2a = logText.IndexOf("2a.pdf");
            var idx3 = logText.IndexOf("3.pdf");

            Assert.True(idx1 != -1, "1.pdf processed");
            Assert.True(idx2 != -1, "Folder 2 entered");
            Assert.True(idx2a != -1, "2a.pdf processed");
            Assert.True(idx3 != -1, "3.pdf processed");

            Assert.True(idx1 < idx2, "1.pdf should be before folder 2");
            Assert.True(idx2 < idx2a, "Folder 2 should be entered before 2a.pdf");
            Assert.True(idx2a < idx3, "2a.pdf should be before 3.pdf");
        }

        [Fact]
        public void Execute_ShouldIgnoreNonPdfFiles()
        {
            CreatePdf("valid.pdf");
            File.WriteAllText(Path.Combine(_testRoot, "ignored.txt"), "hello");
            
            var outputFile = Path.Combine(_testRoot, "output.pdf");
            using var doc = new PdfDocument();
            
            _processor.Execute(_testRoot, doc, outputFile);
            
            Assert.Equal(1, doc.PageCount);
            Assert.DoesNotContain(_logs, s => s.Contains("ignored.txt"));
        }

        [Fact]
        public void Execute_ShouldIgnoreOutputPdfIfInSource()
        {
            CreatePdf("source.pdf");
            var outputFile = Path.Combine(_testRoot, "output.pdf");
            
            // Create the output file beforehand (simulate existing or being created)
            // Ideally processor shouldn't touch it even if it exists
            using (var d = new PdfDocument()) 
            {
                d.AddPage();
                d.Save(outputFile);
            }
            
            using var doc = new PdfDocument();
            _processor.Execute(_testRoot, doc, outputFile);
            
            // Should only merge source.pdf (1 page), not output.pdf (which had 1 page anyway, but let's assume we don't merge it)
            Assert.Equal(1, doc.PageCount);
            Assert.DoesNotContain(_logs, s => s.Contains("Lendo e mesclando: output.pdf"));
        }

        [Fact]
        public void Execute_ShouldHandleEmptyDirectory()
        {
            var outputFile = Path.Combine(_testRoot, "output.pdf");
            using var doc = new PdfDocument();
            
            _processor.Execute(_testRoot, doc, outputFile);
            
            Assert.Equal(0, doc.PageCount);
        }
    }
}
