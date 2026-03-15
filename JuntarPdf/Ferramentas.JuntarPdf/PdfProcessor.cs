using System;
using System.IO;
using System.Linq;
using PdfSharp.Pdf;
using PdfSharp.Pdf.IO;

namespace Ferramentas.JuntarPdf
{
    public class PdfProcessor
    {
        private readonly Action<string> _logMsg;
        private readonly Action<string> _logError;

        public PdfProcessor(Action<string>? logMsg = null, Action<string>? logError = null)
        {
            _logMsg = logMsg ?? (msg => { });
            _logError = logError ?? (msg => { });
        }

        public void Execute(string rootPath, PdfDocument outputDocument, string outputFilePathToIgnore)
        {
             ProcessDirectory(rootPath, outputDocument, outputFilePathToIgnore);
        }

        private void ProcessDirectory(string currentPath, PdfDocument outputDocument, string outputFilePathToIgnore)
        {
            try
            {
                DirectoryInfo dirInfo = new DirectoryInfo(currentPath);
                
                // Get all files and directories combined
                FileSystemInfo[] items = dirInfo.GetFileSystemInfos();
                
                // CRITICAL RULE: Sort files and directories together alphabetically by name
                var sortedItems = items.OrderBy(i => i.Name).ToList();

                foreach (var item in sortedItems)
                {
                    try
                    {
                        // Check if it is a directory
                        if (item is DirectoryInfo subDir)
                        {
                            _logMsg($"[Diretório] Entrando em: {subDir.Name}");
                            ProcessDirectory(subDir.FullName, outputDocument, outputFilePathToIgnore);
                        }
                        // Check if it is a file
                        else if (item is FileInfo file)
                        {
                            // Filter for .pdf files and ensure we don't try to merge the output file itself
                            if (file.Extension.Equals(".pdf", StringComparison.OrdinalIgnoreCase))
                            {
                                if (file.FullName.Equals(outputFilePathToIgnore, StringComparison.OrdinalIgnoreCase))
                                {
                                    // Ignore the output file if it exists
                                    continue; 
                                }

                                MergePdfFile(file, outputDocument);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        // Log error for individual item but continue processing others
                        _logError($"[Erro] Falha ao processar item '{item.Name}': {ex.Message}");
                    }
                }
            }
            catch (UnauthorizedAccessException)
            {
                _logError($"[Aviso] Sem permissão de acesso ao diretório: {currentPath}");
            }
            catch (DirectoryNotFoundException)
            {
                _logError($"[Aviso] Diretório não encontrado: {currentPath}");
            }
            catch (Exception ex)
            {
                _logError($"[Erro] Falha ao listar diretório {currentPath}: {ex.Message}");
            }
        }

        private void MergePdfFile(FileInfo fileInfo, PdfDocument outputDocument)
        {
            _logMsg($"[Arquivo] Lendo e mesclando: {fileInfo.Name} ... ");
            try
            {
                // Open the source document in Import mode
                using (PdfDocument inputDocument = PdfReader.Open(fileInfo.FullName, PdfDocumentOpenMode.Import))
                {
                    int pageCount = inputDocument.PageCount;
                    for (int idx = 0; idx < pageCount; idx++)
                    {
                        // Get the page from the input document
                        PdfPage page = inputDocument.Pages[idx];
                        // Add the page to the output document
                        outputDocument.AddPage(page);
                    }
                }
                _logMsg("OK");
            }
            catch (PdfSharp.Pdf.IO.PdfReaderException pdfEx)
            {
                _logError($"FALHA (PDF Inválido/Protegido: {pdfEx.Message})");
            }
            catch (IOException ioEx)
            {
                _logError($"FALHA (Erro de I/O: {ioEx.Message})");
            }
            catch (Exception ex)
            {
                _logError($"FALHA ({ex.GetType().Name}: {ex.Message})");
            }
        }
    }
}
