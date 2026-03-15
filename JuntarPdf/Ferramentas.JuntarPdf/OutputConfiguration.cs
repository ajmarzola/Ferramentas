using System;
using System.IO;

namespace Ferramentas.JuntarPdf
{
    public static class OutputConfiguration
    {
        public static string GetOutputFilename(string? userInput)
        {
            string defaultName = GenerateDefaultName();

            if (string.IsNullOrWhiteSpace(userInput))
            {
                return defaultName;
            }

            string validName = userInput.Trim();

            if (validName.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
            {
                return defaultName;
            }

            if (!validName.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase))
            {
                validName += ".pdf";
            }

            return validName;
        }

        private static string GenerateDefaultName()
        {
            return $"Merge_Completo_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";
        }
    }
}
