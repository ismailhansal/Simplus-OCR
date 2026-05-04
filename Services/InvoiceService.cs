using System.Text;
using System.Text.Json;
using Azure;
using Azure.AI.FormRecognizer.DocumentAnalysis;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.Extensions.Options;

namespace BlazorApp1.Services;

// ───────────────────────────── MODELS ─────────────────────────────

public class PdfWord
{
    public string Text { get; set; } = "";
    public float X0 { get; set; }
    public float Y0 { get; set; }
    public float X1 { get; set; }
    public float Y1 { get; set; }
    public int Page { get; set; }
}

public class PageImage
{
    public string Data { get; set; } = "";
    public int WidthPx { get; set; }
    public int HeightPx { get; set; }
    public int Dpi { get; set; }
}

public class PageSize
{
    public float Width { get; set; }
    public float Height { get; set; }
}

public class LineItem
{
    public string? Description { get; set; }
    public decimal Quantity { get; set; }
    public decimal? UnitPrice { get; set; }
    public decimal? AmountHT { get; set; }
    public decimal? TaxRate { get; set; }
    public decimal? TaxAmount { get; set; }
    public decimal? AmountTTC { get; set; }
}

public class ExtractedInvoice
{
    // ── Identification ──
    public string? SupplierName { get; set; }
    public string? SupplierTaxId { get; set; }   // IF_Tiers
    public string? SupplierRef { get; set; }   // Ref_Tiers
    public string? ClientName { get; set; }
    public string? InvoiceNumber { get; set; }
    public string? InvoiceDate { get; set; }
    public string? DueDate { get; set; }
    public string? ReceptionDate { get; set; }   // Date_Reception

    // ── Montants ──
    public double? GrossAmount { get; set; }   // Mt_HT_Brut
    public double? DiscountAmount { get; set; }   // Mt_Remise
    public double? Subtotal { get; set; }   // Mt_HT
    public double? TaxAmount { get; set; }   // Mt_Tva
    public double? TaxesAmount { get; set; }   // Mt_Taxes
    public double? Fees { get; set; }   // Mt_Frais
    public double? TotalAmount { get; set; }   // Mt_TTC
    public string? Currency { get; set; }
    public double? ExchangeRate { get; set; }   // Exchange_Rate

    // ── Avoir ──
    public bool IsCredit { get; set; }   // Facture_Avoir
    public string? OriginalDocRef { get; set; }   // Ref_Document

    // ── Règlement ──
    public string? PaymentMethod { get; set; }   // Mode_Reglement
    public string? PaymentRef { get; set; }   // Ref_Reglement
    public bool IsPaid { get; set; }   // Facture_Payee
    public double? PaidAmount { get; set; }   // Mt_Reglement
    public string? PaymentDate { get; set; }   // Date_Reglement
    public double? DiscountRate { get; set; }   // Tx_Escompte
    public double? DiscountAmt { get; set; }   // Mt_Escompte

    // ── Retenues ──
    public double? RetenueGarantieRate { get; set; } // Tx_Retenue_Garantie
    public double? RetenueGarantieAmt { get; set; } // Mt_Retenue_Garantie
    public double? RetenueTvaRate { get; set; } // Tx_Retenue_Tva
    public double? RetenueTvaAmt { get; set; } // Mt_Retenue_Tva
    public double? RetenueTaxesRate { get; set; } // Tx_Retenue_Taxes
    public double? RetenueTaxesAmt { get; set; } // Mt_Retenue_Taxes
    public double? RetenueTTCRate { get; set; } // Tx_Retenue_TTC
    public double? RetenueTTCAmt { get; set; } // Mt_Retenue_TTC

    // ── Échéancier ──
    public bool HasSchedule { get; set; }   // Echeancier
    public double? ScheduleAmount { get; set; }   // Mt_Echeance
    public double? DepositAmount { get; set; }   // Mt_Accompte
    public string? DepositDate { get; set; }   // Date_Accompte
    public double? PaymentDelay { get; set; }   // Delai_Reglement
    public double? InterestRate { get; set; }   // Tx_Interet

