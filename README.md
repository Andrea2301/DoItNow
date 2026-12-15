# DoItNow

**A local-first desktop workspace for developers: tasks, code notes, an encrypted secrets
vault and on-device AI. Built with WPF and .NET 8.**

DoItNow brings the tools a developer uses all day into one window: a daily planner, a
syntax-highlighted code notes editor, an AES-256-GCM vault for API keys and `.env` values,
offline document conversion, and a hybrid AI assistant that can run entirely on your
machine. Local profiles, nine themes, a desktop widget and SQLite persistence. No account
required.

<p>
  <img alt=".NET 8" src="https://img.shields.io/badge/.NET-8.0-512BD4?logo=dotnet&logoColor=white">
  <img alt="WPF" src="https://img.shields.io/badge/UI-WPF-0C54C2?logo=windows&logoColor=white">
  <img alt="MVVM" src="https://img.shields.io/badge/Pattern-MVVM-CCF658?logoColor=black">
  <img alt="SQLite" src="https://img.shields.io/badge/Data-SQLite%20%2B%20EF%20Core-003B57?logo=sqlite&logoColor=white">
  <img alt="AI" src="https://img.shields.io/badge/AI-Ollama%20%7C%20Groq-7C6BFF">
  <a href="https://github.com/Andrea2301/DoItNow/actions/workflows/build.yml"><img alt="Build" src="https://github.com/Andrea2301/DoItNow/actions/workflows/build.yml/badge.svg?branch=main"></a>
  <a href="https://github.com/Andrea2301/DoItNow/releases/latest"><img alt="Latest release" src="https://img.shields.io/github/v/release/Andrea2301/DoItNow?label=release&color=7C6BFF"></a>
</p>

---

## Demo

<img alt="DoItNow demo tour" src="docs/screenshots/demo.gif" width="820">

A quick tour: local profiles, dashboard, tasks, code notes, key vault, document tools,
trash and the desktop widget. More stills in
[`docs/screenshots/`](docs/screenshots/).

---

## Features

- **Tasks and calendar** — Kanban board with drag and drop, card view, categories,
  priorities, search, filters and a date-driven dashboard with agenda and progress.
- **Code notes** — an AvalonEdit editor with line numbers, highlighting for eight
  languages, unsaved-change tracking and export to real source files.
- **Encrypted vault** — AES-256-GCM entries for API keys, tokens and passwords. Import
  `.env` files and AWS credentials, attach encrypted files, and back up to a synced folder
  or Google Drive. Protected by Windows DPAPI or an optional master password.
