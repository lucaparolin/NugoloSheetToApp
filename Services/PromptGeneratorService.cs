using PromptBuilder.Models;
using System.Text;

namespace PromptBuilder.Services;

public class PromptGeneratorService
{
    private readonly IAIProvider _aiProvider;

    public PromptGeneratorService(IAIProvider aiProvider)
    {
        _aiProvider = aiProvider;
    }

    public async Task<PromptResponse> GeneratePromptAsync(PromptRequest request)
    {
        try
        {
            // Costruisce il prompt base dalle informazioni fornite
            var basePrompt = BuildBasePrompt(request);

            // System prompt per ChatGPT
            var systemPrompt = @"Sei un esperto di sviluppo software specializzato in C# e ASP.NET Core.
Il tuo compito è creare prompt dettagliati e strutturati per guidare un AI coding agent nella conversione di fogli Excel in applicazioni web C#.
Il prompt deve essere chiaro, dettagliato e includere tutti i requisiti tecnici necessari.
Genera due versioni del prompt: una in formato testo semplice e una in formato Markdown con formattazione appropriata.";

            // Genera il prompt usando l'AI
            var aiGeneratedPrompt = await _aiProvider.GeneratePromptAsync(systemPrompt, basePrompt);

            // Separa i formati testo e markdown
            var (textFormat, markdownFormat) = ExtractFormats(aiGeneratedPrompt);

            return new PromptResponse
            {
                TextFormat = textFormat,
                MarkdownFormat = markdownFormat,
                Success = true
            };
        }
        catch (Exception ex)
        {
            return new PromptResponse
            {
                Success = false,
                ErrorMessage = ex.Message
            };
        }
    }

    private string BuildBasePrompt(PromptRequest request)
    {
        var sb = new StringBuilder();

        sb.AppendLine("Genera un prompt per un AI coding agent con le seguenti informazioni:");
        sb.AppendLine();
        sb.AppendLine($"**Scopo del foglio Excel:**");
        sb.AppendLine(request.ExcelPurpose);
        sb.AppendLine();

        sb.AppendLine($"**Tipo di alimentazione dati:** {request.DataFeeding}");
        if (request.DataFeeding == DataFeedingType.Manual && !string.IsNullOrEmpty(request.ManualDataDescription))
        {
            sb.AppendLine($"**Descrizione dati manuali:**");
            sb.AppendLine(request.ManualDataDescription);
        }
        else if (request.DataFeeding == DataFeedingType.Automatic && !string.IsNullOrEmpty(request.FileExtract))
        {
            sb.AppendLine($"**Estratto del file Excel:**");
            sb.AppendLine(request.FileExtract);
        }
        sb.AppendLine();

        sb.AppendLine($"**Livello di riservatezza:** {request.Confidentiality}");
        sb.AppendLine();

        sb.AppendLine($"**Tipo di risultato richiesto:** {request.ResultType}");
        sb.AppendLine($"**Descrizione risultato:**");
        sb.AppendLine(request.ResultDescription);
        sb.AppendLine();

        sb.AppendLine("Il prompt deve includere:");
        sb.AppendLine("1. Requisiti tecnici dell'applicazione C# ASP.NET Core");
        sb.AppendLine("2. Struttura del database/modelli dati");
        sb.AppendLine("3. Funzionalità richieste");
        sb.AppendLine("4. Considerazioni sulla sicurezza basate sul livello di riservatezza");
        sb.AppendLine("5. Specifiche per l'interfaccia utente (Report o Dashboard)");

        return sb.ToString();
    }

    private (string textFormat, string markdownFormat) ExtractFormats(string aiResponse)
    {
        // Cerca separatori per i due formati
        var sections = aiResponse.Split(new[] { "---MARKDOWN---", "# FORMATO MARKDOWN", "## Formato Markdown" },
            StringSplitOptions.RemoveEmptyEntries);

        if (sections.Length >= 2)
        {
            return (sections[0].Trim(), sections[1].Trim());
        }

        // Se non ci sono separatori chiari, genera il markdown formattando il testo
        var markdown = ConvertToMarkdown(aiResponse);
        return (aiResponse, markdown);
    }

    private string ConvertToMarkdown(string text)
    {
        // Conversione semplice: evidenzia le sezioni principali
        var lines = text.Split('\n');
        var sb = new StringBuilder();

        sb.AppendLine("# Prompt per AI Coding Agent");
        sb.AppendLine();
        sb.AppendLine("## Conversione Foglio Excel in Applicazione Web C#");
        sb.AppendLine();
        sb.AppendLine("```");
        sb.AppendLine(text);
        sb.AppendLine("```");

        return sb.ToString();
    }
}
