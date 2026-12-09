using UglyToad.PdfPig;

foreach (string pdfPath in args)
{
    using PdfDocument document = PdfDocument.Open(pdfPath);
    string outputPath = Path.ChangeExtension(pdfPath, ".txt");
    using StreamWriter writer = new(outputPath);
    foreach (var page in document.GetPages())
    {
        writer.WriteLine(page.Text);
        writer.WriteLine("---PAGE---");
    }
    Console.WriteLine(outputPath);
}
