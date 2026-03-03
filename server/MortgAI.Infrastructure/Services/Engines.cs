using System.Text.RegularExpressions;
using MortgAI.Core.Entities;
using MortgAI.Core.Interfaces;
using iText.Kernel.Pdf;

namespace MortgAI.Infrastructure.Services
{
    public class ClassificationEngine : IClassificationEngine
    {
        public string GetDocType(string text)
        {
            if (string.IsNullOrEmpty(text)) return "Unknown";
            
            if (Regex.IsMatch(text, "Loan Estimate|LE", RegexOptions.IgnoreCase)) return "Loan Estimate";
            if (Regex.IsMatch(text, "Closing Disclosure|CD", RegexOptions.IgnoreCase)) return "Closing Disclosure";
            if (Regex.IsMatch(text, "Flood|Standard Flood Hazard Determination", RegexOptions.IgnoreCase)) return "Flood Certificate";
            if (Regex.IsMatch(text, "Credit Report", RegexOptions.IgnoreCase)) return "Credit Report";
            if (Regex.IsMatch(text, "Bank Statement|Statement of Account", RegexOptions.IgnoreCase)) return "Bank Statement";
            
            return "General Document";
        }

        public string GetVersion(string text)
        {
            // Simple version detection based on years or specific identifiers
            var match = Regex.Match(text, @"v\d+\.\d+|\d{2}/\d{2}/\d{4}");
            return match.Success ? match.Value : "1.0";
        }

        public int GetPageCount(string filePath)
        {
            try
            {
                using var reader = new PdfReader(filePath);
                using var document = new PdfDocument(reader);
                return document.GetNumberOfPages();
            }
            catch
            {
                return 0;
            }
        }
    }

    public class RegexExtractionEngine : IExtractionEngine
    {
        public ICollection<ExtractedField> ExtractFields(string type, string text)
        {
            var fields = new List<ExtractedField>();
            
            // Example extractions:
            // 1. Borrower Name
            // 2. Loan Amount
            // 3. Interest Rate
            // 4. Property Address
            // 5. APR
            
            AddMatch(fields, "BorrowerName", text, @"(?i)Borrower:\s*(.*)");
            AddMatch(fields, "LoanAmount", text, @"(?i)Loan Amount:\s*\$?\s*([\d,.]+)", true);
            AddMatch(fields, "InterestRate", text, @"(?i)Interest Rate:\s*([\d.]+%?)", true);
            AddMatch(fields, "PropertyAddress", text, @"(?i)Property:\s*(.*)");
            AddMatch(fields, "APR", text, @"(?i)APR:\s*([\d.]+%?)", true);
            AddMatch(fields, "CreditScore", text, @"(?i)Credit Score:\s*(\d{3})", true);

            return fields;
        }

        public (double TotalDeposits, double MonthlyAverage) CalculateIncome(string text)
        {
            // Simple logic: find all dollar amounts that look like deposits
            // For a bank statement, we look for "Deposit", "Credit", "ACH", etc.
            var matches = Regex.Matches(text, @"(?i)(?:Deposit|ACH Credit|CR)\s*\$?\s*([\d,]+\.\d{2})");
            double total = 0;
            int count = 0;
            
            foreach (Match match in matches)
            {
                if (double.TryParse(match.Groups[1].Value.Replace(",", ""), out double val))
                {
                    total += val;
                    count++;
                }
            }
            
            // Assume 1 month for now
            return (total, total);
        }

        private void AddMatch(ICollection<ExtractedField> list, string key, string text, string pattern, bool isNumeric = false)
        {
            var match = Regex.Match(text, pattern);
            if (match.Success)
            {
                list.Add(new ExtractedField 
                { 
                    Key = key, 
                    Value = match.Groups[1].Value.Trim(),
                    DataType = isNumeric ? "Number" : "Text"
                });
            }
        }
    }
}
