using System.Diagnostics;
using MortgAI.Core.Interfaces;
using iText.Kernel.Pdf;
using iText.Kernel.Pdf.Canvas.Parser;
using System.Text;

namespace MortgAI.Infrastructure.Services
{
    public class TesseractOCREngine : IOCREngine
    {
        public async Task<string> ExtractTextAsync(string filePath)
        {
            // First, try extraction via iText
            string text = ExtractDirectly(filePath);
            
            if (string.IsNullOrWhiteSpace(text) || text.Length < 100) // Empirical threshold
            {
                // Fallback to OCR
                text = await RunOCR(filePath);
            }
            
            return text;
        }

        private string ExtractDirectly(string filePath)
        {
            var sb = new StringBuilder();
            try
            {
                using var reader = new PdfReader(filePath);
                using var document = new PdfDocument(reader);
                for (int i = 1; i <= document.GetNumberOfPages(); i++)
                {
                    sb.AppendLine(PdfTextExtractor.GetTextFromPage(document.GetPage(i)));
                }
            }
            catch { }
            return sb.ToString();
        }

        private async Task<string> RunOCR(string filePath)
        {
            // Tesseract command: tesseract input output-base -l eng pdf
            // For MVP, we'll try running tesseract on the PDF directly if supported,
            // or assume it's pre-converted.
            string outputPath = Path.Combine(Path.GetTempPath(), Path.GetFileNameWithoutExtension(filePath));
            
            var psi = new ProcessStartInfo("tesseract", $"\"{filePath}\" \"{outputPath}\" -l eng")
            {
                CreateNoWindow = true,
                UseShellExecute = false,
                RedirectStandardError = true,
                RedirectStandardOutput = true
            };

            using var process = Process.Start(psi);
            if (process == null) return "OCR Engine not found";

            await process.WaitForExitAsync();

            string txtFile = outputPath + ".txt";
            if (File.Exists(txtFile))
            {
                string result = await File.ReadAllTextAsync(txtFile);
                File.Delete(txtFile);
                return result;
            }

            return "OCR Processing Failed";
        }
    }
}
