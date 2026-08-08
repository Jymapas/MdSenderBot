# Repository Guidelines

## Project Structure & Module Organization

This is a deliberately small .NET 10 console application. The executable logic is in
[`Program.cs`](Program.cs), using top-level statements for argument parsing, Markdown file
validation, `.env` loading, and Telegram delivery. Project and dependency settings are in
[`MdSenderBot.csproj`](MdSenderBot.csproj). [`CLAUDE.md`](CLAUDE.md) contains the detailed
behavior contract, including exit codes and Telegram Rich Message formatting notes.

There is currently no separate source, asset, or test directory. `.env.example` documents the
required local configuration; `.env` is local-only and ignored by Git. Build output is generated
under `bin/` and `obj/`.

## Build, Test, and Development Commands

```bash
dotnet restore                         # restore NuGet packages
dotnet build                           # compile the application
dotnet run -- ./path/to/file.md --dry-run  # validate and print without network access
dotnet run -- ./path/to/file.md        # send the Markdown to Telegram
```

Use `--dry-run` first. It checks that the file is non-empty and within the 32,768 Unicode-codepoint
Rich Message limit. A real run requires `BOT_TOKEN` and numeric `OWNER_CHAT_ID` in `.env`.

## Coding Style & Naming Conventions

Follow standard C# formatting: four-space indentation, braces on separate lines, nullable
reference types enabled, and implicit usings enabled. Use `PascalCase` for types, methods, and
constants; use `camelCase` for locals and parameters. Keep the current top-level sequential
flow unless a change clearly benefits from extracting a focused method or type. Preserve
Unicode-safe character counting with `EnumerateRunes()`.

## Testing Guidelines

No automated test project currently exists. Verify changes with `dotnet build`, a successful
`--dry-run`, and relevant negative-path checks (missing file, empty file, oversized Markdown, and
missing or malformed `.env`). Do not make network calls in validation-only checks.

## Commit & Pull Request Guidelines

There is no existing Git history to establish a repository-specific convention. Use concise
imperative Conventional Commit-style messages, for example `fix: reject oversized messages` or
`docs: update setup instructions`. Pull requests should explain the behavior change, list
validation commands run, link a related issue when applicable, and call out configuration or
security implications. Never include bot tokens or real `.env` contents.

## Security & Configuration

Keep secrets in `.env`; never log, commit, or paste `BOT_TOKEN`. Review error handling to ensure
future diagnostics expose useful API details without disclosing credentials.
