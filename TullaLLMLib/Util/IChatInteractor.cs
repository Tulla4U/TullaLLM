namespace TullaLLMLib.Util;

public interface IChatInteractor
{
    event EventHandler<MessageReceivedEventArgs>? OnMessageReceived;
    Task PrintLocalMessage(string name, string message, ChatType chatType);
    void SendGameMessage(string message, ChatType chatType);
    string GetPlayerName();
}

public enum ChatType
{
    Party,
    Say,
    Cwl1,
    Cwl2,
    Cwl3,
    Cwl4,
    Cwl5,
    Cwl6
}


public record MessageReceivedEventArgs(string Message, string Sender);

public static class ChatTypeExtensions
{
    public static bool TryParseCommand(string command, out ChatType result)
    {
        switch (command)
        {
            case "say" or "s":
                result = ChatType.Say;
                return true;
            case "party" or "p":
                result = ChatType.Party;
                return true;
            case "cwl1":
                result = ChatType.Cwl1;
                return true;
            case "cwl2":
                result = ChatType.Cwl2;
                return true;
            case "cwl3":
                result = ChatType.Cwl3;
                return true;
            case "cwl4":
                result = ChatType.Cwl4;
                return true;
            case "cwl5":
                result = ChatType.Cwl5;
                return true;
            case "cwl6":
                result = ChatType.Cwl6;
                return true;
            default:
                result = default;
                return false;
        }
    }
}
