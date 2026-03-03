using ClosedXML.Excel;
using MortgAI.Core.Entities;
using MortgAI.Core.Interfaces;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;

namespace MortgAI.Infrastructure.Services
{
    public class ExportEngine : IExportEngine
    {
        public byte[] GenerateExcel(Document document)
        {
            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("Document Summary");
            
            worksheet.Cell(1, 1).Value = "Document Name";
            worksheet.Cell(1, 2).Value = document.FileName;
            worksheet.Cell(2, 1).Value = "Type";
            worksheet.Cell(2, 2).Value = document.DocumentType;
            worksheet.Cell(3, 1).Value = "Page Count";
            worksheet.Cell(3, 2).Value = document.PageCount;

            int row = 5;
            worksheet.Cell(row++, 1).Value = "Extracted Fields";
            worksheet.Cell(row, 1).Value = "Key";
            worksheet.Cell(row, 2).Value = "Value";
            row++;

            foreach (var field in document.Fields)
            {
                worksheet.Cell(row, 1).Value = field.Key;
                worksheet.Cell(row, 2).Value = field.Value;
                row++;
            }

            row += 2;
            worksheet.Cell(row++, 1).Value = "Rule Results";
            worksheet.Cell(row, 1).Value = "Rule";
            worksheet.Cell(row, 2).Value = "Status";
            worksheet.Cell(row, 3).Value = "Message";
            row++;

            foreach (var rule in document.RuleResults)
            {
                worksheet.Cell(row, 1).Value = rule.RuleName;
                worksheet.Cell(row, 2).Value = rule.IsPassed ? "PASS" : "FAIL";
                worksheet.Cell(row, 3).Value = rule.Message;
                row++;
            }

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            return stream.ToArray();
        }

        public byte[] GenerateWord(Document document)
        {
            using var stream = new MemoryStream();
            using (var doc = WordprocessingDocument.Create(stream, WordprocessingDocumentType.Document))
            {
                var mainParts = doc.AddMainDocumentPart();
                mainParts.Document = new DocumentFormat.OpenXml.Wordprocessing.Document();
                var body = mainParts.Document.AppendChild(new Body());

                body.AppendChild(new Paragraph(new Run(new Text("MortgAI Indexer - Document Summary")) { RunProperties = new RunProperties(new FontSize { Val = "32" }, new Bold()) }));
                body.AppendChild(new Paragraph(new Run(new Text($"File: {document.FileName}"))));
                body.AppendChild(new Paragraph(new Run(new Text($"Type: {document.DocumentType}"))));
                body.AppendChild(new Paragraph(new Run(new Text($"Pages: {document.PageCount}"))));

                body.AppendChild(new Paragraph(new Run(new Text("Extracted Data:")) { RunProperties = new RunProperties(new Bold()) }));
                foreach (var field in document.Fields)
                {
                    body.AppendChild(new Paragraph(new Run(new Text($"{field.Key}: {field.Value}"))));
                }

                body.AppendChild(new Paragraph(new Run(new Text("Compliance Check:")) { RunProperties = new RunProperties(new Bold()) }));
                foreach (var rule in document.RuleResults)
                {
                    body.AppendChild(new Paragraph(new Run(new Text($"{rule.RuleName}: {(rule.IsPassed ? "PASS" : "FAIL")} - {rule.Message}"))));
                }
            }
            return stream.ToArray();
        }
    }
}
