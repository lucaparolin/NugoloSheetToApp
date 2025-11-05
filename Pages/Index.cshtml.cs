using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PromptBuilder.Models;
using PromptBuilder.Services;

namespace PromptBuilder.Pages;

public class IndexModel : PageModel
{
    private readonly PromptGeneratorService _promptGenerator;
    private readonly ILogger<IndexModel> _logger;

    [BindProperty]
    public PromptRequest Request { get; set; } = new();

    public PromptResponse? Response { get; set; }

    public bool ShowResult { get; set; }

    public IndexModel(PromptGeneratorService promptGenerator, ILogger<IndexModel> logger)
    {
        _promptGenerator = promptGenerator;
        _logger = logger;
    }

    public void OnGet()
    {
        ShowResult = false;
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        try
        {
            // Se è stato caricato un file Excel, estraiamo un estratto
            if (Request.DataFeeding == DataFeedingType.Automatic && Request.ExcelFile != null)
            {
                Request.FileExtract = await ExtractFileInfoAsync(Request.ExcelFile);
            }

            Response = await _promptGenerator.GeneratePromptAsync(Request);
            ShowResult = Response.Success;

            if (!Response.Success)
            {
                ModelState.AddModelError(string.Empty, Response.ErrorMessage ?? "Errore nella generazione del prompt");
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Errore durante la generazione del prompt");
            ModelState.AddModelError(string.Empty, "Si è verificato un errore. Riprova più tardi.");
        }

        return Page();
    }

    private async Task<string> ExtractFileInfoAsync(IFormFile file)
    {
        var info = $"Nome file: {file.FileName}\n";
        info += $"Dimensione: {file.Length / 1024} KB\n";
        info += $"Tipo: {file.ContentType}\n";

        // In una implementazione reale, qui si potrebbe leggere il contenuto del file Excel
        // e estrarre informazioni su colonne, righe, formule, ecc.
        // Per esempio usando librerie come EPPlus o ClosedXML

        return info;
    }

    public IActionResult OnPostDownloadText()
    {
        if (Response?.Success == true && !string.IsNullOrEmpty(Response.TextFormat))
        {
            var bytes = System.Text.Encoding.UTF8.GetBytes(Response.TextFormat);
            return File(bytes, "text/plain", "prompt.txt");
        }
        return RedirectToPage();
    }

    public IActionResult OnPostDownloadMarkdown()
    {
        if (Response?.Success == true && !string.IsNullOrEmpty(Response.MarkdownFormat))
        {
            var bytes = System.Text.Encoding.UTF8.GetBytes(Response.MarkdownFormat);
            return File(bytes, "text/markdown", "prompt.md");
        }
        return RedirectToPage();
    }
}
