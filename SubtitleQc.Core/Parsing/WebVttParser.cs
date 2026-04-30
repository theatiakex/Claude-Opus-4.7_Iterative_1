using System;
using System.Collections.Generic;
using System.Globalization;
using SubtitleQc.Core.Models;
using SubtitleQc.Core.Parsing.Abstractions;

namespace SubtitleQc.Core.Parsing;

/// <summary>
/// Reads WebVTT (.vtt) text into the canonical cue model. Honours the
/// mandatory "WEBVTT" signature and silently skips NOTE / STYLE /
/// REGION blocks since they are not cue payloads.
/// </summary>
public sealed class WebVttParser : ISubtitleParser
{
    private static readonly string[] SkippableBlockHeaders = { "NOTE", "STYLE", "REGION" };

    public string FormatName => "WebVTT";

    public IReadOnlyList<Cue> Parse(string content)
    {
        ArgumentNullException.ThrowIfNull(content);
        IReadOnlyList<SubtitleBlock> blocks = BlockSplitter.Split(content);
        EnsureSignature(blocks);
        return ConvertBlocks(blocks);
    }

    private static void EnsureSignature(IReadOnlyList<SubtitleBlock> blocks)
    {
        if (blocks.Count == 0 || !blocks[0].Lines[0].TrimStart().StartsWith("WEBVTT", StringComparison.Ordinal))
        {
            throw new FormatException("Missing WEBVTT signature.");
        }
    }

    private static IReadOnlyList<Cue> ConvertBlocks(IReadOnlyList<SubtitleBlock> blocks)
    {
        var cues = new List<Cue>();
        for (int i = 1; i < blocks.Count; i++)
        {
            if (ShouldSkip(blocks[i]))
            {
                continue;
            }
            Cue? cue = TryParseCueBlock(blocks[i], cues.Count + 1);
            if (cue is not null)
            {
                cues.Add(cue);
            }
        }
        return cues;
    }

    private static bool ShouldSkip(SubtitleBlock block)
    {
        string header = block.Lines[0].TrimStart();
        foreach (string marker in SkippableBlockHeaders)
        {
            if (header.StartsWith(marker, StringComparison.Ordinal))
            {
                return true;
            }
        }
        return false;
    }

    private static Cue? TryParseCueBlock(SubtitleBlock block, int fallbackIndex)
    {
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
        if (timecodeIndex == 1)
        {
            return block.Lines[0].Trim();
        }
        return fallbackIndex.ToString(CultureInfo.InvariantCulture);
    }
}
