using System.Text;

namespace EngineerCalc;

public class HtmlBuilder
{
    private readonly StringBuilder _builder;

    public HtmlBuilder(int initialCapacity)
    {
        _builder = new StringBuilder(initialCapacity);
    }

    public HtmlBuilder Clear()
    {
        _builder.Clear();
        return this;
    }

    public HtmlBuilder Details(string name, Action<HtmlBuilder> summary, Action<HtmlBuilder> content, bool isOpen)
    {
        _builder.Append($"<details name=\"{System.Net.WebUtility.HtmlEncode(name)}\"");
        if (isOpen)
        {
            _builder.Append(" open");
        }
        _builder.Append('>');
        _builder.Append("<summary>");
        summary(this);
        _builder.Append("</summary>");
        content(this);
        _builder.Append("</details>");
        return this;
    }

    public HtmlBuilder Paragraph(string className, string content, bool encode = true)
    {
        if (encode)
        {
            content = System.Net.WebUtility.HtmlEncode(content);
        }
        _builder.Append($"<p class=\"{className}\">{content}</p>");
        return this;
    }

    public override string ToString()
        => _builder.ToString();
}
