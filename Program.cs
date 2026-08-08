using Telegram.Bot;
using Telegram.Bot.Exceptions;
using Telegram.Bot.Types;

const int MaxRichMessageChars = 32768;

bool dryRun = args.Contains("--dry-run");
string? mdPath = args.FirstOrDefault(a => !a.StartsWith("--"));

if (mdPath is null)
{
    Console.Error.WriteLine("Использование: dotnet run -- <путь/к/файлу.md> [--dry-run]");
    return 1;
}

if (!File.Exists(mdPath))
{
    Console.Error.WriteLine($"Ошибка: файл не найден: {mdPath}");
    return 2;
}

var markdown = await File.ReadAllTextAsync(mdPath);
if (string.IsNullOrWhiteSpace(markdown))
{
    Console.Error.WriteLine($"Ошибка: файл '{mdPath}' пуст.");
    return 2;
}

var charCount = markdown.EnumerateRunes().Count();
if (charCount > MaxRichMessageChars)
{
    Console.Error.WriteLine(
        $"Ошибка: {charCount} символов, лимит Rich Message — {MaxRichMessageChars}. Сократите файл.");
    return 3;
}

if (dryRun)
{
    Console.WriteLine(markdown);
    Console.WriteLine($"--- {charCount}/{MaxRichMessageChars} символов, отправка пропущена (--dry-run) ---");
    return 0;
}

var envPath = new[]
    {
        Path.Combine(Directory.GetCurrentDirectory(), ".env"),
        Path.Combine(AppContext.BaseDirectory, ".env"),
    }
    .FirstOrDefault(File.Exists);

if (envPath is null)
{
    Console.Error.WriteLine("Ошибка: файл .env не найден (искал в текущей директории и рядом с бинарником).");
    return 4;
}

var env = new Dictionary<string, string>(StringComparer.Ordinal);
foreach (var line in File.ReadLines(envPath))
{
    var trimmed = line.Trim();
    if (trimmed.Length == 0 || trimmed.StartsWith('#')) continue;
    var idx = trimmed.IndexOf('=');
    if (idx <= 0) continue;
    env[trimmed[..idx].Trim()] = trimmed[(idx + 1)..].Trim().Trim('"', '\'');
}

if (!env.TryGetValue("BOT_TOKEN", out var botToken) || string.IsNullOrWhiteSpace(botToken))
{
    Console.Error.WriteLine($"Ошибка: в {envPath} отсутствует или пуст BOT_TOKEN.");
    return 4;
}
if (!env.TryGetValue("OWNER_CHAT_ID", out var ownerRaw) || !long.TryParse(ownerRaw, out var ownerChatId))
{
    Console.Error.WriteLine($"Ошибка: в {envPath} отсутствует или некорректен OWNER_CHAT_ID.");
    return 4;
}

var bot = new TelegramBotClient(botToken);
var richMessage = new InputRichMessage { Markdown = markdown };

try
{
    var sent = await bot.SendRichMessage(ownerChatId, richMessage);
    Console.WriteLine($"Готово: сообщение отправлено (message_id={sent.MessageId}).");
    return 0;
}
catch (ApiRequestException ex)
{
    Console.Error.WriteLine($"Ошибка Telegram API ({ex.ErrorCode}): {ex.Message}");
    return 5;
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Ошибка сети: {ex.Message}");
    return 6;
}
