using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;

namespace DayList.Core;

/// <summary>
/// One unfinished task from a previous day, already remembered as handled for a calendar day.
/// </summary>
public sealed record CarryOverHandled(DateOnly Date, string Category, string Text)
{
    public static CarryOverHandled From(OverdueTaskItem item) =>
        new(
            item.Date,
            DayTaskCategory.Normalize(item.Category),
            OverdueIdentity.IdentityText(item.Text, item.Attachments));
}

/// <summary>
/// What was already offered or absorbed for one calendar day.
/// A different <see cref="Date"/> means a new day, so the old keys do not suppress a new yesterday.
/// </summary>
public sealed class CarryOverMemory
{
    public DateOnly? Date { get; set; }

    public List<CarryOverHandled> Handled { get; set; } = new();

    public bool Covers(DateOnly today, OverdueTaskItem item)
    {
        if (Date != today)
            return false;

        var key = CarryOverHandled.From(item);
        return Handled.Any(entry => entry == key);
    }

    public bool SameAs(CarryOverMemory other)
    {
        if (Date != other.Date || Handled.Count != other.Handled.Count)
            return false;

        for (var i = 0; i < Handled.Count; i++)
        {
            if (Handled[i] != other.Handled[i])
                return false;
        }

        return true;
    }
}

public readonly record struct TodayTaskRef(
    string Text,
    string Category,
    string AttachmentKey = "",
    string CarryId = "");

/// <summary>A task checked off on a daily note. A later date retires the same task from earlier notes.</summary>
public readonly record struct FinishedTaskRef(
    DateOnly Date,
    string Text,
    string Category,
    string AttachmentKey = "",
    string CarryId = "");

/// <summary>
/// Decides which earlier open tasks are still worth offering on Today.
/// Showing the banner used to rescan every open line, so a successful bring-into-today
/// came back on the next visit. Handled keys and tasks already on today both dismiss it.
/// A line left unchecked in an older note is also finished once the same task is checked on a later day.
/// 「带入今日」 records a carry id so a later check-off still matches after the title changes.
/// Titles that merely look similar stay open.
/// </summary>
public static class CarryOverOffer
{
    public const string AllLabel = "全部";
    public const string YesterdayLabel = "昨天未完成";
    public const string EarlierLabel = "更早未完成";

    /// <summary>
    /// Drops an open line when the same task was checked off on a strictly later day.
    /// A carry id from 「带入今日」 retires the source even if that later line was edited.
    /// Otherwise text and category must match exactly. A line that is only attachments
    /// matches on those file names, because bringing it forward copies the files onto the later day.
    /// The source note stays unchecked; the later check is the completion.
    /// </summary>
    public static IReadOnlyList<OverdueTaskItem> StillUnfinished(
        IReadOnlyList<OverdueTaskItem> open,
        IEnumerable<FinishedTaskRef> finished,
        CarryLinkTable? links = null)
    {
        var doneList = finished as IReadOnlyList<FinishedTaskRef> ?? finished.ToList();
        var latest = new Dictionary<(string Category, string Text), DateOnly>();
        foreach (var done in doneList)
        {
            var text = OverdueIdentity.IdentityText(done.Text, done.AttachmentKey);
            if (text.Length == 0)
                continue;
            var key = (DayTaskCategory.Normalize(done.Category), text);
            if (!latest.TryGetValue(key, out var existing) || done.Date > existing)
                latest[key] = done.Date;
        }

        var retired = LinkedSources(links, doneList.Select(done => (done.CarryId, (DateOnly?)done.Date)));
        var pending = new List<OverdueTaskItem>(open.Count);
        foreach (var item in open)
        {
            var text = OverdueIdentity.IdentityText(item.Text, item.Attachments);
            if (text.Length == 0)
                continue;
            var key = (Category: DayTaskCategory.Normalize(item.Category), Text: text);
            if (latest.TryGetValue(key, out var doneOn) && doneOn > item.Date)
                continue;
            if (retired.Count > 0 && retired[(item.Date, key.Category, text)].Any(link => link.PointsAt(item)))
                continue;
            pending.Add(item);
        }

        return pending;
    }

