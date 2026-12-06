using Microsoft.AspNetCore.Html;

namespace SmartGate.Api.Ui;

public static class Icons
{
    private static HtmlString Svg(string paths, int size = 18) => new(
        $"<svg class=\"icon\" width=\"{size}\" height=\"{size}\" viewBox=\"0 0 24 24\" fill=\"none\" stroke=\"currentColor\" " +
        $"stroke-width=\"2\" stroke-linecap=\"round\" stroke-linejoin=\"round\" aria-hidden=\"true\">{paths}</svg>");

    public static HtmlString Gate => Svg("<path d=\"M4 21V8\"/><path d=\"M4 10h16a1 1 0 0 1 1 1v2a1 1 0 0 1-1 1H4\"/><path d=\"M8 10l3 4\"/><path d=\"M13 10l3 4\"/><circle cx=\"4\" cy=\"6\" r=\"2\"/>", 22);
    public static HtmlString Scan => Svg("<path d=\"M3 7V5a2 2 0 0 1 2-2h2\"/><path d=\"M17 3h2a2 2 0 0 1 2 2v2\"/><path d=\"M21 17v2a2 2 0 0 1-2 2h-2\"/><path d=\"M7 21H5a2 2 0 0 1-2-2v-2\"/><rect x=\"7\" y=\"9\" width=\"10\" height=\"6\" rx=\"1\"/>");
    public static HtmlString List => Svg("<path d=\"m3 17 2 2 4-4\"/><path d=\"m3 7 2 2 4-4\"/><path d=\"M13 6h8\"/><path d=\"M13 12h8\"/><path d=\"M13 18h8\"/>");
    public static HtmlString History => Svg("<circle cx=\"12\" cy=\"12\" r=\"9\"/><path d=\"M12 7v5l3 2\"/>");
    public static HtmlString Chart => Svg("<path d=\"M3 3v18h18\"/><path d=\"M18 17V9\"/><path d=\"M13 17V5\"/><path d=\"M8 17v-3\"/>");
    public static HtmlString Folder => Svg("<path d=\"M20 20a2 2 0 0 0 2-2V8a2 2 0 0 0-2-2h-7.9a2 2 0 0 1-1.69-.9L9.6 3.9A2 2 0 0 0 7.93 3H4a2 2 0 0 0-2 2v13a2 2 0 0 0 2 2Z\"/>", 28);
    public static HtmlString Upload => Svg("<path d=\"M12 16V4\"/><path d=\"m7 9 5-5 5 5\"/><path d=\"M4 20h16\"/>", 28);
    public static HtmlString Check => Svg("<path d=\"M20 6 9 17l-5-5\"/>", 28);
    public static HtmlString Cross => Svg("<path d=\"M18 6 6 18\"/><path d=\"m6 6 12 12\"/>", 28);
    public static HtmlString Pencil => Svg("<path d=\"M17 3a2.8 2.8 0 1 1 4 4L7.5 20.5 2 22l1.5-5.5Z\"/>", 16);
    public static HtmlString Trash => Svg("<path d=\"M3 6h18\"/><path d=\"M19 6v14a2 2 0 0 1-2 2H7a2 2 0 0 1-2-2V6\"/><path d=\"M8 6V4a2 2 0 0 1 2-2h4a2 2 0 0 1 2 2v2\"/>", 16);
    public static HtmlString Image => Svg("<rect x=\"3\" y=\"3\" width=\"18\" height=\"18\" rx=\"2\"/><circle cx=\"9\" cy=\"9\" r=\"2\"/><path d=\"m21 15-3.1-3.1a2 2 0 0 0-2.8 0L6 21\"/>", 28);
    public static HtmlString Inbox => Svg("<path d=\"M22 12h-6l-2 3h-4l-2-3H2\"/><path d=\"M5.45 5.11 2 12v6a2 2 0 0 0 2 2h16a2 2 0 0 0 2-2v-6l-3.45-6.89A2 2 0 0 0 16.76 4H7.24a2 2 0 0 0-1.79 1.11z\"/>", 28);}
