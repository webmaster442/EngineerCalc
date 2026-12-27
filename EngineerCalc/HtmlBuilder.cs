using System.Text;

using DynamicEvaluator.Commands;

namespace EngineerCalc;

public sealed class HtmlBuilder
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

    public HtmlBuilder BeginDetails(string name,string summary, bool isOpen)
    {
        _builder.Append($"<details name=\"{System.Net.WebUtility.HtmlEncode(name)}\"");
        if (isOpen)
        {
            _builder.Append(" open");
        }
        _builder.Append('>');
        _builder.Append("<summary>");
        _builder.Append(System.Net.WebUtility.HtmlEncode(summary));
        _builder.Append("</summary>");
        return this;
    }

    public HtmlBuilder EndDetails()
    {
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

    public HtmlBuilder Paragraph(string content, Color color)
    {
        _builder.Append($"<p style=\"color:{color.ToString().ToLowerInvariant()}\">{System.Net.WebUtility.HtmlEncode(content)}</p>");
        return this;
    }

    public HtmlBuilder Span(string content, Color color)
    {
        _builder.Append($"<span style=\"color:{color.ToString().ToLowerInvariant()}\">{System.Net.WebUtility.HtmlEncode(content)}</span>");
        return this;
    }

    public HtmlBuilder BeginTable(string[] headers)
    {
        _builder.Append("<table>");
        _builder.Append("<thead><tr>");
        foreach (var header in headers)
        {
            _builder.Append($"<th>{System.Net.WebUtility.HtmlEncode(header)}</th>");
        }
        _builder.Append("</tr></thead>");
        _builder.Append("<tbody>");
        return this;
    }

    public HtmlBuilder AddTableRow(string[] cells)
    {
        _builder.Append("<tr>");
        foreach (var cell in cells)
        {
            _builder.Append($"<td>{System.Net.WebUtility.HtmlEncode(cell)}</td>");
        }
        _builder.Append("</tr>");
        return this;
    }

    public HtmlBuilder EndTable()
    {
        _builder.Append("</tbody>");
        _builder.Append("</table>");
        return this;
    }

    public override string ToString()
        => _builder.ToString();
}
