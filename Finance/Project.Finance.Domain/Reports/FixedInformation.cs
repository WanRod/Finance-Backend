using iTextSharp.text;
using iTextSharp.text.pdf;

namespace Project.Finance.Domain.Reports;

internal class FixedInformation(DateOnly initialDate, DateOnly finalDate) : PdfPageEventHelper
{
    private static readonly BaseFont _baseFont = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false);
    private readonly Font _titleFont = new(_baseFont, 14, Font.BOLD, BaseColor.Black);
    private readonly Font _subTitleFont = new(_baseFont, 8, Font.NORMAL, BaseColor.Black);
    private readonly Font _fontFooter = new(_baseFont, 8, Font.NORMAL, BaseColor.Black);

    public override void OnStartPage(PdfWriter writer, Document document)
    {
        base.OnStartPage(writer, document);

        var cb = writer.DirectContent;
        var pageSize = document.PageSize;

        ColumnText.ShowTextAligned(
            cb,
            Element.ALIGN_CENTER,
            new Phrase("Relatório de Saídas", _titleFont),
            pageSize.Width / 2,
            pageSize.Top - 50,
            0
        );

        ColumnText.ShowTextAligned(
            cb,
            Element.ALIGN_CENTER,
            new Phrase($"{initialDate:dd/MM/yyyy} até {finalDate:dd/MM/yyyy}", _subTitleFont),
            pageSize.Width / 2,
            pageSize.Top - 65,
            0
        );

        cb.MoveTo(pageSize.Left, pageSize.Top - 80);
    }

    public override void OnEndPage(PdfWriter writer, Document document)
    {
        base.OnEndPage(writer, document);

        AddGenerationMoment(writer, document);
        AddCurrentPageNumber(writer, document);
    }

    private void AddGenerationMoment(PdfWriter writer, Document document)
    {
        string generationDateText = $"Criado em {DateTime.Now:dd/MM/yyyy} às {DateTime.Now:HH:mm}";

        writer.DirectContent.BeginText();
        writer.DirectContent.SetFontAndSize(_fontFooter.BaseFont, _fontFooter.Size);
        writer.DirectContent.SetTextMatrix(document.LeftMargin,
            document.BottomMargin * 0.75f);
        writer.DirectContent.ShowText(generationDateText);
        writer.DirectContent.EndText();
    }

    private void AddCurrentPageNumber(PdfWriter writer, Document document)
    {
        string currentPageText = $"Página {writer.PageNumber}";

        float currentPageTextWidth = _fontFooter.BaseFont.GetWidthPoint(currentPageText, _fontFooter.Size);

        Rectangle pageSize = document.PageSize;

        writer.DirectContent.BeginText();
        writer.DirectContent.SetFontAndSize(_fontFooter.BaseFont, _fontFooter.Size);
        writer.DirectContent.SetTextMatrix(pageSize.Width -
            (document.RightMargin + currentPageTextWidth),
            document.BottomMargin * 0.75f);
        writer.DirectContent.ShowText(currentPageText);
        writer.DirectContent.EndText();
    }
}