    private static ILookup<(DateOnly Date, string Category, string Identity), CarryLink> LinkedSources(
        CarryLinkTable? table, IEnumerable<(string Id, DateOnly? FinishedOn)> references)
    {
        IEnumerable<CarryLink> Resolve()
        {
            if (table?.Links is not { Count: > 0 } links)
                yield break;

            var byId = new Dictionary<string, CarryLink>(StringComparer.Ordinal);
            foreach (var link in links)
            {
                if (link is null)
                    continue;
                var id = CarryMarker.Normalize(link.CarryId);
                if (id.Length > 0)
                    byId[id] = link; // The last stored link wins, as in CarryLinkTable.Find.
            }

            foreach (var (id, finishedOn) in references)
            {
                if (byId.TryGetValue(CarryMarker.Normalize(id), out var link)
                    && (finishedOn is null || finishedOn > link.SourceDate))
                    yield return link;
            }
        }

        return Resolve().Distinct().ToLookup(link =>
            (link.SourceDate, DayTaskCategory.Normalize(link.Category), link.SourceIdentity));
    }

    /// <summary>
    /// 「昨天未完成」 only when every row is the previous calendar day.
    /// Older leftovers stay visible, but the title says 「更早未完成」 so it matches the row date.
    /// </summary>
    public static string BannerTitle(DateOnly today, IReadOnlyList<DateOnly> itemDates)
    {
        if (itemDates.Count == 0)
            return YesterdayLabel;

        var label = itemDates.All(date => date.DayNumber == today.DayNumber - 1) ? YesterdayLabel : EarlierLabel;
        return $"{label} {itemDates.Count} 项";
    }

    private sealed class TodayIndex
    {
        private readonly HashSet<(string Category, string Title)> _titles = new();
        private readonly Dictionary<string, HashSet<string>> _attachments = new(StringComparer.Ordinal);

        public TodayIndex(IEnumerable<TodayTaskRef> tasks)
        {
            foreach (var task in tasks)
            {
                var category = DayTaskCategory.Normalize(task.Category);
                var title = CarryMarker.Visible(task.Text);
                if (title.Length > 0)
                    _titles.Add((category, title));
                else if (!string.IsNullOrEmpty(task.AttachmentKey))
                {
                    if (!_attachments.TryGetValue(category, out var files))
                        _attachments[category] = files = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                    files.Add(task.AttachmentKey);
                }
            }
        }

        public bool Contains(OverdueTaskItem item)
        {
            var category = DayTaskCategory.Normalize(item.Category);
            var title = CarryMarker.Visible(item.Text);
            return title.Length > 0
                ? _titles.Contains((category, title))
                : _attachments.TryGetValue(category, out var files) && files.Contains(OverdueIdentity.AttachmentKey(item.Attachments));
        }
    }

    public static IReadOnlyList<OverdueTaskItem> Absorbed(IReadOnlyList<OverdueTaskItem> open, IEnumerable<TodayTaskRef> todayTasks)
    {
        var index = new TodayIndex(todayTasks);
        return open.Where(index.Contains).ToList();
    }

    public static bool AlreadyOnToday(
        OverdueTaskItem item,
        IEnumerable<TodayTaskRef> todayTasks,
        CarryLinkTable? links = null)
    {
        var todayList = todayTasks as IReadOnlyList<TodayTaskRef> ?? todayTasks.ToList();
        if (links is not null)
        {
            foreach (var task in todayList)
            {
                var link = links.Find(task.CarryId);
                if (link is not null && link.PointsAt(item))
                    return true;
            }
        }

        var text = CarryMarker.Visible(item.Text);
        var category = DayTaskCategory.Normalize(item.Category);
        if (text.Length > 0)
        {
            return todayList.Any(task =>
                string.Equals(CarryMarker.Visible(task.Text), text, StringComparison.Ordinal)
                && DayTaskCategory.Normalize(task.Category) == category);
        }

        var attachmentKey = OverdueIdentity.AttachmentKey(item.Attachments);
        if (attachmentKey.Length == 0)
            return false;

        return todayList.Any(task =>
            string.IsNullOrWhiteSpace(CarryMarker.Visible(task.Text))
            && DayTaskCategory.Normalize(task.Category) == category
            && string.Equals(task.AttachmentKey, attachmentKey, StringComparison.OrdinalIgnoreCase));
    }

