# Contributing to Florin

Thanks for your interest! Florin is public-domain software (Unlicense) — by
contributing you agree your contributions are released into the public domain
on the same terms.

## Getting started

```bash
dotnet restore
dotnet build
dotnet test
```

- **.NET 11 SDK** required. For the UI previewer in Visual Studio, install the
  **"Avalonia for Visual Studio"** extension (JetBrains Rider has a built-in
  previewer). The desktop app is `src/Florin.App`.

## Project layout

| Project | Purpose |
|---------|---------|
| `src/Florin.Core` | Domain model + EF Core/SQLite persistence |
| `src/Florin.App` | Avalonia cross-platform desktop UI (Win/macOS/Linux) |
| `tests/Florin.Core.Tests` | xUnit tests |

## Ground rules

Florin is an **independent, clean-room reimplementation**. It can read/import
files from other personal-finance apps for **interoperability**, but:

- **Do not** paste in third-party source, decompiled code, or assets (icons,
  images, bundled data files) from any other application.
- **Do not** add another product's name or branding to the UI or packaging.
- Keep financial amounts as `decimal` (never `double`).

## Style

- `dotnet format` before pushing; respect `.editorconfig`.
- Conventional-ish commit subjects (`feat:`, `fix:`, `docs:`, `refactor:`…).
- One logical change per PR; include/adjust tests.
