namespace SmartGate.Api.Ui;

public record Pager(int Page, int PageSize, int Total, Func<int, string> Url)
{
    public int TotalPages => Math.Max(1, (int)Math.Ceiling(Total / (double)PageSize));
    public int FirstIndex => Total == 0 ? 0 : (Page - 1) * PageSize + 1;
    public int LastIndex => Math.Min(Page * PageSize, Total);

    public IEnumerable<int?> Links()
    {
        var pages = new SortedSet<int> { 1, TotalPages };
        for (var i = Page - 2; i <= Page + 2; i++)
            if (i >= 1 && i <= TotalPages) pages.Add(i);

        var previous = 0;
        foreach (var n in pages)
        {
            if (previous != 0 && n - previous > 1) yield return null;
            yield return n;
            previous = n;
        }
    }
}