    public static IReadOnlyList<OverdueTaskItem> Pending(
        IReadOnlyList<OverdueTaskItem> openBeforeToday,
        IEnumerable<TodayTaskRef> todayTasks,
        CarryOverMemory memory,
        DateOnly today,
        CarryLinkTable? links = null)
    {
        var todayList = todayTasks as IReadOnlyList<TodayTaskRef> ?? todayTasks.ToList();
        var onToday = new TodayIndex(todayList);
        var linked = LinkedSources(links, todayList.Select(task => (task.CarryId, (DateOnly?)null)));
        var handled = memory.Date == today ? memory.Handled.ToHashSet() : null;
        var pending = new List<OverdueTaskItem>();

        // 「带入今日」 leaves the source line unchecked, so the same title is open on every
        // day it was copied through. Offer it once — the newest copy — instead of one row per
        // source day, which used to repeat the same line every morning.
        var byOffer = new Dictionary<(string Category, string Text), int>();

        foreach (var item in openBeforeToday)
        {
            var key = CarryOverHandled.From(item);
            if (key.Text.Length == 0 || onToday.Contains(item) || handled?.Contains(key) == true)
                continue;
            if (linked.Count > 0 && linked[(key.Date, key.Category, key.Text)].Any(link => link.PointsAt(item)))
                continue;

            var offer = (key.Category, key.Text);
            if (byOffer.TryGetValue(offer, out var kept))
            {
                if (item.Date > pending[kept].Date)
                    pending[kept] = item;
                continue;
            }

            byOffer[offer] = pending.Count;
            pending.Add(item);
        }

        return pending.OrderBy(item => item.Date).ToList();
    }

    public static CarryOverMemory MarkHandled(
        CarryOverMemory memory,
        DateOnly today,
        IEnumerable<OverdueTaskItem> items)
    {
        var kept = memory.Date == today
            ? memory.Handled.ToList()
            : new List<CarryOverHandled>();

        var seen = kept.ToHashSet();
        foreach (var item in items)
        {
            var key = CarryOverHandled.From(item);
            if (key.Text.Length > 0 && seen.Add(key))
                kept.Add(key);
        }

        return new CarryOverMemory
        {
            Date = today,
            Handled = kept
        };
    }

    public static IReadOnlyList<OverdueTaskItem> Filter(
        IReadOnlyList<OverdueTaskItem> items,
        string? categoryOrAll)
    {
        if (string.IsNullOrWhiteSpace(categoryOrAll)
            || string.Equals(categoryOrAll.Trim(), AllLabel, StringComparison.Ordinal))
        {
            return items.ToList();
        }

        var key = DayTaskCategory.Normalize(categoryOrAll);
        return items.Where(item => DayTaskCategory.Normalize(item.Category) == key).ToList();
    }
}

public static class CarryOverStore
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true
    };

    public static string DefaultPath =>
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "DayList", "carry-over.json");

    public static CarryOverMemory Load() => Load(DefaultPath);

    public static CarryOverMemory Load(string path)
    {
        if (!File.Exists(path))
            return new CarryOverMemory();

        try
        {
            var json = File.ReadAllText(path);
            var memory = JsonSerializer.Deserialize<CarryOverMemory>(json, JsonOptions) ?? new CarryOverMemory();
            memory.Handled ??= new List<CarryOverHandled>();
            return memory;
        }
        catch (JsonException)
        {
            return new CarryOverMemory();
        }
    }

    public static void Save(CarryOverMemory memory) => Save(memory, DefaultPath);

    public static void Save(CarryOverMemory memory, string path)
    {
        var directory = Path.GetDirectoryName(path);
        if (!string.IsNullOrEmpty(directory))
            Directory.CreateDirectory(directory);

        var json = JsonSerializer.Serialize(memory, JsonOptions);
        var temp = path + ".tmp";
        File.WriteAllText(temp, json, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
        File.Move(temp, path, overwrite: true);
    }
}
