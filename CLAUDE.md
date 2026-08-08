# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## What this is

A minimal single-file C# console bot (`Program.cs`, top-level statements) that reads a `.md`
file passed as a CLI argument and sends it as **one** Telegram message to a fixed owner chat,
using Telegram's `sendRichMessage` API (Bot API 10.x) via the `Telegram.Bot` NuGet package
(>=22.10.2.1). Unlike the legacy `sendMessage` + `parse_mode=MarkdownV2`, Rich Messages parse
GFM-compatible Markdown server-side — no manual escaping of the file content is needed, and the
limit is 32768 characters (not 4096).

## Commands

```bash
dotnet build                              # build
dotnet run -- ./path/to/file.md           # send file.md as one Telegram message
dotnet run -- ./path/to/file.md --dry-run # print content + char count, no network call
```

There is no test suite; verification is manual via `--dry-run` (content/limit checks) and
negative-path runs (see exit codes below).

## Architecture

Everything lives in `Program.cs` as sequential top-level statements — no classes, no DI. Flow:

1. Parse args: required `.md` path, optional `--dry-run` flag.
2. Read the file, count characters via `EnumerateRunes()` (correct Unicode codepoint count,
   not UTF-16 code units), reject if over 32768 (Rich Message limit).
3. If `--dry-run`, print content + count and exit — no `.env` or network access.
4. Otherwise load `.env` (manual `KEY=VALUE` parser, no dotenv package), searched first in
   `Directory.GetCurrentDirectory()` then `AppContext.BaseDirectory`.
5. Build `InputRichMessage { Markdown = markdown }` and call
   `bot.SendRichMessage(ownerChatId, richMessage)`.

Exit codes: `1` no path arg, `2` file missing/empty, `3` over char limit, `4` `.env` missing or
invalid, `5` Telegram API error (`ApiRequestException`), `6` other/network error, `0` success.

## Configuration

`.env` (git-ignored, not committed) holds `BOT_TOKEN` and `OWNER_CHAT_ID`; `.env.example` is the
committed template. The bot token must never be logged, printed, or included in any error
message — error handlers only surface `ex.ErrorCode`/`ex.Message` from Telegram, never the token
itself.

## Rich Message formatting notes

- Content is passed to `InputRichMessage.Markdown` as-is; Telegram parses GFM-style Markdown
  server-side (headings, tables, checklists, blockquotes, fenced code, etc.).
- Standard GFM pipe tables do **not** support merged cells. To span/merge cells, embed a raw
  HTML `<table>` block (with `rowspan`/`colspan`) directly in the Markdown instead — but note
  Markdown syntax is *not* parsed inside raw HTML block tags (except `<details>`,
  `<tg-collage>`, `<tg-slideshow>`), so formatting inside an HTML table must use HTML tags
  (`<b>`, `<i>`, `<a href="">`) rather than `**bold**`/`[text](url)` syntax.
