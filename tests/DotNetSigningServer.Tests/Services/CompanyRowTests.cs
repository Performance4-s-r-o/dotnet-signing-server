using DotNetSigningServer.Models;
using DotNetSigningServer.Services;
using DotNetSigningServer.Services.SignatureDesign;
using DotNetSigningServer.Tests.Helpers;
using iText.Forms;
using iText.Kernel.Pdf;
using iText.Kernel.Pdf.Canvas.Parser;

namespace DotNetSigningServer.Tests.Services;

/// <summary>The company row of the appearance: the certificate's <c>O=</c> first, else the caller's company name.</summary>
public class CompanyRowTests
{
    private static SignatureAppearanceOptions CompanyOn()
    {
        var model = new SignatureLayoutModel();
        model.Elements.Company = new SignatureTextElement { Enabled = true };
        return new SignatureAppearanceOptions { Layout = model };
    }

    private static byte[] Blank() => PresignPdfaTests.Pdf(_ => { });
    private static SignRect Box() => new() { X = 50, Y = 100, Width = 320, Height = 110 };

    private static string FieldText(string subject, string? companyName)
    {
        var (certPem, _, _) = TestHelpers.CreateTestCertificate(subject);
        var (path, _) = new PdfSigningService().HandlePreSign(new PreSignInput
        {
            CertificatePem = certPem,
            SignRect = Box(),
            Appearance = CompanyOn(),
            SignerName = "Jana Nováková",
            CompanyName = companyName,
        }, Blank(), "Sig1");
        try
        {
            // Flattening puts the field appearance into the page, where the extractor sees it.
            using var output = new MemoryStream();
            using (var doc = new PdfDocument(new PdfReader(path), new PdfWriter(output)))
            {
                PdfAcroForm.GetAcroForm(doc, true).FlattenFields();
            }
            return PageText(output.ToArray());
        }
        finally
        {
            File.Delete(path);
        }
    }

    private static string PageText(byte[] pdf)
    {
        using var doc = new PdfDocument(new PdfReader(new MemoryStream(pdf)));
        return PdfTextExtractor.GetTextFromPage(doc.GetPage(1));
    }

    [Fact]
    public void The_certificate_wins_over_the_caller_and_its_escaped_comma_is_read()
    {
        var text = FieldText(@"CN=Jana Nováková,O=Certifikovaná\, s.r.o.,C=CZ", "Firma z portálu");
        Assert.Contains("Certifikovaná, s.r.o.", text);
        Assert.DoesNotContain("Firma z portálu", text);
    }

    [Fact]
    public void Without_a_company_in_the_certificate_the_caller_s_name_is_drawn() =>
        Assert.Contains("Firma z portálu", FieldText("CN=Jana Nováková,C=CZ", "Firma z portálu"));

    [Theory]
    [InlineData("Firma z portálu")]
    [InlineData(null)]
    public void Visual_sign_draws_the_company_it_was_given(string? companyName)
    {
        var result = new PdfVisualSigningService().ApplyVisualSign(
            new VisualSignInput { SignRect = Box(), Appearance = CompanyOn(), SignerName = "Jana Nováková", CompanyName = companyName }, Blank());
        var text = PageText(Convert.FromBase64String(result));
        Assert.Contains("Jana Nováková", text);
        Assert.Equal(companyName != null, text.Contains("Firma z portálu"));
    }
}
