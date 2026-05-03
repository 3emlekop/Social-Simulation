using Constants;

public class DataConverter
{
    public static string ReplaceColorCodes(string text)
    {
        if (text.Contains('<'))
        {
            return text
            .Replace("</>", Colors.CloseTag)
            .Replace("<System>", Colors.System)
            .Replace("<Name>", Colors.Name)
            .Replace("<Action>", Colors.Action)
            .Replace("<Info>", Colors.Info)
            .Replace("<Error>", Colors.Error);
        }
        else
        {
            return text;
        }
    }
}
