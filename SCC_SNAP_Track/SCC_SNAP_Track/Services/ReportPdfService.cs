using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using SCC_SNAP_Track.Models;

namespace SCC_SNAP_Track.Services;

public class ReportPdfService
{
    public byte[] GeneratePdf(StudentProfile student, DateTime periodStart, DateTime periodEnd,
        double totalHoursRendered, int totalPresentDays, int totalAbsentDays)
    {
        var monthLabel = periodStart.ToString("MMMM yyyy");
        var remainingHours = Math.Max(0, student.HoursRequired - student.HoursCompleted);
        var progressPct = student.HoursRequired > 0
            ? Math.Min(100, Math.Round((double)student.HoursCompleted / student.HoursRequired * 100, 1))
            : 0;

        var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A5);
                page.Margin(28);
                page.DefaultTextStyle(x => x.FontSize(9).FontFamily("Arial"));

                page.Header().Column(col =>
                {
                    col.Item().AlignCenter().Text("Southern Christian College").FontFamily("Old English Text MT").FontSize(13);
                    col.Item().AlignCenter().Text("United Church of Christ in the Philippines").FontSize(8);
                    col.Item().AlignCenter().Text("Midsayap, Cotabato").FontSize(8);
                    col.Item().PaddingTop(8).AlignCenter().Text("OJT HOURS SUMMARY REPORT").Bold().FontSize(14);

                    col.Item().PaddingTop(10).Text(t => { t.Span("Name: ").SemiBold(); t.Span(student.FullName.ToUpper()); });
                    col.Item().Text(t => { t.Span("Program: ").SemiBold(); t.Span(student.Program?.Code ?? "—"); });
                    col.Item().Text(t => { t.Span("Company: ").SemiBold(); t.Span(student.Company?.CompanyName ?? "Not yet assigned"); });
                    col.Item().Text(t => { t.Span("Period: ").SemiBold(); t.Span(monthLabel); });
                });

                page.Content().PaddingTop(14).Table(table =>
                {
                    table.ColumnsDefinition(columns =>
                    {
                        columns.RelativeColumn();
                        columns.RelativeColumn();
                    });

                    void Row(string label, string value)
                    {
                        table.Cell().Element(c => c.Border(0.5f).Padding(6)).Text(label).SemiBold();
                        table.Cell().Element(c => c.Border(0.5f).Padding(6)).AlignRight().Text(value);
                    }

                    Row("Hours Rendered This Period", $"{totalHoursRendered:0.##} hrs");
                    Row("Present Days This Period", $"{totalPresentDays}");
                    Row("Absent Days This Period", $"{totalAbsentDays}");
                    Row("Total Hours Required", $"{student.HoursRequired} hrs");
                    Row("Total Hours Completed (All Time)", $"{student.HoursCompleted} hrs");
                    Row("Hours Remaining", $"{remainingHours} hrs");
                    Row("Overall Progress", $"{progressPct}%");
                });

                page.Footer().PaddingTop(24).Column(col =>
                {
                    col.Item().LineHorizontal(0.5f).LineColor(Colors.Black);
                    col.Item().PaddingTop(30).AlignCenter().Text("Coordinator / Supervisor Signature").FontSize(8);
                    col.Item().PaddingTop(10).AlignCenter().Text(t =>
                    {
                        t.Span("Generated on ").FontSize(7.5f);
                        t.Span(DateTime.Now.ToString("MMM d, yyyy h:mm tt")).FontSize(7.5f);
                    });
                });
            });
        });

        return document.GeneratePdf();
    }
}