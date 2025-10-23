using Project.Finance.Domain.Entites;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System.Globalization;

namespace Project.Finance.Domain.Reports;

public class OutputReport(List<Output> outputs, DateOnly? initialDate, DateOnly? finalDate) : BaseReport("Relatório de Saídas", initialDate, finalDate)
{
    private IContainer CellStyle(IContainer container) => container.BorderBottom(1).Padding(4).AlignMiddle();

    protected override void Content(IContainer container)
    {
        container.Column(column =>
        {
            column.Item().Table(table =>
            {
                table.ColumnsDefinition(columns =>
                {
                    columns.RelativeColumn(0.8f);
                    columns.RelativeColumn(1.2f);
                    columns.RelativeColumn(0.6f);
                    columns.RelativeColumn(0.6f);
                });

                table.Header(header =>
                {
                    header.Cell().ColumnSpan(4)
                        .BackgroundLinearGradient(103, ["#0CB0FE", "#0050A1"])
                        .Element(CellStyle)
                        .Padding(0)
                        .Row(row =>
                        {
                            row.RelativeItem(0.8f).Text("Tipo").FontColor(Colors.White).Bold().AlignCenter();
                            row.RelativeItem(1.2f).Text("Descrição").FontColor(Colors.White).Bold().AlignCenter();
                            row.RelativeItem(0.6f).Text("Valor").FontColor(Colors.White).Bold().AlignCenter();
                            row.RelativeItem(0.6f).Text("Data").FontColor(Colors.White).Bold().AlignCenter();
                        });
                });

                int outputCount = 0;
                CultureInfo cultureInfo = new("pt-BR");

                foreach (var output in outputs)
                {
                    outputCount++;
                    string color = int.IsEvenInteger(outputCount) ? "#F4F4F4" : "#FEFEFE";

                    table.Cell().Background(color).Element(CellStyle).Text(output.OutputType.Description).AlignCenter();
                    table.Cell().Background(color).Element(CellStyle).Text(output.Description).AlignCenter();
                    table.Cell().Background(color).Element(CellStyle).Text($"R$ -{Math.Abs(output.Value).ToString("N2", cultureInfo)}").AlignCenter();
                    table.Cell().Background(color).Element(CellStyle).Text(output.Date.ToString("dd/MM/yyyy")).AlignCenter();
                }

                if (outputCount == 0)
                {
                    table.Cell().ColumnSpan(4).Padding(4).Text("Nenhuma saída foi registra para o intervalo de tempo definido.").AlignCenter();
                }
                else
                {
                    decimal total = outputs.Sum(e => e.Value);

                    table.Cell().ColumnSpan(2).Padding(4).Text($"Quantidade: {outputCount}").FontSize(11).Bold().AlignLeft();
                    table.Cell().ColumnSpan(2).Padding(4).Text($"Total: R$ -{Math.Abs(total).ToString("N2", cultureInfo)}").FontSize(11).Bold().AlignRight();
                }
            });
        });
    }
}
