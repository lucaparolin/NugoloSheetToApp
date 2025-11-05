# Prompt Builder AI

Applicazione C# ASP.NET Core per la generazione automatica di prompt destinati ad agenti AI di coding, specializzata nella conversione di fogli Excel in applicazioni web.

## Caratteristiche

- **Interfaccia Single-Page**: Form guidato e intuitivo per la raccolta dei requisiti
- **Integrazione AI**: Utilizza ChatGPT (OpenAI) per generare prompt ottimizzati
- **Architettura Modulare**: Interfaccia `IAIProvider` per supportare futuri provider AI (Claude, Gemini, ecc.)
- **Doppio Output**: Genera prompt in formato testo e Markdown
- **Raccolta Dati Strutturata**:
  - Scopo del foglio Excel
  - Tipo di alimentazione dati (manuale/automatico)
  - Livello di riservatezza
  - Tipo di risultato (Report/Dashboard)

## Requisiti

- .NET 8.0 SDK o superiore
- Account OpenAI con API Key

## Configurazione

1. **Clona il repository**
   ```bash
   git clone <repository-url>
   cd NugoloSheetToApp
   ```

2. **Configura l'API Key di OpenAI**

   Modifica il file `appsettings.Development.json`:
   ```json
   {
     "OpenAI": {
       "ApiKey": "your-openai-api-key-here",
       "Model": "gpt-4o"
     }
   }
   ```

   **Nota di sicurezza**: Non committare mai la tua API key. Per la produzione, usa:
   - Azure Key Vault
   - Variabili d'ambiente
   - Secret Manager: `dotnet user-secrets set "OpenAI:ApiKey" "your-key"`

3. **Ripristina i pacchetti NuGet**
   ```bash
   dotnet restore
   ```

## Esecuzione

```bash
dotnet run
```

L'applicazione sarà disponibile su:
- HTTP: http://localhost:5000
- HTTPS: https://localhost:5001

## Utilizzo

1. **Scopo del foglio Excel** (Step 1)
   - Descrivi in 200 caratteri lo scopo del foglio Excel da convertire

2. **Alimentazione Dati** (Step 2)
   - **Manuale**: Descrivi quali dati verranno inseriti manualmente
   - **Automatico**: Carica un file Excel di esempio per l'analisi

3. **Livello di Riservatezza** (Step 3)
   - Pubblico
   - Interno
   - Confidenziale
   - Riservato

4. **Risultato Desiderato** (Step 4)
   - **Report**: Visualizzazione e stampa di dati strutturati
   - **Dashboard**: Pannello interattivo con grafici e KPI
   - Descrizione dettagliata del risultato (200 caratteri)

5. **Genera e Scarica**
   - Clicca "Genera Prompt" per creare il prompt AI
   - Scarica il risultato in formato `.txt` o `.md`

## Architettura

### Struttura del Progetto

```
PromptBuilder/
├── Models/
│   ├── PromptRequest.cs      # Modello dei dati input
│   ├── PromptResponse.cs     # Modello della risposta
│   └── Enums                  # DataFeedingType, ConfidentialityLevel, ResultType
├── Services/
│   ├── IAIProvider.cs         # Interfaccia generica per provider AI
│   ├── ChatGPTProvider.cs     # Implementazione OpenAI
│   └── PromptGeneratorService.cs  # Logica di generazione prompt
├── Pages/
│   ├── Index.cshtml           # Pagina principale
│   ├── Index.cshtml.cs        # Page Model
│   └── Shared/
│       └── _Layout.cshtml     # Layout comune
├── Program.cs                 # Configurazione applicazione
└── appsettings.json          # Configurazioni
```

### Dependency Injection

L'applicazione utilizza DI per:
- `IAIProvider`: Provider AI configurabile
- `PromptGeneratorService`: Servizio di generazione prompt
- `HttpClient`: Client HTTP per chiamate API

## Estensibilità

### Aggiungere un Nuovo Provider AI

1. Implementa l'interfaccia `IAIProvider`:

```csharp
public class ClaudeProvider : IAIProvider
{
    public string ProviderName => "Claude (Anthropic)";
    public bool IsConfigured => !string.IsNullOrEmpty(_apiKey);

    public async Task<string> GeneratePromptAsync(string systemPrompt, string userPrompt)
    {
        // Implementazione per Claude API
    }
}
```

2. Registra il provider in `Program.cs`:

```csharp
builder.Services.AddHttpClient<IAIProvider, ClaudeProvider>();
```

### Provider Supportati (Futuri)

- ✅ ChatGPT (OpenAI)
- 🔄 Claude (Anthropic)
- 🔄 Gemini (Google)
- 🔄 Azure OpenAI
- 🔄 Ollama (locale)

## Sicurezza

- **API Keys**: Mai committare chiavi API nel repository
- **Validazione Input**: Tutti gli input sono validati lato server
- **HTTPS**: Utilizzare sempre HTTPS in produzione
- **Livelli di Confidenzialità**: Il prompt generato tiene conto del livello di riservatezza specificato

## Sviluppo Futuro

- [ ] Supporto per librerie Excel (EPPlus, ClosedXML) per analisi file
- [ ] Cache dei prompt generati
- [ ] Template personalizzabili
- [ ] Export in più formati (PDF, DOCX)
- [ ] Integrazione con altri AI provider
- [ ] Versione API REST
- [ ] Autenticazione e multi-tenant

## Licenza

Questo progetto è distribuito sotto licenza MIT.

## Contributi

I contributi sono benvenuti! Apri una issue o una pull request per suggerimenti e miglioramenti.

## Support

Per domande o problemi, apri una issue su GitHub.
