namespace DotNetSigningServer.Models
{
    public class DocumentTimestampInput : IDocumentPreparationRequest
    {
        public string PdfContent { get; set; } = "";
        public string Location { get; set; } = "";
        public string Reason { get; set; } = "";
        public SignRect SignRect { get; set; } = new();
        public string? SignImageContent { get; set; }
        public string? StampImageContent { get; set; }
        public string? CompanyLogoContent { get; set; }
        public string? BackgroundImageContent { get; set; }
        public int SignPageNumber { get; set; } = 1;
        public string? FieldName { get; set; }
        public SignatureAppearanceOptions? Appearance { get; set; }
        public string? TsaUrl { get; set; }
        public string? TsaUsername { get; set; }
        public string? TsaPassword { get; set; }
        /// <summary>Tried when TsaUrl fails (network, HTTP or a rejected response).</summary>
        public string? TsaBackupUrl { get; set; }
        public string? TsaBackupUsername { get; set; }
        public string? TsaBackupPassword { get; set; }
        public Guid? TemplateId { get; set; }
        /// <summary>Display name used in the signer row. Falls back to empty when unset.</summary>
        public string? SignerName { get; set; }
        /// <summary>Company row of the appearance; empty = none (there is no certificate to read it from).</summary>
        public string? CompanyName { get; set; }
        /// <summary>
        /// Whether the timestamp draws a box on the page. Defaults to true for the
        /// standalone "stamp this document" use.
        ///
        /// Archive timestamps must pass false: a B-LTA document is re-timestamped
        /// every few years, and a visible box per renewal would progressively cover
        /// the page with marks that carry no meaning for the reader. An invisible
        /// timestamp is still listed in the viewer's signature panel.
        /// </summary>
        public bool Visible { get; set; } = true;
        /// <summary>Flatten the form and remove active content first (#184); skipped on a signed document.</summary>
        public bool FlattenForm { get; set; }
        /// <summary>Convert to PDF/A before signing (#184). A signed document must already be PDF/A.</summary>
        public bool ConvertToPdfa { get; set; }
        /// <summary>"PDF/A-2B" (default) or "PDF/A-3B"; anything else is refused.</summary>
        public string? PdfaConformance { get; set; }
    }
}