    // ── Statut & Catégorie ──
    public string? InvoiceStatus { get; set; }   // Statut_Facture
    public string? StatusReason { get; set; }   // Motif_Statut
    public string? InvoiceCategory { get; set; }   // Categorie_Facture
    public string? PaymentTerms { get; set; }   // Modalites

    // ── Notes ──
    public string? Notes { get; set; }
    public string? NotesPrint { get; set; }   // Notes_Print

    // ── Méta ──
    public string? Confidence { get; set; }

    // ── Lignes ──
    public List<LineItem> LineItems { get; set; } = new();
}

public class ApiResult
{
    public string Status { get; set; } = "";
    public ExtractedInvoice Invoice { get; set; } = new();
    public string RawText { get; set; } = "";
    public string PdfBase64 { get; set; } = "";
    public List<PdfWord> Words { get; set; } = new();
    public List<PageImage> PagesImage { get; set; } = new();
    public List<PageSize> PageSizes { get; set; } = new();
}

// ───────────────────────────── MAPPED INVOICE ─────────────────────────────

public class MappedInvoice
{
    // ── Identification ──
    public string Ref { get; set; } = "";
    public string Supplier { get; set; } = "";
    public string SupplierTaxId { get; set; } = "";
    public string SupplierRef { get; set; } = "";
    public string Client { get; set; } = "";
    public string Date { get; set; } = "";
    public string DueDate { get; set; } = "";
    public string ReceptionDate { get; set; } = "";

    // ── Montants ──
    public string GrossAmount { get; set; } = "";
    public string DiscountAmount { get; set; } = "";
    public string AmountHT { get; set; } = "";
    public string Tva { get; set; } = "";
    public string TaxesAmount { get; set; } = "";
    public string Fees { get; set; } = "";
    public string AmountTTC { get; set; } = "";
    public string Currency { get; set; } = "MAD";
    public string ExchangeRate { get; set; } = "";

    // ── Avoir ──
    public bool IsCredit { get; set; } = false;
    public string OriginalDocRef { get; set; } = "";

    // ── Règlement ──
    public string PaymentMethod { get; set; } = "";
    public string PaymentRef { get; set; } = "";
    public bool IsPaid { get; set; } = false;
    public string PaidAmount { get; set; } = "";
    public string PaymentDate { get; set; } = "";
    public string DiscountRate { get; set; } = "";
    public string DiscountAmt { get; set; } = "";

    // ── Retenues ──
    public string RetenueGarantieRate { get; set; } = "";
    public string RetenueGarantieAmt { get; set; } = "";
    public string RetenueTvaRate { get; set; } = "";
    public string RetenueTvaAmt { get; set; } = "";
    public string RetenueTaxesRate { get; set; } = "";
    public string RetenueTaxesAmt { get; set; } = "";
    public string RetenueTTCRate { get; set; } = "";
    public string RetenueTTCAmt { get; set; } = "";

    // ── Échéancier ──
    public bool HasSchedule { get; set; } = false;
    public string ScheduleAmount { get; set; } = "";
    public string DepositAmount { get; set; } = "";
    public string DepositDate { get; set; } = "";
    public string PaymentDelay { get; set; } = "";
    public string InterestRate { get; set; } = "";

    // ── Statut & Catégorie ──
    public string InvoiceStatus { get; set; } = "";
    public string StatusReason { get; set; } = "";
    public string InvoiceCategory { get; set; } = "";
    public string PaymentTerms { get; set; } = "";

    // ── Notes ──
    public string Notes { get; set; } = "";
    public string NotesPrint { get; set; } = "";

    // ── Méta ──
    public string Status { get; set; } = "extraite";
    public string Category { get; set; } = "achat";
    public string Description { get; set; } = "";
    public string Confidence { get; set; } = "medium";

