using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using SCC_SNAP_Track.Models;

namespace SCC_SNAP_Track.Services;

public class DtrPdfService
{
    public byte[] GeneratePdf(StudentProfile student, DateTime periodStart, DateTime periodEnd,
        List<AttendanceRecord> records, double totalHours)
    {
        var monthLabel = periodStart.ToString("MMMM yyyy");
        var daysInMonth = DateTime.DaysInMonth(periodStart.Year, periodStart.Month);

        // Index attendance by day-of-month for quick lookup while building rows 1..31
        var byDay = records.ToDictionary(r => r.Date.Day, r => r);

        // Grand total split into whole hours + remaining minutes, matching
        // the two separate "Hours" / "Minutes" columns on the paper form.
        var totalMinutesWhole = (int)Math.Round(totalHours * 60);
        var grandTotalHours = totalMinutesWhole / 60;
        var grandTotalMinutes = totalMinutesWhole % 60;

        var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A5);
                page.Margin(24);
                page.DefaultTextStyle(x => x.FontSize(8.5f).FontFamily("Arial"));

                page.Header().Column(col =>
                {
                    col.Item().AlignCenter().Text("Southern Christian College").FontFamily("Old English Text MT").FontSize(13);
                    col.Item().AlignCenter().Text("United Church of Christ in the Philippines").FontSize(8);
                    col.Item().AlignCenter().Text("Midsayap, Cotabato").FontSize(8);
                    col.Item().PaddingTop(8).AlignCenter().Text("DAILY TIME RECORD").Bold().FontSize(14);
                    col.Item().AlignCenter().Text("-oOo-").FontSize(8);

                    col.Item().PaddingTop(10).Text(t =>
                    {
                        t.Span("Name: ").SemiBold();
                        t.Span(student.FullName.ToUpper());
                    });
                    col.Item().Text(t =>
                    {
                        t.Span("For the month of: ").SemiBold();
                        t.Span(monthLabel);
                    });
                    col.Item().Text(t =>
                    {
                        t.Span("Official hours for arrival and departure: ").SemiBold();
                        t.Span("Regular days 8:00am-12:00pm / 1:00pm-5:00pm").FontSize(7.5f);
                    });
                });

                page.Content().PaddingTop(10).Table(table =>
                {
                    table.ColumnsDefinition(columns =>
                    {
                        columns.ConstantColumn(22);  // Day
                        columns.RelativeColumn();    // AM Arrival
                        columns.RelativeColumn();    // AM Departure
                        columns.RelativeColumn();    // PM Arrival
                        columns.RelativeColumn();    // PM Departure
                        columns.ConstantColumn(32);  // Hours
                        columns.ConstantColumn(32);  // Minutes
                    });

                    table.Header(header =>
                    {
                        header.Cell().RowSpan(2).Element(HeaderCellStyle).AlignMiddle().Text("Day");
                        header.Cell().ColumnSpan(2).Element(HeaderCellStyle).Text("A.M.");
                        header.Cell().ColumnSpan(2).Element(HeaderCellStyle).Text("P.M.");
                        header.Cell().ColumnSpan(2).Element(HeaderCellStyle).Text("Total");

                        header.Cell().Element(HeaderCellStyle).Text("Arrival");
                        header.Cell().Element(HeaderCellStyle).Text("Departure");
                        header.Cell().Element(HeaderCellStyle).Text("Arrival");
                        header.Cell().Element(HeaderCellStyle).Text("Departure");
                        header.Cell().Element(HeaderCellStyle).Text("Hours");
                        header.Cell().Element(HeaderCellStyle).Text("Min.");

                        static IContainer HeaderCellStyle(IContainer c) =>
                            c.Background(Colors.Grey.Lighten2).Border(0.5f).Padding(2).AlignCenter().DefaultTextStyle(x => x.FontSize(7.5f));
                    });

                    for (int day = 1; day <= daysInMonth; day++)
                    {
                        var hasRecord = byDay.TryGetValue(day, out var rec);
                        var (dayHours, dayMinutes) = SplitHoursMinutes(hasRecord ? rec!.TotalHours : 0);

                        table.Cell().Element(BodyCellStyle).Text(day.ToString());
                        table.Cell().Element(BodyCellStyle)
                            .Text(hasRecord && rec!.AmTimeIn.HasValue ? rec.AmTimeIn!.Value.ToString("h:mm tt") : "");
                        table.Cell().Element(BodyCellStyle)
                            .Text(hasRecord && rec!.AmTimeOut.HasValue ? rec.AmTimeOut!.Value.ToString("h:mm tt") : "");
                        table.Cell().Element(BodyCellStyle)
                            .Text(hasRecord && rec!.PmTimeIn.HasValue ? rec.PmTimeIn!.Value.ToString("h:mm tt") : "");
                        table.Cell().Element(BodyCellStyle)
                            .Text(hasRecord && rec!.PmTimeOut.HasValue ? rec.PmTimeOut!.Value.ToString("h:mm tt") : "");
                        table.Cell().Element(BodyCellStyle)
                            .Text(hasRecord && dayHours > 0 ? dayHours.ToString() : "");
                        table.Cell().Element(BodyCellStyle)
                            .Text(hasRecord && dayMinutes > 0 ? dayMinutes.ToString() : "");

                        static IContainer BodyCellStyle(IContainer c) =>
                            c.BorderBottom(0.5f).BorderLeft(0.5f).BorderRight(0.5f).Padding(2).AlignCenter().DefaultTextStyle(x => x.FontSize(8));
                    }

                    table.Cell().ColumnSpan(5).Element(c => c.Border(0.5f).Padding(3))
                        .AlignRight().Text("GRAND TOTAL").Bold();
                    table.Cell().Element(c => c.Border(0.5f).Padding(3))
                        .AlignCenter().Text(grandTotalHours.ToString()).Bold();
                    table.Cell().Element(c => c.Border(0.5f).Padding(3))
                        .AlignCenter().Text(grandTotalMinutes.ToString()).Bold();
                });

                page.Footer().PaddingTop(14).Column(col =>
                {
                    col.Item().Text("I certify on my honor that the above is a true and correct report of the " +
                        "hours of work performed, record of which was made daily at the time of arrival and " +
                        "departure from office.").FontSize(7.5f);

                    col.Item().PaddingTop(24).LineHorizontal(0.5f).LineColor(Colors.Black);
                    col.Item().AlignCenter().Text("VERIFIED as to the prescribed office hours:").FontSize(7.5f);

                    col.Item().PaddingTop(20).LineHorizontal(0.5f).LineColor(Colors.Black);
                    col.Item().AlignCenter().Text("In Charge").FontSize(8);
                });
            });
        });

        return document.GeneratePdf();
    }

    private static (int hours, int minutes) SplitHoursMinutes(double totalHours)
    {
        var totalMinutes = (int)Math.Round(totalHours * 60);
        return (totalMinutes / 60, totalMinutes % 60);
    }
}