- **AI workspace** — chat and document tools backed by local
  [Ollama](https://ollama.com) or [Groq Cloud](https://console.groq.com), with automatic
  fallback in `Auto` mode. A built-in guide explains how to connect either provider.
- **Document conversion** — turn PDF, Word, Excel, CSV, JSON, Markdown and plain text into
  other formats locally: 26 routes, batch queue, preview, page/sheet/delimiter selection.
  Nothing is uploaded.
- **Local profiles** — separate workspaces per person, each with its own database,
  settings, chat history and vault, plus an optional password and a delete action on
  every profile card.
- **Trash** — deleted tasks, notes, vault entries and vault attachments are kept until
  you restore them or empty the trash manually.
- **Desktop widget** — a frameless panel with the clock, today's progress, task counters
  and quick add; movable, pinnable and independently themed.
- **Nine themes and two languages** — switch palettes and Spanish/English instantly from
  Settings. The choice is persisted per machine.

---

## Tech stack

| Layer | Technology |
| --- | --- |
| Runtime | .NET 8 (`net8.0-windows`) |
| UI | WPF / XAML |
| Presentation | MVVM with `CommunityToolkit.Mvvm` |
| Persistence | SQLite + EF Core 9 |
| Editor | AvalonEdit |
| Security | AES-256-GCM, PBKDF2-SHA256, Windows DPAPI |
| AI | Ollama (local) + Groq Cloud (OpenAI-compatible) |
| Tests | xUnit |

---

## Getting started

### Download

Grab the latest portable build from the
[releases page](https://github.com/Andrea2301/DoItNow/releases/latest): Windows x64,
framework-dependent, no installer and no administrator rights. It needs the
[.NET 8 Desktop Runtime](https://dotnet.microsoft.com/download/dotnet/8.0). Unzip and run
`DoItNow.exe`.

### Requirements

- Windows 10 or newer
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- Optional: [Ollama](https://ollama.com) for fully local AI
- Optional: a free [Groq API key](https://console.groq.com) for cloud AI

### Build and run

```powershell
git clone https://github.com/Andrea2301/DoItNow.git
cd DoItNow
dotnet restore DoItNow/DoItNow.csproj
dotnet build DoItNow/DoItNow.csproj
dotnet run --project DoItNow/DoItNow.csproj
```

Or open `DoItNow.sln` in Visual Studio 2022 and press **F5**.

> When building the solution from the CLI, add `-m:1`
> (`dotnet build DoItNow.sln -m:1`) to avoid a known WPF temporary-assembly race.

### First run

1. Create a profile on the sign-in screen (name and, optionally, a password of at least
   eight characters).
2. Each profile stores its own data; the vault starts in automatic DPAPI mode until you
   set a vault master password.
3. Use the sign-out button in the left rail to switch workspaces.

### Tests

```powershell
dotnet test DoItNow.Tests/DoItNow.Tests.csproj
```

The suite covers cryptography, the vault, AWS and `.env` importers, backup stores, Google
Drive auth and the profile registry. Tests use temporary databases and never touch real data.

---

## AI setup

Open **Settings → AI** and choose a provider:

- **Ollama** — install it, run `ollama pull llama3.2`, then `ollama serve`. Everything stays
  on your machine.
- **Groq Cloud** — create a free account at [console.groq.com](https://console.groq.com),
  generate an API key and paste it into Settings.
- **Auto** — use local Ollama when available and fall back to Groq otherwise.

The `?` button in the chat header (and the link in Settings) opens a step-by-step guide
covering key creation, where to paste it, how to revoke it, local model setup, privacy and
common errors.

---

## Configuration

```powershell
Copy-Item DoItNow/appsettings.example.json DoItNow/appsettings.json
```

```json
{
  "AiSettings": {
    "Provider": "Auto",
    "OllamaEndpoint": "http://localhost:11434",
    "OllamaModel": "llama3.2",
    "GroqApiKey": "YOUR_GROQ_API_KEY"
  },
  "AppSettings": {
    "Theme": "dark"
  }
}
```

`Provider` accepts `Auto`, `Ollama` or `Groq`. `Theme` accepts `light`, `dark`, `sepia`,
`midnight`, `ocean`, `nord`, `rose`, `cinnamoroll` or `contrast`.

`appsettings.json` is git-ignored. Never commit real API keys. The Settings screen masks
keys by default and reveals them only on demand.

---

## Security notes

- Vault entries are encrypted with AES-256-GCM before they reach SQLite. The key is either
  wrapped with Windows DPAPI or derived from a master password with PBKDF2-SHA256
  (210,000 iterations).
- The master password is not recoverable. Changing or removing it re-encrypts entries and
  attachments.
- A profile password locks the app UI, not the database. Tasks, notes and chat remain
  readable on disk; keep secrets in the vault and use BitLocker for full disk encryption.
- Each profile database lives at
  `%LOCALAPPDATA%\DoItNow\profiles\<profile-id>\doitnow.db`.

---

## Demo mode (CLI)

Useful for screenshots and quick reviews. The app still opens the profile screen unless
`--profile` can sign in automatically.

| Flag | Description |
| --- | --- |
| `--profile=<name>` | Sign in directly when the profile has no password. |
| `--demo` | Load curated tasks and a sample AI conversation. |
| `--theme=<id>` | Override the theme for this launch. |
| `--section=<name>` | Open `dashboard`, `tasks`, `notes`, `vault`, `chat`, `doctools` or `settings`. |
| `--widget` | Open the desktop widget alongside the main window. |

Example:

```powershell
dotnet run --project DoItNow/DoItNow.csproj -- --profile=Demo --demo --theme=dark --section=dashboard
```

---

## Project structure

```text
DoItNow/
├─ DoItNow/                 # WPF app: Views, ViewModels, Services, Models, Data, Styles
│  └─ Assets/DoItNow.ico    # Multi-size app icon
├─ DoItNow.Tests/           # xUnit test suite
├─ docs/screenshots/        # Portfolio screenshots
└─ DoItNow.sln
```

---

## License

Released under the [MIT License](LICENSE).
