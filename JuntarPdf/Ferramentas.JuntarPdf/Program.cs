using System;
using System.Buffers;
using System.IO;
using System.Linq;
using System.Text;
using PdfSharp.Pdf;
using PdfSharp.Pdf.IO;

namespace Ferramentas.JuntarPdf
{
    class Program
    {
        static void Main(string[] args)
        {
            // Register encoding provider for PdfSharp to handle ANSI encodings if needed
            System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);

            Console.WriteLine("=== Consolidador de PDFs ===");
            Console.WriteLine("Este programa mescla arquivos PDF de um diretório e seus subdiretórios em um único arquivo.");
            
            string rootPath = "";
            while (true)
            {
                Console.Write("\nDigite o caminho do diretório raiz: ");
                string? inputPath = Console.ReadLine();
                if (inputPath != null)
                {
                    rootPath = inputPath.Trim();
                    if (!string.IsNullOrWhiteSpace(rootPath) && Directory.Exists(rootPath))
                    {
                        break;
                    }
                }
                Console.WriteLine("Caminho inválido ou diretório não encontrado. Tente novamente.");
            }

            // Define output file name in the root directory
            Console.Write("\nDigite o nome do arquivo de saída (ou Enter para padrão): ");
            string? inputFilename = Console.ReadLine();
            string outputFilename = OutputConfiguration.GetOutputFilename(inputFilename);
            
            Console.WriteLine($"Nome do arquivo final: {outputFilename}");

            string outputFilePath = Path.Combine(rootPath, outputFilename);

            Console.WriteLine($"\nArquivo de saída será gerado em: {outputFilePath}");
            
            // Using PdfSharp to create the output document
            using (PdfDocument outputDocument = new PdfDocument())
            {
                Console.WriteLine("\nIniciando processamento...");
                
                try
                {
                    // Create PdfProcessor with console logging
                    var processor = new PdfProcessor(
                        logMsg: Console.WriteLine,
                        logError: Console.WriteLine
                    );

                    // Start recursive processing
                    processor.Execute(rootPath, outputDocument, outputFilePath);

                    if (outputDocument.PageCount > 0)
                    {
                        Console.WriteLine($"\nSalvando arquivo final...");
                        outputDocument.Save(outputFilePath);
                        Console.WriteLine($"Concluído com sucesso! Arquivo salvo em: {outputFilePath}");
                    }
                    else
                    {
                        Console.WriteLine("\nNenhum arquivo PDF foi encontrado ou processado.");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"\nErro fatal durante a execução: {ex.Message}");
                }
            }

            Console.WriteLine("\nPressione qualquer tecla para sair...");
            Console.ReadKey();
        }
    }
}
