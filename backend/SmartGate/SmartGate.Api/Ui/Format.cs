namespace SmartGate.Api.Ui;

public static class Format
{
    public static string Date(DateTime utc) => utc.ToLocalTime().ToString("dd.MM.yyyy");

    public static string DateTimeText(DateTime? utc) => utc is { } v ? v.ToLocalTime().ToString("dd.MM.yyyy HH:mm") : "";

    public static string DateTimeSeconds(DateTime utc) => utc.ToLocalTime().ToString("dd.MM.yyyy HH:mm:ss");

    public static string Time(DateTime utc) => utc.ToLocalTime().ToString("HH:mm:ss");

    public static string Percent(double? fraction) => fraction is { } v ? $"{v * 100:0.#}%" : "—";

    public static string Percent(int part, int total) => total == 0 ? "—" : Percent((double)part / total);

    public static string Period(DateTime? from, DateTime? until) => (from, until) switch
    {
        (null, null) => "Безстроково",
        ({ } f, null) => $"з {Date(f)}",
        (null, { } u) => $"до {Date(u)}",
        ({ } f, { } u) => $"{Date(f)} – {Date(u)}",
    };
}
