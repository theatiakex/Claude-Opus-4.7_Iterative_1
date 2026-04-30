using System.Collections.Generic;

namespace SubtitleQc.Core.Parsing;

/// <summary>
/// Internal helper struct grouping the raw lines that compose a single
/// cue block within a subtitle file. Keeps block-splitting logic
/// independent of timestamp/text parsing concerns.
/// </summary>
internal readonly struct SubtitleBlock
{
    public IReadOnlyList<string> Lines { get; }

    public SubtitleBlock(IReadOnlyList<string> lines)
    {
        Lines = lines;
    }
}
