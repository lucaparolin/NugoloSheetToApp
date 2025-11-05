namespace PromptBuilder.Services;

/// <summary>
/// Interfaccia generica per provider di AI.
/// Permette di implementare diversi provider (ChatGPT, Claude, Gemini, ecc.)
/// </summary>
public interface IAIProvider
{
    /// <summary>
    /// Genera un prompt ottimizzato utilizzando l'AI provider
    /// </summary>
    /// <param name="systemPrompt">Prompt di sistema con istruzioni per l'AI</param>
    /// <param name="userPrompt">Prompt utente con i dati da elaborare</param>
    /// <returns>Prompt generato dall'AI</returns>
    Task<string> GeneratePromptAsync(string systemPrompt, string userPrompt);

    /// <summary>
    /// Nome del provider
    /// </summary>
    string ProviderName { get; }

    /// <summary>
    /// Verifica se il provider è configurato correttamente
    /// </summary>
    bool IsConfigured { get; }
}
