using System;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Windowing;
using Translate;

namespace TullaLLM.Windows;

public class TranslationConfigWindow : Window, IDisposable
{
    private readonly Configuration configuration;

    public TranslationConfigWindow(Configuration configuration) : base("Translation Config", ImGuiWindowFlags.None)
    {
        this.configuration = configuration;
    }

    public void Dispose()
    {
        // TODO release managed resources here
    }

    public override void Draw()
    {
        var translateConfig = configuration.TranslationConfig;
        var ollamaUrl = translateConfig.OllamaUri;
        if (ImGui.InputText("URL to your Ollama Endpoint", ref ollamaUrl))
        {
            translateConfig.OllamaUri = ollamaUrl;
            configuration.Save();
        }
        
        var modelName = translateConfig.ModelName;
        if (ImGui.InputText("Translation model", ref modelName))
        {
            translateConfig.ModelName = modelName;
            configuration.Save();
        }

        var incomingLanguage = translateConfig.IncomingLanguage;
        if (ImGui.InputText("Translate incoming to", ref incomingLanguage) )
        {
            translateConfig.IncomingLanguage = incomingLanguage;
            configuration.Save();
        }
        
        var outgoingLanguage = translateConfig.OutgoingLanguage;
        if (ImGui.InputText("Translate outgoing to", ref outgoingLanguage))
        {
            translateConfig.OutgoingLanguage = outgoingLanguage;
            configuration.Save();
        }

        var autoTranslateIncoming = configuration.TranslationConfig.AlwaysTranslateIncomingMessages;
        if (ImGui.Checkbox("Auto translate incoming messages", ref autoTranslateIncoming))
        {
            configuration.TranslationConfig.AlwaysTranslateIncomingMessages = autoTranslateIncoming;
            configuration.Save();
        }
    }
}
