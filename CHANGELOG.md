# Changelog

All notable changes to this project are documented here. The format is based on
[Keep a Changelog](https://keepachangelog.com/en/1.1.0/).

## [Unreleased]

### Added
- Initial solution scaffold: `Florin.Core`, `Florin.App` (Avalonia), `Florin.Core.Tests`.
- Domain model: 53 entities + `FlorinDbContext` (EF Core 11 + SQLite), with
  table-per-hierarchy inheritance (Account/MatchTemplate/FileAttachment families).
- Cross-platform desktop shell (Windows, macOS, Linux) with Fluent theme (Avalonia 11.3).
- CI matrix (Ubuntu/Windows/macOS), issue/PR templates, community docs.
