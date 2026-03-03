using MortgAI.Core.Entities;

namespace MortgAI.Core.Interfaces
{
    public interface IOCREngine
    {
        Task<string> ExtractTextAsync(string filePath);
    }

    public interface IClassificationEngine
    {
        string GetDocType(string text);
        string GetVersion(string text);
        int GetPageCount(string filePath);
    }

    public interface IExtractionEngine
    {
        ICollection<ExtractedField> ExtractFields(string type, string text);
        (double TotalDeposits, double MonthlyAverage) CalculateIncome(string text);
    }

    public interface IRuleEngine
    {
        ICollection<RuleResult> ValidateRules(string type, ICollection<ExtractedField> fields);
    }

    public interface IExportEngine
    {
        byte[] GenerateExcel(Document document);
        byte[] GenerateWord(Document document);
    }
}
