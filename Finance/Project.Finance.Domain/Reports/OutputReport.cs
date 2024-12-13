using iTextSharp.text.pdf;
using iTextSharp.text;
using Project.Finance.Domain.Interfaces.Reports;
using Project.Finance.Domain.Interfaces.Repositories;

namespace Project.Finance.Domain.Reports;

public class OutputReport(IOutputRepository repository) : IOutputReport
{
    public async Task<byte[]> GenerateReport(DateOnly initialDate, DateOnly finalDate)
    {
        var outputs = await repository.GetReportData(initialDate, finalDate);
        int totalRecords = outputs.Count;

        var pxPerMm = 72 / 25.4F;

        var pdf = new Document(PageSize.A4,
            20 * pxPerMm,
            20 * pxPerMm,
            30 * pxPerMm,
            20 * pxPerMm
        );

        using var memoryStream = new MemoryStream();
        var writer = PdfWriter.GetInstance(pdf, memoryStream);
        writer.PageEvent = new FixedInformation(initialDate, finalDate);
        pdf.Open();

        var fontBase = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false);

        var titleFont = new Font(fontBase, 14, Font.BOLD, BaseColor.Black);
        var paragraphFont = new Font(fontBase, 12, Font.NORMAL, BaseColor.Black);

        if (totalRecords > 0)
        {
            var table = CreateTable();
            table.HeaderRows = 1;
            AddTableHeader(table);

            foreach (var output in outputs)
            {
                AddRowToTable(table, output);
            }

            pdf.Add(table);
        }
        else
        {
            AddNoRecordsMessage(pdf, writer, paragraphFont);
        }

        pdf.Close();

        return memoryStream.ToArray();
    }

    private static PdfPTable CreateTable()
    {
        var table = new PdfPTable(4)
        {
            WidthPercentage = 100
        };
        table.SetWidths([1.3f, 2.5f, 0.8f, 0.9f]);
        return table;
    }

    private static void AddTableHeader(PdfPTable table)
    {
        GenTextCell(table, "Tipo", Element.ALIGN_CENTER, true, false, 12);
        GenTextCell(table, "Descrição", Element.ALIGN_CENTER, true, false, 12);
        GenTextCell(table, "Valor", Element.ALIGN_CENTER, true, false, 12);
        GenTextCell(table, "Data", Element.ALIGN_CENTER, true, false, 12);
    }

    private static void AddRowToTable(PdfPTable table, dynamic output)
    {
        GenTextCell(table, output.OutputType.Description, Element.ALIGN_CENTER, false, false, 11);
        GenTextCell(table, output.Description, Element.ALIGN_CENTER, false, false, 11);
        GenTextCell(table, $"R$ {output.Value:N2}", Element.ALIGN_RIGHT, false, false, 11);
        GenTextCell(table, $"{output.Date:dd/MM/yyyy}", Element.ALIGN_CENTER, false, false, 11);
    }

    private static void AddNoRecordsMessage(Document pdf, PdfWriter writer, Font paragraphFont)
    {
        var title = new Paragraph("Nenhum registro foi encontrado.", paragraphFont)
        {
            Alignment = Element.ALIGN_CENTER
        };

        var cb = writer.DirectContent;
        var pageWidth = pdf.PageSize.Width;
        var pageHeight = pdf.PageSize.Height;

        ColumnText.ShowTextAligned(
            cb,
            Element.ALIGN_CENTER,
            new Phrase(title),
            pageWidth / 2,
            pageHeight / 2,
            0
        );
    }

    private static void GenTextCell(PdfPTable table, string text, int align = Element.ALIGN_LEFT, bool bold = false, bool italic = false, int fontSize = 12)
    {
        int style = Font.NORMAL;

        if (bold && italic)
        {
            style = Font.BOLDITALIC;
        }
        else if (bold)
        {
            style = Font.BOLD;
        }
        else if (italic)
        {
            style = Font.ITALIC;
        }

        BaseFont baseFont = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false);
        Font font = new(baseFont, fontSize, style, BaseColor.Black);

        var backgroundColor = BaseColor.White;

        if (table.Rows.Count % 2 == 1)
        {
            backgroundColor = new BaseColor(0.95f, 0.95f, 0.95f);
        }

        PdfPCell cell = new(new Phrase(text, font))
        {
            HorizontalAlignment = align,
            VerticalAlignment = Element.ALIGN_MIDDLE,
            Border = 0,
            MinimumHeight = 20f,
            BorderWidthBottom = 0.5f,
            PaddingBottom = 5,
            BackgroundColor = backgroundColor,
            NoWrap = false
        };

        table.AddCell(cell);
    }
}
