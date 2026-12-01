using System;
using System.Threading.Tasks;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OllamaSharp;
using TullaLLMLib.Util;

namespace Translate;

public class TranslationHook : IDisposable
{
    private TranslationConfig config;
    private readonly IChatInteractor chatInteractor;
    private MessageReceivedEventArgs? lastMessage;
    private AIAgent? client;
    
    public TranslationHook(TranslationConfig config, IChatInteractor chatInteractor)
    {
        this.config = config;
        this.chatInteractor = chatInteractor;
        chatInteractor.OnMessageReceived += HandleMessageReceived;
    }

    private void HandleMessageReceived(object? sender, MessageReceivedEventArgs e)
    {
        if (e.Sender != playerName)
        {
            lastMessage = e;
        lastMessage = e;
        
        }
    }

    public async Task OnMessageSent(string message)
    {
        CreateClient();
        if (client is null)
        {
            return;
        }

        var chatType = GetChatTypeFromCommand(message, out var trimmedMessage);


        var language = config.OutgoingLanguage;

        if (trimmedMessage.StartsWith('['))
        {
            var languageEndIndex = trimmedMessage.IndexOf(']');
            language = trimmedMessage[1..languageEndIndex];
            trimmedMessage = trimmedMessage[(language.Length + 2)..].Trim();
            
        }
        
        var session = await client.CreateSessionAsync();
        var translation = 
            await client.RunAsync($"Translate this message into {language}: {trimmedMessage}", session);
        // await chatInteractor.PrintLocalMessage("Tester", translation.Text.TrimEnd(), ChatType.Party);
        chatInteractor.SendGameMessage(translation.Text.TrimEnd(), chatType);
    }

    public async Task OnMessageReceived(MessageReceivedEventArgs? message = null)
    {
        var baseMessage = message ?? lastMessage;
        if (baseMessage is null)
        {
            return;
        }
        CreateClient();
        if (client is null)
        {
            return;
        }
 
        var session = await client.CreateSessionAsync();
        var translation =
            await client.RunAsync($"Translate this message into {config.IncomingLanguage.ToString()}: {lastMessage.Message}", session);
        await chatInteractor.PrintLocalMessage(lastMessage.Sender, translation.Text.TrimEnd(), ChatType.Party);
        
        var translation = await client.RunAsync($"Translate this message into {config.IncomingLanguage.ToString()}: {baseMessage.Message}", session);
        await chatInteractor.PrintLocalMessage(baseMessage.Sender, translation.Text.TrimEnd(), ChatType.Party);
    }

    private ChatType GetChatTypeFromCommand(string message, out string trimmedMessage)
    {
        trimmedMessage = message;
        if (message[0] != '/')
        {
            return ChatType.Say;
        }

        var command = message[1..message.IndexOf(' ')];
        trimmedMessage = message[(command.Length + 2)..];
        
        return ChatTypeExtensions.TryParseCommand(command, out var result) ? result : ChatType.Say;
    }

    private void CreateClient()
    {
        if (client is not null)
        {
            return;
        }

        var options = new ChatOptions
            {
                ToolMode = ChatToolMode.None,
                MaxOutputTokens = 10000,
                Instructions =
                    "You are a translator. Respond only with the translated message in the language requested. Be casual where possible, these aren't overly formal conversations. Should the message be in the desired language already respond with the initial message. Messages must be shorter than 255 characters long.",
                ResponseFormat = new ChatResponseFormatText()
            };
        var chatOptions = new ChatClientAgentOptions
        {
            ChatOptions = options,
            Name = "Translator",
        };
        client = new OllamaApiClient(new OllamaApiClient.Configuration
            {
                Model = config.ModelName,
                Uri = new Uri(config.OllamaUri)
            })
            .AsAIAgent(chatOptions);
    }

    public void Dispose()
    {
        chatInteractor.OnMessageReceived -= HandleMessageReceived;
    }
}
