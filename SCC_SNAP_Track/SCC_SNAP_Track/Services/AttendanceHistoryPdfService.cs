using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using SCC_SNAP_Track.Models;

namespace SCC_SNAP_Track.Services;

public class AttendanceHistoryPdfService
{
    public byte[] GeneratePdf(StudentProfile student, DateTime periodStart, DateTime periodEnd, List<AttendanceRecord> records)
    {
        var monthLabel = periodStart.ToString("MMMM yyyy");
        var totalHours = records.Sum(r => r.TotalHours);

        var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(28);
                page.DefaultTextStyle(x => x.FontSize(9).FontFamily("Arial"));

                page.Header().Column(col =>
                {
                    col.Item().AlignCenter().Text("Southern Christian College").FontFamily("Old English Text MT").FontSize(14);
                    col.Item().AlignCenter().Text("United Church of Christ in the Philippines").FontSize(8);
                    col.Item().AlignCenter().Text("Midsayap, Cotabato").FontSize(8);
                    col.Item().PaddingTop(8).AlignCenter().Text("ATTENDANCE HISTORY").Bold().FontSize(14);

                    col.Item().PaddingTop(10).Text(t => { t.Span("Name: ").SemiBold(); t.Span(student.FullName.ToUpper()); });
                    col.Item().Text(t => { t.Span("Period: ").SemiBold(); t.Span(monthLabel); });
                });

                page.Content().PaddingTop(10).Table(table =>
                {
                    table.ColumnsDefinition(columns =>
                    {
                        columns.RelativeColumn(2);   // Date
                        columns.RelativeColumn(1.5f); // Day
                        columns.RelativeColumn(1.5f); // AM In
                        columns.RelativeColumn(1.5f); // AM Out
                        columns.RelativeColumn(1.5f); // PM In
                        columns.RelativeColumn(1.5f); // PM Out
                        columns.RelativeColumn(1);    // Hours
                        columns.RelativeColumn(1.5f); // Status
                    });

                    table.Header(header =>
                    {
                        header.Cell().Element(HeaderCellStyle).Text("Date");
                        header.Cell().Element(HeaderCellStyle).Text("Day");
                        header.Cell().Element(HeaderCellStyle).Text("AM In");
                        header.Cell().Element(HeaderCellStyle).Text("AM Out");
                        header.Cell().Element(HeaderCellStyle).Text("PM In");
                        header.Cell().Element(HeaderCellStyle).Text("PM Out");
                        header.Cell().Element(HeaderCellStyle).Text("Hours");
                        header.Cell().Element(HeaderCellStyle).Text("Status");

                        static IContainer HeaderCellStyle(IContainer c) =>
                            c.Background(Colors.Grey.Lighten2).Border(0.5f).Padding(4).AlignCenter().DefaultTextStyle(x => x.FontSize(8));
                    });

                    foreach (var r in records.OrderBy(r => r.Date))
                    {
                        table.Cell().Element(BodyCellStyle).Text(r.Date.ToString("MMM d, yyyy"));
                        table.Cell().Element(BodyCellStyle).AlignCenter().Text(r.Date.ToString("dddd"));
                        table.Cell().Element(BodyCellStyle).AlignCenter().Text(r.AmTimeIn?.ToString("h:mm tt") ?? "—");
                        table.Cell().Element(BodyCellStyle).AlignCenter().Text(r.AmTimeOut?.ToString("h:mm tt") ?? "—");
                        table.Cell().Element(BodyCellStyle).AlignCenter().Text(r.PmTimeIn?.ToString("h:mm tt") ?? "—");
                        table.Cell().Element(BodyCellStyle).AlignCenter().Text(r.PmTimeOut?.ToString("h:mm tt") ?? "—");
                        table.Cell().Element(BodyCellStyle).AlignCenter().Text(r.TotalHours.ToString("0.##"));
                        table.Cell().Element(BodyCellStyle).AlignCenter().Text(CompletionLabel(r));

                        static IContainer BodyCellStyle(IContainer c) =>
                            c.BorderBottom(0.5f).BorderLeft(0.5f).BorderRight(0.5f).Padding(4).DefaultTextStyle(x => x.FontSize(8));
                    }

                    table.Cell().ColumnSpan(6).Element(c => c.Border(0.5f).Padding(4))
                        .AlignRight().Text("TOTAL").Bold();
                    table.Cell().ColumnSpan(2).Element(c => c.Border(0.5f).Padding(4))
                        .AlignCenter().Text($"{totalHours:0.##} hrs").Bold();
                });

                page.Footer().PaddingTop(20).AlignCenter().Text(t =>
                {
                    t.Span("Generated on ").FontSize(7.5f);
                    t.Span(DateTime.Now.ToString("MMM d, yyyy h:mm tt")).FontSize(7.5f);
                });
            });
        });

        return document.GeneratePdf();
    }

    // No per-punch approval status anymore (every saved punch already passed
    // the geofence check), so this reflects how much of the day was logged.
    private static string CompletionLabel(AttendanceRecord r) => r switch
    {
        _ when r.IsFullDayComplete => "Complete",
        _ when r.IsAmComplete || r.IsPmComplete => "Partial",
        _ => "In Progress"
    };
}