namespace DayList.Core;

public static class DayTaskCategory
{
    public const string UncategorizedKey = "";
    public const string UncategorizedLabel = "未分类";
    public const string NewCategorySentinel = "＋ 新建分类…";

    public static bool IsUncategorized(string? category)
    {
        var trimmed = (category ?? "").Trim();
        return trimmed.Length == 0
            || string.Equals(trimmed, UncategorizedLabel, StringComparison.Ordinal);
    }

    public static string Normalize(string? category)
    {
        var trimmed = (category ?? "").Trim();
        return IsUncategorized(trimmed) ? UncategorizedKey : trimmed;
    }

    public static string Display(string? category) =>
        IsUncategorized(category) ? UncategorizedLabel : category!.Trim();
}

public sealed class DayTask
{
    public const int IndentStepSpaces = 2;

    public bool IsDone { get; set; }

    public string Text { get; set; } = "";

    public string Category { get; set; } = DayTaskCategory.UncategorizedKey;

    public string Indent { get; set; } = "";

    public char Bullet { get; set; } = '-';

    public char DoneMark { get; set; } = 'x';

    /// <summary>Trailing <c>^dl-xxxxxxxx</c> from 「带入今日」. Empty when the line has none.</summary>
    public string CarryId { get; set; } = "";

    public string? RawLine { get; set; }

    public List<TaskAttachment> Attachments { get; set; } = new();

    public int OriginIndex { get; set; } = -1;

    public int IndentLevel => MeasureIndent(Indent);

    public static int MeasureIndent(string? indent)
    {
        if (string.IsNullOrEmpty(indent))
            return 0;

        var spaces = 0;
        foreach (var ch in indent)
        {
            if (ch == '\t')
                spaces += IndentStepSpaces;
            else if (ch == ' ')
                spaces++;
        }

        return spaces / IndentStepSpaces;
    }

    public static string IndentForLevel(int level)
    {
        if (level <= 0)
            return "";
        return new string(' ', level * IndentStepSpaces);
    }

    public void IndentIn() => Indent = IndentForLevel(IndentLevel + 1);

    public void IndentOut() => Indent = IndentForLevel(Math.Max(0, IndentLevel - 1));

    public static bool TryParseLine(string line, out DayTask task)
    {
        ArgumentNullException.ThrowIfNull(line);
        task = null!;
        var indent = 0;
        while (indent < line.Length && line[indent] is ' ' or '\t')
            indent++;
        if (indent >= line.Length || line[indent] is not ('-' or '*' or '+'))
            return false;

        var bracket = indent + 1;
        while (bracket < line.Length && line[bracket] is ' ' or '\t')
            bracket++;
        if (bracket == indent + 1 || line.Length - bracket < 3 || line[bracket] != '[' || line[bracket + 2] != ']')
            return false;
        var mark = line[bracket + 1];
        if (mark is not (' ' or 'x' or 'X'))
            return false;

        var start = bracket + 3;
        if (start < line.Length && line[start] is ' ' or '\t')
            start++;
        var end = line.IndexOf('\n', start);
        if (end >= 0 && end != line.Length - 1)
            return false;
        var body = end < 0 ? line[start..] : line[start..end];
        var (withoutMarker, carryId) = CarryMarker.Split(body);
        var (text, attachments) = TaskAttachmentSyntax.Split(withoutMarker);
        task = new DayTask
        {
            Indent = line[..indent],
            Bullet = line[indent],
            IsDone = mark is 'x' or 'X',
            DoneMark = mark == 'X' ? 'X' : 'x',
            Text = text,
            CarryId = carryId,
            Attachments = attachments,
            RawLine = line
        };
        return true;
    }

    public DayTask Copy() => new()
    {
        IsDone = IsDone,
        Text = Text,
        Category = Category,
        Indent = Indent,
        Bullet = Bullet,
        DoneMark = DoneMark,
        CarryId = CarryId,
        RawLine = RawLine,
        OriginIndex = OriginIndex,
        Attachments = Attachments.Select(item => item.Copy()).ToList()
    };

    public string ToMarkdown()
    {
        if (RawLine is not null
            && TryParseLine(RawLine, out var parsed)
            && parsed.IsDone == IsDone
            && parsed.Text == Text
            && parsed.Indent == Indent
            && parsed.Bullet == Bullet
            && string.Equals(parsed.CarryId, CarryMarker.Normalize(CarryId), StringComparison.Ordinal)
            && TaskAttachment.SameSequence(parsed.Attachments, Attachments))
        {
            return RawLine;
        }

        var mark = !IsDone ? " " : DoneMark == 'X' ? "X" : "x";
        var body = CarryMarker.Append(TaskAttachmentSyntax.Compose(Text, Attachments), CarryId);
        return $"{Indent}{Bullet} [{mark}] {body}";
    }

    public static bool SameList(IReadOnlyList<DayTask> left, IReadOnlyList<DayTask> right)
    {
        if (left.Count != right.Count)
            return false;

        for (var i = 0; i < left.Count; i++)
        {
            if (left[i].IsDone != right[i].IsDone
                || left[i].Bullet != right[i].Bullet
                || !string.Equals(left[i].Text, right[i].Text, StringComparison.Ordinal)
                || !string.Equals(
                    CarryMarker.Normalize(left[i].CarryId),
                    CarryMarker.Normalize(right[i].CarryId),
                    StringComparison.Ordinal)
                || !string.Equals(left[i].Indent, right[i].Indent, StringComparison.Ordinal)
                || !string.Equals(
                    DayTaskCategory.Normalize(left[i].Category),
                    DayTaskCategory.Normalize(right[i].Category),
                    StringComparison.Ordinal)
                || !TaskAttachment.SameSequence(left[i].Attachments, right[i].Attachments))
            {
                return false;
            }
        }

        return true;
    }
}
