using System;
using System.Collections.Generic;

namespace SubtitleQc.Core.Parsing;

/// <summary>
/// Splits raw subtitle text into blank-line-delimited blocks, the shared
/// surface form used by both SRT and WebVTT. Centralising this avoids
/// duplicating fragile newline handling inside each parser.
/// </summary>
internal static class BlockSplitter
{
    private static readonly string[] LineSeparators = { "\r\n", "\n", "\r" };

    public static IReadOnlyList<SubtitleBlock> Split(string content)
    {
        ArgumentNullException.ThrowIfNull(content);
        string[] lines = content.Split(LineSeparators, StringSplitOptions.None);
        return GroupBlocks(lines);
    }

    private static IReadOnlyList<SubtitleBlock> GroupBlocks(string[] lines)
    {
        var blocks = new List<SubtitleBlock>();
        var current = new List<string>();
        foreach (string line in lines)
        {
            if (string.IsNullOrWhiteSpace(line))
            {
                FlushBlock(current, blocks);
                continue;
            }
            current.Add(line);
        }
        FlushBlock(current, blocks);
        return blocks;
    }

    private static void FlushBlock(List<string> current, List<SubtitleBlock> blocks)
    {
        if (current.Count == 0)
        {
            return;
        }
        blocks.Add(new SubtitleBlock(current.ToArray()));
        current.Clear();
    }
}
