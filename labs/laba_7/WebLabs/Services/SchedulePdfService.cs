using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using WebLabs.DAL.Entities;
using WebLabs.Models;

namespace WebLabs.Services;

public sealed class SchedulePdfService
{
    public byte[] Create(IReadOnlyList<Lesson> lessons, int? selectedDay)
    {
        var ordered = lessons.OrderBy(x => x.Day).ThenBy(x => x.StartsAt).ToArray();
        var period = selectedDay.HasValue
            ? ScheduleViewModel.Days[selectedDay.Value - 1]
            : "Понедельник - суббота";

        return Document.Create(document =>
        {
            document.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(28);
                page.DefaultTextStyle(style => style.FontFamily("Lato").FontSize(9).FontColor("#202020"));

                page.Header().PaddingBottom(14).Column(header =>
                {
                    header.Item().Text("Расписание занятий").FontSize(19).Bold();
                    header.Item().PaddingTop(5).Text($"{period} | Повторяется каждую неделю");
                });

                page.Content().Table(table =>
                {
                    table.ColumnsDefinition(columns =>
                    {
                        columns.RelativeColumn(1.25f);
                        columns.RelativeColumn(1.1f);
                        columns.RelativeColumn(2.3f);
                        columns.RelativeColumn(1.35f);
                        columns.RelativeColumn(1.8f);
                        columns.RelativeColumn(1.5f);
                    });

                    table.Header(header =>
                    {
                        foreach (var title in new[] { "День", "Время", "Предмет", "Тип занятия", "Преподаватель", "Аудитория / корпус" })
                            header.Cell().Element(HeaderCell).Text(title).Bold();
                    });

                    if (ordered.Length == 0)
                    {
                        table.Cell().ColumnSpan(6).Element(BodyCell)
                            .Text("На выбранный период занятия не добавлены.");
                    }
                    else
                    {
                        foreach (var lesson in ordered)
                        {
                            table.Cell().Element(BodyCell).Text(ScheduleViewModel.Days[lesson.Day - 1]);
                            table.Cell().Element(BodyCell)
                                .Text($"{lesson.StartsAt:HH:mm}-{lesson.EndsAt:HH:mm}");
                            table.Cell().Element(BodyCell).Text(lesson.Subject);
                            table.Cell().Element(BodyCell).Text(lesson.Kind);
                            table.Cell().Element(BodyCell).Text(OrBlank(lesson.Teacher));
                            table.Cell().Element(BodyCell).Text(OrBlank(lesson.Room));
                        }
                    }
                });

                page.Footer().PaddingTop(10).Row(row =>
                {
                    row.RelativeItem().Text("Пары | Личное расписание").FontSize(8).FontColor("#555555");
                    row.AutoItem().Text(text =>
                    {
                        text.Span("Страница ");
                        text.CurrentPageNumber();
                        text.Span(" / ");
                        text.TotalPages();
                    });
                });
            });
        }).GeneratePdf();
    }

    private static string OrBlank(string value) => string.IsNullOrWhiteSpace(value) ? "-" : value;

    private static IContainer HeaderCell(IContainer container) =>
        container.Border(0.5f).BorderColor("#9A9A9A").Background("#EEEEEE")
            .Padding(4).AlignMiddle();

    private static IContainer BodyCell(IContainer container) =>
        container.Border(0.5f).BorderColor("#9A9A9A")
            .MinHeight(24).Padding(4).AlignMiddle();
}
