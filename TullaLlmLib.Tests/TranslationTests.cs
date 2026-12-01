using Translate;

namespace TullaLlmLib.Tests;

public class TranslationTests
{
    [Fact]
    public async Task TranslateIncoming()
    {
        var config = new TranslationConfig
        {
            IncomingLanguage = Languages.English
        };
        var chat = new MockChat();

        var translateService = new TranslationHook(config, chat);
        
        chat.TriggerMessage("Hello, how can I help you?", "Tulla");

        await translateService.OnMessageReceived();
        
        Assert.NotEmpty(chat.Messages);
    }

    [Fact]
    public async Task TranslateSendCommand()
    {
        var config = new TranslationConfig();
        var chat = new MockChat();

        var translateService = new TranslationHook(config, chat);

        await translateService.OnMessageSent("Na wie geht's dir heut?");
        
        Assert.NotEmpty(chat.Messages);
    }
}
