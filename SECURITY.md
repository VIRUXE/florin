# Security Policy

## Reporting a vulnerability

Please **do not** open a public issue for security vulnerabilities.

Instead, report them privately via GitHub's
[private vulnerability reporting](https://github.com/VIRUXE/florin/security/advisories/new)
(Security → Report a vulnerability). We aim to acknowledge reports within a few
days.

Because Florin handles financial data and an encrypted document store, we take
the following especially seriously:

- Weaknesses in the document encryption / key handling
- Mishandling of stored credentials (e.g. online-banking logins)
- Any path that could corrupt or leak a user's ledger

## Supported versions

Florin is pre-1.0; only the latest `main` is supported while under active
development.
