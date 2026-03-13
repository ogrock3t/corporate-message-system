namespace Itmo.ObjectOrientedProgramming.Lab2.Formatters.Decorators;

public class MarkDownFormatter : IFormatter
{
    private readonly IFormatter _formatter;

    public MarkDownFormatter(IFormatter formatter)
    {
        _formatter = formatter;
    }

    public void WriteTitle(string title)
    {
        string formattedTitle = FormattingTitle(title);

        _formatter.WriteTitle(formattedTitle);
    }

    public void WriteText(string text)
    {
        string formattedText = FormattingText(text);

        _formatter.WriteText(formattedText);
    }

    private string FormattingTitle(string title)
    {
        return $"# {title}";
    }

    private string FormattingText(string text)
    {
        return $"### {text}";
    }
}