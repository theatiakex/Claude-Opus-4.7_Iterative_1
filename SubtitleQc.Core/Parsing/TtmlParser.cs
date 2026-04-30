using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Xml.Linq;
using SubtitleQc.Core.Models;
using SubtitleQc.Core.Parsing.Abstractions;

namespace SubtitleQc.Core.Parsing;

/// <summary>
/// Reads TTML (Timed Text Markup Language, XML-based) into the canonical
/// cue model. Each &lt;p&gt; element is one cue; nested &lt;br/&gt;
/// elements split a cue into lines. The parser is intentionally
/// namespace-agnostic (matches by local name) so the standard TTML
/// namespace and the various profile-specific namespaces all work
/// without per-flavour branching.
/// </summary>
public sealed class TtmlParser : ISubtitleParser
{
    private const string ParagraphElementName = "p";
    private const string LineBreakElementName = "br";
    private static readonly XName XmlIdAttribute = XNamespace.Xml + "id";

    public string FormatName => "TTML";

    public IReadOnlyList<Cue> Parse(string content)
    {
        ArgumentNullException.ThrowIfNull(content);
        XDocument document = XDocument.Parse(content);
        IEnumerable<XElement> paragraphs = SelectParagraphs(document);
        return ConvertParagraphs(paragraphs);
    }

    private static IEnumerable<XElement> SelectParagraphs(XDocument document)
    {
        if (document.Root is null)
        {
            return Enumerable.Empty<XElement>();
        }
        return document.Root.Descendants()
            .Where(e => string.Equals(e.Name.LocalName, ParagraphElementName, StringComparison.Ordinal));
    }

    private static IReadOnlyList<Cue> ConvertParagraphs(IEnumerable<XElement> paragraphs)
    {
        var cues = new List<Cue>();
        foreach (XElement paragraph in paragraphs)
        {
            Cue? cue = TryConvertParagraph(paragraph, cues.Count + 1);
            if (cue is not null)
            {
                cues.Add(cue);
            }
        }
        return cues;
    }

    private static Cue? TryConvertParagraph(XElement paragraph, int fallbackIndex)
    {
        string? beginToken = (string?)paragraph.Attribute("begin");
        string? endToken = (string?)paragraph.Attribute("end");
        if (string.IsNullOrWhiteSpace(beginToken) || string.IsNullOrWhiteSpace(endToken))
        {
            return null;
        }
        TimeSpan start = TtmlTimeParser.Parse(beginToken);
        TimeSpan end = TtmlTimeParser.Parse(endToken);
        IReadOnlyList<string> lines = ExtractLines(paragraph);
        string id = ResolveId(paragraph, fallbackIndex);
        return new Cue(id, start, end, lines);
    }

    private static IReadOnlyList<string> ExtractLines(XElement paragraph)
    {
        var lines = new List<string>();
        var current = new System.Text.StringBuilder();
        foreach (XNode node in paragraph.Nodes())
        {
            AppendNode(node, current, lines);
        }
        lines.Add(current.ToString());
        return lines;
    }

    private static void AppendNode(XNode node, System.Text.StringBuilder current, List<string> lines)
    {
        if (IsLineBreak(node))
        {
            lines.Add(current.ToString());
            current.Clear();
            return;
        }
        if (node is XText textNode)
        {
            current.Append(textNode.Value);
            return;
        }
        if (node is XElement element)
        {
            current.Append(element.Value);
        }
    }

    private static bool IsLineBreak(XNode node)
    {
        return node is XElement element
            && string.Equals(element.Name.LocalName, LineBreakElementName, StringComparison.Ordinal);
    }

    private static string ResolveId(XElement paragraph, int fallbackIndex)
    {
        string? xmlId = (string?)paragraph.Attribute(XmlIdAttribute);
        if (!string.IsNullOrWhiteSpace(xmlId))
        {
            return xmlId;
        }
        return fallbackIndex.ToString(CultureInfo.InvariantCulture);
    }
}
