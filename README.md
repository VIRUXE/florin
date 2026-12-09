# Florin

**Florin** is a free, open-source personal-finance app for **Windows, macOS, and
Linux** — accounts, a transaction ledger, budgets, investments, and reports, with
an encrypted local document and import support for common finance formats.

Built with **.NET 11**, **Avalonia**, and **EF Core / SQLite**. Released into the
public domain under the [Unlicense](LICENSE).

> Florin is an independent project and is not affiliated with, authorized by, or
> endorsed by any other software vendor. Product names of other applications are
> used only to describe file/format compatibility.

---

## Status

Early development. The data layer and app shell are scaffolded; the ledger UI and
import pipeline are in progress. See [CHANGELOG](CHANGELOG.md) and the roadmap below.

## Features (planned)

- **Accounts & ledger** — checking, savings, credit, cash, loans; transfers,
  splits, reconciliation, scheduled/recurring transactions.
- **Categories & payees** with rule-based auto-matching.
- **Budgets** — including cash-flow / envelope budgeting.
- **Investments** — securities, holdings, cost basis, prices, multi-currency.
- **Reports & charts** — income/expense, net worth, cash flow.
- **Import** — OFX / QFX / QIF / CSV, and documents from iBank / Banktivity.
- **Encrypted document** — AES-encrypted local store with password protection.

## Architecture

| Project | Purpose | Tech |
|---------|---------|------|
| `src/Florin.Core` | Domain model + persistence | .NET 11, EF Core 11 + SQLite |
| `src/Florin.App`  | Cross-platform desktop UI | Avalonia 11 (Fluent) |
| `tests/Florin.Core.Tests` | Unit tests | xUnit |

The document model is persisted with EF Core on SQLite and uses
table-per-hierarchy inheritance for the account, match-template, and
file-attachment families.

## Building

Requires the **.NET 11 SDK** (<https://dotnet.microsoft.com/download>).

```bash
dotnet restore
dotnet build
dotnet test
dotnet run --project src/Florin.App
```

### Viewing the UI designs

Avalonia renders views (`.axaml`) in a live previewer:

- **Visual Studio** — install the free **"Avalonia for Visual Studio"** extension,
  then open any `.axaml` to see the preview pane.
- **JetBrains Rider** — previewer is built in.

Each view ships a `Design.DataContext` so the previewer shows live sample data.

## Roadmap

1. **Core** — refine EF relationships/keys, add migrations, open/create a document. *(in progress)*
2. **Import** — OFX/QFX first, then QIF/CSV.
3. **Security** — AES document encryption + credential storage (per-OS).
4. **App** — accounts tree + transaction register, then budgets, investments, reports.

## Contributing

See [CONTRIBUTING.md](CONTRIBUTING.md) and the [Code of Conduct](CODE_OF_CONDUCT.md).
Issues and PRs welcome.

## License

[Unlicense](LICENSE) — public domain.
