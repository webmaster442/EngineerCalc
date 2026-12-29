using System.Net;
using System.Text;
using System.Web;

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
        _builder.Append($"<details name=\"{WebUtility.HtmlEncode(name)}\"");
        if (isOpen)
        {
            _builder.Append(" open");
        }
        _builder
            .Append('>')
            .Append("<summary>");
        summary(this);
        _builder.Append("</summary>");
        content(this);
        _builder.Append("</details>");
        return this;
    }

    public HtmlBuilder BeginDetails(string name,string summary, bool isOpen)
    {
        _builder.Append($"<details name=\"{WebUtility.HtmlEncode(name)}\"");
        if (isOpen)
        {
            _builder.Append(" open");
        }
        _builder
            .Append('>')
            .Append("<summary>");
        _builder.Append(WebUtility.HtmlEncode(summary));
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
            content = WebUtility.HtmlEncode(content);
        }
        _builder.Append($"<p class=\"{className}\">{content}</p>");
        return this;
    }

    public HtmlBuilder Paragraph(string content, Color color)
    {
        _builder.Append($"<p style=\"color:{color.ToString().ToLowerInvariant()}\">{WebUtility.HtmlEncode(content)}</p>");
        return this;
    }

    public HtmlBuilder Span(string content, Color color)
    {
        _builder.Append($"<span style=\"color:{color.ToString().ToLowerInvariant()}\">{WebUtility.HtmlEncode(content)}</span>");
        return this;
    }

    public HtmlBuilder BeginTable(params string[] headers)
    {
        _builder
            .Append("<table>")
            .Append("<thead><tr>");
        foreach (var header in headers)
        {
            _builder.Append($"<th>{WebUtility.HtmlEncode(header)}</th>");
        }
        _builder
            .Append("</tr></thead>")
            .Append("<tbody>");
        return this;
    }

    public HtmlBuilder AddTableRow(string[] cells, bool encode = true)
    {
        _builder.Append("<tr>");
        foreach (var cell in cells)
        {
            if (encode)
            {
                _builder.Append($"<td>{WebUtility.HtmlEncode(cell)}</td>");
            }
            else
            {
                _builder.Append($"<td>{cell}</td>");
            }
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

    public HtmlBuilder BeginPage(string title)
    {
        _builder.AppendLine($$"""
            <!doctype html>
            <html lang="en">
            <head>
                <meta charset="utf-8">
                <meta name="viewport" content="width=device-width, initial-scale=1">
                <meta name="color-scheme" content="light dark">
                <link rel="stylesheet" href="/pico.violet.min.css" type="text/css">
                <title>{{WebUtility.HtmlEncode(title)}}</title>
            </head>
            <body>
            <main class="container">
            """);
        return this;
    }

    public HtmlBuilder EndPage()
    {
        _builder.Append("</main></body></html>");
        return this;
    }

    public HtmlBuilder H1(string content)
    {
        _builder.Append($"<h1>{WebUtility.HtmlEncode(content)}</h1>");
        return this;
    }

    public HtmlBuilder H2(string content)
    {
        _builder.Append($"<h2>{WebUtility.HtmlEncode(content)}</h2>");
        return this;
    }

    public HtmlBuilder Raw(string rawHtml)
    {
        _builder.Append(rawHtml);
        return this;
    }

    public override string ToString()
        => _builder.ToString();
}