    // ── Lignes ──
    public List<LineItem> LineItems { get; set; } = new();

    // ── Canvas ──
    public string PdfBase64 { get; set; } = "";
    public List<PdfWord> Words { get; set; } = new();
    public List<PageImage> PagesImage { get; set; } = new();
    public List<PageSize> PageSizes { get; set; } = new();

    public static MappedInvoice FromApiResult(ApiResult r)
    {
        var inv = r.Invoice;
        var currency = inv.Currency ?? "MAD";

        static string Fmt(double? v) => v.HasValue ? $"{v:N2}" : "";
        static string FmtPct(double? v) => v.HasValue ? $"{v * 100:N2}%" : "";

        return new MappedInvoice
        {
            // Identification
            Ref = inv.InvoiceNumber ?? "—",
            Supplier = inv.SupplierName ?? "—",
            SupplierTaxId = inv.SupplierTaxId ?? "",
            SupplierRef = inv.SupplierRef ?? "",
            Client = inv.ClientName ?? "—",
            Date = inv.InvoiceDate ?? "—",
            DueDate = inv.DueDate ?? "",
            ReceptionDate = inv.ReceptionDate ?? "",

            // Montants
            GrossAmount = Fmt(inv.GrossAmount),
            DiscountAmount = Fmt(inv.DiscountAmount),
            AmountHT = Fmt(inv.Subtotal),
            Tva = Fmt(inv.TaxAmount),
            TaxesAmount = Fmt(inv.TaxesAmount),
            Fees = Fmt(inv.Fees),
            AmountTTC = Fmt(inv.TotalAmount),
            Currency = currency,
            ExchangeRate = inv.ExchangeRate.HasValue ? $"{inv.ExchangeRate}" : "",

            // Avoir
            IsCredit = inv.IsCredit,
            OriginalDocRef = inv.OriginalDocRef ?? "",

            // Règlement
            PaymentMethod = inv.PaymentMethod ?? "",
            PaymentRef = inv.PaymentRef ?? "",
            IsPaid = inv.IsPaid,
            PaidAmount = Fmt(inv.PaidAmount),
            PaymentDate = inv.PaymentDate ?? "",
            DiscountRate = FmtPct(inv.DiscountRate),
            DiscountAmt = Fmt(inv.DiscountAmt),

            // Retenues
            RetenueGarantieRate = FmtPct(inv.RetenueGarantieRate),
            RetenueGarantieAmt = Fmt(inv.RetenueGarantieAmt),
            RetenueTvaRate = FmtPct(inv.RetenueTvaRate),
            RetenueTvaAmt = Fmt(inv.RetenueTvaAmt),
            RetenueTaxesRate = FmtPct(inv.RetenueTaxesRate),
            RetenueTaxesAmt = Fmt(inv.RetenueTaxesAmt),
            RetenueTTCRate = FmtPct(inv.RetenueTTCRate),
            RetenueTTCAmt = Fmt(inv.RetenueTTCAmt),

            // Échéancier
            HasSchedule = inv.HasSchedule,
            ScheduleAmount = Fmt(inv.ScheduleAmount),
            DepositAmount = Fmt(inv.DepositAmount),
            DepositDate = inv.DepositDate ?? "",
            PaymentDelay = inv.PaymentDelay.HasValue ? $"{inv.PaymentDelay:N0}" : "",
            InterestRate = inv.InterestRate.HasValue ? $"{inv.InterestRate}" : "",

            // Statut
            InvoiceStatus = inv.InvoiceStatus ?? "",
            StatusReason = inv.StatusReason ?? "",
            InvoiceCategory = inv.InvoiceCategory ?? "",
            PaymentTerms = inv.PaymentTerms ?? "",

            // Notes
            Notes = inv.Notes ?? "",
            NotesPrint = inv.NotesPrint ?? "",

            // Méta
            Confidence = inv.Confidence ?? "medium",
            Status = "extraite",
            Category = "achat",
            Description = inv.LineItems.FirstOrDefault()?.Description ?? "",

            // Lignes & Canvas
            LineItems = inv.LineItems,
            PdfBase64 = r.PdfBase64,
            Words = r.Words,
            PagesImage = r.PagesImage,
            PageSizes = r.PageSizes,
        };
    }
}

