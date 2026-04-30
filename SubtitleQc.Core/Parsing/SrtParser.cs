using System;
using System.Collections.Generic;
using System.Globalization;
using SubtitleQc.Core.Models;
using SubtitleQc.Core.Parsing.Abstractions;

namespace SubtitleQc.Core.Parsing;

/// <summary>
/// Reads SubRip (.srt) text into the canonical cue model.
/// Block layout: optional numeric index, "HH:MM:SS,fff --> HH:MM:SS,fff",
/// followed by one or more text lines.
/// </summary>
public sealed class SrtParser : ISubtitleParser
{
    public string FormatName => "SRT";

    public IReadOnlyList<Cue> Parse(string content)
    {
        ArgumentNullException.ThrowIfNull(content);
        IReadOnlyList<SubtitleBlock> blocks = BlockSplitter.Split(content);
        var cues = new List<Cue>();
        foreach (SubtitleBlock block in blocks)
        {
            Cue? cue = TryParseBlock(block, cues.Count + 1);
            if (cue is not null)
            {
                cues.Add(cue);
            }
        }
        return cues;
    }

    private static Cue? TryParseBlock(SubtitleBlock block, int fallbackIndex)
    {
        if (block.Lines.Count == 0)
        {
            return null;
        }
        int timecodeIndex = LocateTimecodeLine(block);
        if (timecodeIndex < 0)
        {
            return null;
        }
        TimecodeRange range = TimecodeRange.Parse(block.Lines[timecodeIndex]);
        IReadOnlyList<string> textLines = ExtractTextLines(block, timecodeIndex);
        string id = ResolveId(block, timecodeIndex, fallbackIndex);
        return new Cue(id, range.Start, range.End, textLines);
    }

    private static int LocateTimecodeLine(SubtitleBlock block)
    {
        for (int i = 0; i < block.Lines.Count; i++)
        {
            if (block.Lines[i].Contains("-->"))
            {
                return i;
            }
        }
        return -1;
    }

    private static IReadOnlyList<string> ExtractTextLines(SubtitleBlock block, int timecodeIndex)
    {
        var text = new List<string>();
        for (int i = timecodeIndex + 1; i < block.Lines.Count; i++)
        {
            text.Add(block.Lines[i]);
        }
        return text;
    }

    private static string ResolveId(SubtitleBlock block, int timecodeIndex, int fallbackIndex)
    {
        if (timecodeIndex == 1 && int.TryParse(block.Lines[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out _))
        {
            return block.Lines[0].Trim();
        }
        return fallbackIndex.ToString(CultureInfo.InvariantCulture);
    }
}
