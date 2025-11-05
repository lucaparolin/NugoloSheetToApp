# Guida all'Utilizzo - Prompt Builder AI

## Introduzione

Questa guida ti accompagnerà passo-passo nell'utilizzo dell'applicazione Prompt Builder AI per generare prompt ottimizzati destinati ad agenti AI di coding.

## Prerequisiti

1. **.NET 8.0 SDK**: Scarica da [dotnet.microsoft.com](https://dotnet.microsoft.com/download)
2. **Account OpenAI**: Registrati su [platform.openai.com](https://platform.openai.com)
3. **API Key OpenAI**: Crea una chiave API dal dashboard OpenAI

## Setup Iniziale

### 1. Configurazione API Key

Hai due opzioni per configurare la tua API key:

#### Opzione A: File appsettings (Sviluppo)

1. Copia `appsettings.Example.json` in `appsettings.Development.json`
2. Inserisci la tua API key:

```json
{
  "OpenAI": {
    "ApiKey": "sk-your-actual-api-key-here",
    "Model": "gpt-4o"
  }
}
```

#### Opzione B: Secret Manager (Consigliato)

```bash
dotnet user-secrets init
dotnet user-secrets set "OpenAI:ApiKey" "sk-your-actual-api-key-here"
```

### 2. Avvio dell'Applicazione

```bash
# Ripristina pacchetti
dotnet restore

# Compila
dotnet build

# Esegui
dotnet run
```

Apri il browser su: `http://localhost:5000`

## Guida Step-by-Step

### Step 1: Scopo del Foglio Excel

**Cosa inserire:**
- Descrizione chiara dello scopo del foglio Excel (max 200 caratteri)
- Spiega cosa fa il foglio e perché è utilizzato

**Esempi:**
- ✅ "Gestione inventario magazzino con tracking giacenze, movimenti e riordini automatici"
- ✅ "Timesheet dipendenti con calcolo ore lavorate, straordinari e generazione payroll"
- ❌ "Excel per lavoro" (troppo generico)
- ❌ "Foglio con dati" (non descrittivo)

### Step 2: Alimentazione Dati

#### Opzione A: Manuale

Seleziona se gli utenti inseriranno i dati manualmente nell'applicazione.

**Cosa descrivere:**
- Quali campi verranno inseriti
- Tipo di dati (testo, numeri, date)
- Eventuali relazioni tra i dati

**Esempio:**
```
Campi:
- Codice prodotto (testo alfanumerico)
- Nome prodotto (testo)
- Quantità disponibile (numero intero)
- Prezzo unitario (decimale con 2 cifre)
- Data ultimo carico (data)
- Fornitore (selezione da lista)
```

#### Opzione B: Automatico

Seleziona se i dati provengono da un file o sistema esterno.

**Cosa fare:**
1. Carica un file Excel di esempio (opzionale ma consigliato)
2. L'applicazione estrarrà informazioni sulla struttura

**Formati supportati:**
- `.xlsx` (Excel 2007+)
- `.xls` (Excel 97-2003)
- `.csv` (Comma-Separated Values)

### Step 3: Livello di Riservatezza

Seleziona il livello appropriato per determinare le misure di sicurezza:

| Livello | Quando usarlo | Esempi |
|---------|---------------|---------|
| **Pubblico** | Dati accessibili a tutti | Catalogo prodotti pubblico, FAQ |
| **Interno** | Solo personale aziendale | Report vendite interne, statistiche |
| **Confidenziale** | Personale autorizzato | Dati finanziari, informazioni clienti |
| **Riservato** | Massima sicurezza | Dati sensibili, strategie aziendali |

**Impatto sulla sicurezza:**
- **Pubblico**: Nessuna autenticazione richiesta
- **Interno**: Autenticazione utente, logging accessi
- **Confidenziale**: Autenticazione + autorizzazione, crittografia, audit log
- **Riservato**: MFA, crittografia end-to-end, compliance GDPR

### Step 4: Risultato Desiderato

#### Report

Seleziona per output statici o stampabili:
- Tabelle e liste dettagliate
- Export PDF/Excel
- Filtri e ordinamenti
- Raggruppamenti e subtotali

**Quando scegliere Report:**
- Necessità di stampare documenti
- Output per analisi offline
- Dati dettagliati e strutturati
- Conformità normativa con tracciabilità

**Esempio descrizione:**
```
Report mensile vendite con:
- Riepilogo per categoria prodotto
- Top 10 prodotti più venduti
- Grafico trend ultimi 12 mesi
- Export PDF e Excel
```

#### Dashboard

Seleziona per visualizzazioni interattive e dinamiche:
- Grafici in tempo reale
- KPI e metriche
- Widget interattivi
- Drill-down nei dati

**Quando scegliere Dashboard:**
- Monitoraggio in tempo reale
- Visualizzazione KPI
- Analisi interattiva
- Decision making rapido

**Esempio descrizione:**
```
Dashboard operativa con:
- KPI: vendite giornaliere, ordini pending, stock alert
- Grafico trend vendite ultime 24h
- Mappa vendite per regione
- Alert automatici per scorte minime
```

## Output Generato

L'applicazione genera due versioni del prompt:

### 1. Formato Testo (.txt)

Prompt in formato plain text, ideale per:
- Copy-paste diretto in chat AI
- Invio via email
- Archiviazione semplice

### 2. Formato Markdown (.md)

Prompt strutturato con formattazione, ideale per:
- Documentazione tecnica
- Repository GitHub
- Wiki e knowledge base
- Preview con sintassi evidenziata

## Download e Utilizzo

1. **Clicca "Genera Prompt"** dopo aver compilato il form
2. **Attendi la generazione** (5-15 secondi)
3. **Scarica il formato desiderato**:
   - Clicca "Scarica .txt" per formato testo
   - Clicca "Scarica .md" per formato Markdown
4. **Usa il prompt con il tuo AI agent preferito**:
   - ChatGPT
   - Claude
   - GitHub Copilot
   - Altri coding agents

## Esempio Completo

### Input:
```
Scopo: "Gestione presenze dipendenti con calcolo ore, straordinari e ferie residue"
Alimentazione: Manuale
Dati: Nome, matricola, data, ora entrata/uscita, note
Riservatezza: Confidenziale
Risultato: Dashboard
Descrizione: "Dashboard HR con KPI presenze, grafici assenze, alert permessi da approvare"
```

### Output generato:
Il sistema genererà un prompt dettagliato che include:
- Requisiti tecnici ASP.NET Core
- Struttura database Entity Framework
- Modelli di dominio C#
- Specifiche UI per dashboard
- Requisiti di sicurezza per dati confidenziali
- API REST per dati in tempo reale
- Autenticazione e autorizzazione
- Logging e audit trail

## Troubleshooting

### Errore: "ChatGPT provider non è configurato"

**Soluzione:**
- Verifica di aver configurato `OpenAI:ApiKey` in appsettings
- Controlla che la chiave inizi con `sk-`
- Verifica che la chiave sia attiva sul dashboard OpenAI

### Errore: "Errore nella chiamata a ChatGPT"

**Possibili cause:**
1. **Credito esaurito**: Verifica il credito sul tuo account OpenAI
2. **Rate limit**: Tropppe richieste, attendi qualche secondo
3. **Connessione internet**: Verifica la tua connessione

### L'applicazione non genera output

**Checklist:**
- [ ] API key configurata correttamente
- [ ] Tutti i campi obbligatori compilati
- [ ] File Excel valido (se caricato)
- [ ] Connessione internet attiva
- [ ] Controlla i log della console per errori

## Best Practices

1. **Sii specifico**: Descrizioni dettagliate producono prompt migliori
2. **Fornisci esempi**: Specifica esempi di dati quando possibile
3. **Considera la sicurezza**: Scegli il livello di riservatezza appropriato
4. **Itera**: Se il prompt non è perfetto, rigeneralo con più dettagli
5. **Salva i prompt**: Conserva i prompt generati per riferimento futuro

## FAQ

**Q: Posso usare modelli GPT diversi?**
A: Sì, modifica `OpenAI:Model` in appsettings. Modelli disponibili: `gpt-4o`, `gpt-4-turbo`, `gpt-3.5-turbo`

**Q: Quanto costa per prompt?**
A: Dipende dal modello. GPT-4o: ~$0.01-0.05 per prompt. Controlla pricing OpenAI.

**Q: Posso usare altri AI provider?**
A: Sì, l'architettura supporta provider multipli. Implementa `IAIProvider` per il tuo provider.

**Q: I miei dati sono sicuri?**
A: I dati sono inviati solo alle API OpenAI secondo i loro termini di servizio. Non sono salvati localmente.

**Q: Posso modificare il template del prompt?**
A: Sì, modifica il metodo `BuildBasePrompt` in `PromptGeneratorService.cs`

## Supporto

Per ulteriori domande o problemi:
- Apri una issue su GitHub
- Consulta la documentazione OpenAI
- Verifica i log dell'applicazione in `bin/Debug/net8.0/logs/`

## Risorse Utili

- [Documentazione OpenAI API](https://platform.openai.com/docs)
- [ASP.NET Core Docs](https://docs.microsoft.com/aspnet/core)
- [Entity Framework Core](https://docs.microsoft.com/ef/core)
- [Bootstrap Documentation](https://getbootstrap.com/docs)