// ───────────────────────────── SETTINGS ─────────────────────────────

public class GroqSettings
{
    public string ApiKey { get; set; } = "";
    public string BaseUrl { get; set; } = "";
    public string Model { get; set; } = "";
}

public class AzureSettings
{
    public string Endpoint { get; set; } = "";
    public string ApiKey { get; set; } = "";
}

// ───────────────────────────── SERVICE ─────────────────────────────

public class InvoiceService
{
    private readonly HttpClient _http;
    private readonly GroqSettings _groq;
    private readonly AzureSettings _azure;

    public InvoiceService(
        HttpClient http,
        IOptions<GroqSettings> groq,
        IOptions<AzureSettings> azure)
    {
        _http = http;
        _groq = groq.Value;
        _azure = azure.Value;
    }

    public async Task<List<ApiResult>> ExtractBatchAsync(IReadOnlyList<IBrowserFile> files)
    {
        var tasks = files.Select(ExtractSingleAsync);
        return (await Task.WhenAll(tasks)).ToList();
    }

    private async Task<ApiResult> ExtractSingleAsync(IBrowserFile file)
    {
        using var ms = new MemoryStream();
        await file.OpenReadStream(20 * 1024 * 1024).CopyToAsync(ms);
        var pdfBytes = ms.ToArray();

        using var pdfStream = new MemoryStream(pdfBytes);
        var (text, words, sizes) = await RunAzureOcrAsync(pdfStream);
        var invoice = await ExtractWithGroqAsync(text);

        return new ApiResult
        {
            Status = "success",
            PdfBase64 = Convert.ToBase64String(pdfBytes),
            RawText = text,
            Words = words,
            PageSizes = sizes,
            Invoice = invoice
        };
    }

    private async Task<(string, List<PdfWord>, List<PageSize>)> RunAzureOcrAsync(Stream stream)
    {
        var client = new DocumentAnalysisClient(
            new Uri(_azure.Endpoint),
            new AzureKeyCredential(_azure.ApiKey));

        var result = await client.AnalyzeDocumentAsync(
            WaitUntil.Completed,
            "prebuilt-document",
            stream);

        var text = new StringBuilder();
        var words = new List<PdfWord>();
        var sizes = new List<PageSize>();

        foreach (var page in result.Value.Pages)
        {
            int pageIndex = sizes.Count;
            sizes.Add(new PageSize
            {
                Width = (float)(page.Width ?? 0),
                Height = (float)(page.Height ?? 0)
            });

            foreach (var word in page.Words)
            {
                text.Append(word.Content + " ");
                var bp = word.BoundingPolygon;
                if (bp.Count >= 4)
                {
                    words.Add(new PdfWord
                    {
                        Text = word.Content,
                        X0 = (float)bp[0].X,
                        Y0 = (float)bp[0].Y,
                        X1 = (float)bp[2].X,
                        Y1 = (float)bp[2].Y,
                        Page = pageIndex
                    });
                }
            }
        }

        Console.WriteLine($"[Azure OCR] Pages: {sizes.Count} | Mots: {words.Count}");
        return (text.ToString(), words, sizes);
    }

