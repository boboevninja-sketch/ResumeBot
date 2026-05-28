using Telegram.Bot;
using Telegram.Bot.Exceptions;
using Telegram.Bot.Polling;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;
using Telegram.Bot.Types.ReplyMarkups;

var BOT_TOKEN = "8917425145:AAFLR3PQu-5W0LKZN_Yfx58WS9i7GPj3Y14";
var bot = new TelegramBotClient(BOT_TOKEN);

var state = new Dictionary<long, string>();
var resumes = new Dictionary<long, ResumeDraft>();

using var cts = new CancellationTokenSource();
bot.StartReceiving(HandleUpdateAsync, HandleErrorAsync, new ReceiverOptions { AllowedUpdates = Array.Empty<UpdateType>() }, cts.Token);

Console.WriteLine("Resume bot ishga tushdi");
Console.ReadLine();
cts.Cancel();

async Task HandleUpdateAsync(ITelegramBotClient bot, Update update, CancellationToken ct)
{
    if (update.Message is { } msg)
        await HandleMessage(msg, ct);
}

async Task HandleMessage(Message msg, CancellationToken ct)
{
    var chatId = msg.Chat.Id;
    var text = msg.Text ?? "";

    if (text == "/start")
    {
        await bot.SendMessage(chatId, "🧾 Resume botga xush kelibsiz!\n\n/create_resume - boshlash", cancellationToken: ct);
        return;
    }

    if (text == "/create_resume")
    {
        resumes[chatId] = new ResumeDraft();
        state[chatId] = "name";
        await bot.SendMessage(chatId, "Ismingizni yozing:", cancellationToken: ct);
        return;
    }

    if (!state.TryGetValue(chatId, out var s)) return;

    if (s == "name")
    {
        resumes[chatId].Name = text;
        state[chatId] = "phone";
        await bot.SendMessage(chatId, "Telefon raqamingiz:", cancellationToken: ct);
        return;
    }

    if (s == "phone")
    {
        resumes[chatId].Phone = text;
        state[chatId] = "skills";
        await bot.SendMessage(chatId, "Skills:", cancellationToken: ct);
        return;
    }

    if (s == "skills")
    {
        resumes[chatId].Skills = text;
        state.Remove(chatId);

        var r = resumes[chatId];
        await bot.SendMessage(chatId,
            $"✅ Resume tayyor:\n\nIsm: {r.Name}\nTelefon: {r.Phone}\nSkills: {r.Skills}",
            cancellationToken: ct);

        // keyin xohlasangiz PDF/DOC yuborish qo‘shiladi
        return;
    }
}

Task HandleErrorAsync(ITelegramBotClient bot, Exception ex, HandleErrorSource source, CancellationToken ct)
{
    Console.WriteLine(ex.ToString());
    return Task.CompletedTask;
}

class ResumeDraft
{
    public string Name { get; set; } = "";
    public string Phone { get; set; } = "";
    public string Skills { get; set; } = "";
}