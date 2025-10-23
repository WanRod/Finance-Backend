using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace Project.Finance.Domain.Reports;

public class BaseReport(string title, DateOnly? initialDate = null, DateOnly? finalDate = null) : IDocument
{
    public void Compose(IDocumentContainer container)
    {
        container.Page(page =>
        {
            page.PageColor(Colors.White);
            page.Size(PageSizes.A4);
            page.Margin(1f, Unit.Centimetre);
            page.DefaultTextStyle(x => x.FontSize(12).FontFamily("Times New Roman").FontColor(Colors.Black));

            page.Header().Element(Header);
            page.Content().Element(Content);
            page.Footer().Element(Footer);
        });
    }

    protected virtual void Header(IContainer container)
    {
        container
            .PaddingBottom(14)
            .Column(column =>
            {
                column.Item().Text(title).FontSize(16).Bold().AlignCenter();

                if (initialDate is not null && finalDate is not null)
                {
                    column.Item().Text($"{initialDate:dd/MM/yyyy} até {finalDate:dd/MM/yyyy}").FontSize(10).FontColor(Colors.Grey.Darken2).AlignCenter();
                }
            });
    }

    protected virtual void Content(IContainer container)
    {

    }

    protected virtual void Footer(IContainer container)
    {
        container
        .Column(column =>
        {
            DateTime dateTime = DateTime.Now;
            column.Item().Row(row =>
            {
                row.RelativeItem().Text($"Criado em {dateTime:dd/MM/yyyy} às {dateTime:HH:mm}")
                    .FontSize(10)
                    .FontColor(Colors.Grey.Darken2)
                    .AlignLeft();

                row.RelativeItem().AlignRight().Text(text =>
                {
                    text.Span("Página ").FontSize(10).FontColor(Colors.Grey.Darken2);
                    text.CurrentPageNumber().FontSize(10).FontColor(Colors.Grey.Darken2);
                    text.Span(" de ").FontSize(10).FontColor(Colors.Grey.Darken2);
                    text.TotalPages().FontSize(10).FontColor(Colors.Grey.Darken2);
                });
            });
        });

    }
}