    private async Task<ExtractedInvoice> ExtractWithGroqAsync(string text)
    {
        Console.WriteLine($"[Groq] Texte envoyé ({text.Length} chars)");

        var prompt = $@"Analyse le texte de facture suivant et retourne UNIQUEMENT un objet JSON valide.

Texte :
{text}

Retourne exactement ce format JSON (sans markdown, sans explication) :
{{
  ""SupplierName"": null,
  ""SupplierTaxId"": null,
  ""SupplierRef"": null,
  ""ClientName"": null,
  ""InvoiceNumber"": null,
  ""InvoiceDate"": null,
  ""DueDate"": null,
  ""ReceptionDate"": null,
  ""GrossAmount"": null,
  ""DiscountAmount"": null,
  ""Subtotal"": null,
  ""TaxAmount"": null,
  ""TaxesAmount"": null,
  ""Fees"": null,
  ""TotalAmount"": null,
  ""Currency"": ""MAD"",
  ""ExchangeRate"": null,
  ""IsCredit"": false,
  ""OriginalDocRef"": null,
  ""PaymentMethod"": null,
  ""PaymentRef"": null,
  ""IsPaid"": false,
  ""PaidAmount"": null,
  ""PaymentDate"": null,
  ""DiscountRate"": null,
  ""DiscountAmt"": null,
  ""RetenueGarantieRate"": null,
  ""RetenueGarantieAmt"": null,
  ""RetenueTvaRate"": null,
  ""RetenueTvaAmt"": null,
  ""RetenueTaxesRate"": null,
  ""RetenueTaxesAmt"": null,
  ""RetenueTTCRate"": null,
  ""RetenueTTCAmt"": null,
  ""HasSchedule"": false,
  ""ScheduleAmount"": null,
  ""DepositAmount"": null,
  ""DepositDate"": null,
  ""PaymentDelay"": null,
  ""InterestRate"": null,
  ""InvoiceStatus"": null,
  ""StatusReason"": null,
  ""InvoiceCategory"": null,
  ""PaymentTerms"": null,
  ""Notes"": null,
  ""NotesPrint"": null,
  ""Confidence"": ""high"",
  ""LineItems"": [
    {{
      ""Description"": null,
      ""Quantity"": 1,
      ""UnitPrice"": null,
      ""AmountHT"": null,
      ""TaxRate"": null,
      ""TaxAmount"": null,
      ""AmountTTC"": null
    }}
  ]
}}

RÈGLES :
- Extrais TOUTES les lignes article présentes.
- Valeur absente = null (jamais 0 pour les montants).
- IsCredit = true si avoir / note de crédit.
- IsPaid = true uniquement si explicitement mentionné.
- HasSchedule = true si un échéancier est mentionné.
- Les taux de retenue sont des décimaux (ex: 0.10 pour 10%).";

        var body = new
        {
            model = _groq.Model,
            messages = new[]
            {
                new
                {
                    role    = "system",
                    content = "Tu es un extracteur de données de factures. Tu réponds UNIQUEMENT en JSON valide, sans backticks, sans texte avant ou après."
                },
                new { role = "user", content = prompt }
            },
            temperature = 0,
            response_format = new { type = "json_object" }
        };

        var request = new HttpRequestMessage(HttpMethod.Post, $"{_groq.BaseUrl}/chat/completions");
        request.Headers.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _groq.ApiKey);
        request.Content = new StringContent(
            JsonSerializer.Serialize(body), Encoding.UTF8, "application/json");

        var response = await _http.SendAsync(request);
        var content = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
            throw new Exception($"Groq error {response.StatusCode}: {content}");

        var groqResp = JsonSerializer.Deserialize<GroqResponse>(
            content, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

        var json = groqResp?.Choices.FirstOrDefault()?.Message.Content ?? "{}";
        json = json.Replace("```json", "").Replace("```", "").Trim();

        Console.WriteLine($"[Groq] JSON reçu ({json.Length} chars)");

        return JsonSerializer.Deserialize<ExtractedInvoice>(
            json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
        ) ?? new ExtractedInvoice { Confidence = "low" };
    }
}

// ───────────────────────────── GROQ RESPONSE ─────────────────────────────

public class GroqResponse
{
    public List<GroqChoice> Choices { get; set; } = new();
}

public class GroqChoice
{
    public GroqMessage Message { get; set; } = new();
}

public class GroqMessage
{
    public string Content { get; set; } = "";
}