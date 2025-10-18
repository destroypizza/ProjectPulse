using System.Text.Json;
using ProjectPulse.Core.Models;

namespace ProjectPulse.Core.Services;

public class ReportService
{
    public async Task<string> GenerateCsvReportAsync(List<Task> tasks)
    {
        var csv = new System.Text.StringBuilder();
        csv.AppendLine("ID,Title,Description,Status,Priority,CreatedAt,DueDate,Project,Sprint");

        foreach (var task in tasks)
        {
            csv.AppendLine($"{task.Id},{EscapeCsv(task.Title)},{EscapeCsv(task.Description)},{task.Status},{task.Priority},{task.CreatedAt:yyyy-MM-dd},{task.DueDate?.ToString("yyyy-MM-dd")},{EscapeCsv(task.Project?.Name ?? "")},{EscapeCsv(task.Sprint?.Name ?? "")}");
        }

        return csv.ToString();
    }

    public async Task<byte[]> GeneratePdfReportAsync(List<Task> tasks)
    {
        // Простая реализация PDF через HTML
        var html = GenerateHtmlReport(tasks);
        
        // В реальном приложении здесь бы использовалась библиотека типа iTextSharp или PdfSharp
        // Для MVP возвращаем пустой массив
        return Array.Empty<byte>();
    }

    private string GenerateHtmlReport(List<Task> tasks)
    {
        var html = $@"
        <html>
        <head>
            <title>ProjectPulse Report</title>
            <style>
                body {{ font-family: Arial, sans-serif; margin: 20px; }}
                table {{ border-collapse: collapse; width: 100%; }}
                th, td {{ border: 1px solid #ddd; padding: 8px; text-align: left; }}
                th {{ background-color: #f2f2f2; }}
            </style>
        </head>
        <body>
            <h1>ProjectPulse Task Report</h1>
            <p>Generated on: {DateTime.Now:yyyy-MM-dd HH:mm:ss}</p>
            <table>
                <tr>
                    <th>ID</th>
                    <th>Title</th>
                    <th>Status</th>
                    <th>Priority</th>
                    <th>Created</th>
                    <th>Due Date</th>
                    <th>Project</th>
                </tr>";

        foreach (var task in tasks)
        {
            html += $@"
                <tr>
                    <td>{task.Id}</td>
                    <td>{task.Title}</td>
                    <td>{task.Status}</td>
                    <td>{task.Priority}</td>
                    <td>{task.CreatedAt:yyyy-MM-dd}</td>
                    <td>{task.DueDate?.ToString("yyyy-MM-dd")}</td>
                    <td>{task.Project?.Name ?? ""}</td>
                </tr>";
        }

        html += @"
            </table>
        </body>
        </html>";

        return html;
    }

    private static string EscapeCsv(string value)
    {
        if (string.IsNullOrEmpty(value))
            return "";
        
        if (value.Contains(",") || value.Contains("\"") || value.Contains("\n"))
        {
            return $"\"{value.Replace("\"", "\"\"")}\"";
        }
        
        return value;
    }
}
