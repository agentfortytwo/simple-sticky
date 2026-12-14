using System.Globalization;

namespace SimpleSticky;

/// <summary>Minimal DE/EN localization based on the Windows UI language.</summary>
public static class Strings
{
    private static bool De =>
        CultureInfo.CurrentUICulture.TwoLetterISOLanguageName
            .Equals("de", StringComparison.OrdinalIgnoreCase);

    public static string NewSticky => De ? "Neues Sticky" : "New sticky";
    public static string Overview => De ? "Übersicht" : "Overview";
    public static string AllStickies => De ? "Alle Stickies" : "All stickies";
    public static string Search => De ? "Suchen…" : "Search…";
    public static string NoStickies => De
        ? "Noch keine Stickies. Erstelle dein erstes!"
        : "No stickies yet. Create your first one!";
    public static string NoResults => De
        ? "Keine Treffer für diese Suche."
        : "No matches for this search.";
    public static string EmptyNote => De ? "(leer)" : "(empty)";
    public static string Placeholder => De
        ? "Schreib einfach los… Links werden automatisch erkannt."
        : "Just start typing… Links are detected automatically.";
    public static string Hide => De ? "Ausblenden" : "Hide";
    public static string Delete => De ? "Löschen" : "Delete";
    public static string DeleteConfirm => De
        ? "Dieses Sticky endgültig löschen?"
        : "Permanently delete this sticky?";
    public static string AlwaysOnTop => De ? "Immer im Vordergrund" : "Always on top";
    public static string Color => De ? "Farbe" : "Color";
    public static string Exit => De ? "Simple Sticky beenden" : "Quit Simple Sticky";
    public static string Autostart => De
        ? "Automatisch mit Windows starten"
        : "Start automatically with Windows";
    public static string HotkeyLabel => De
        ? "Tastenkombination für neues Sticky:"
        : "Keyboard shortcut for a new sticky:";
    public static string HotkeyHint => De
        ? "Klicke ins Feld und drücke die gewünschte Kombination (mit Strg, Alt oder Win)."
        : "Click the field and press the combination you want (with Ctrl, Alt or Win).";
    public static string HotkeyTaken => De
        ? "Diese Kombination wird bereits von einem anderen Programm verwendet."
        : "This combination is already used by another program.";
    public static string LocalOnly => De
        ? "Alle Stickies bleiben lokal auf diesem PC."
        : "All stickies stay locally on this PC.";
    public static string CtrlClickLink => De
        ? "Strg + Klick öffnet den Link"
        : "Ctrl + click opens the link";
    public static string TrayTip(string hotkey) => De
        ? $"Simple Sticky läuft im Hintergrund. {hotkey} erstellt ein neues Sticky."
        : $"Simple Sticky is running in the background. {hotkey} creates a new sticky.";

    public static string WelcomeText(string hotkey) => De
        ? $"Willkommen bei Simple Sticky!\n\n• {hotkey} erstellt jederzeit ein neues Sticky.\n• Text und Links einfach eintippen – Links erscheinen unten als Schaltfläche.\n• Das X blendet ein Sticky nur aus, gelöscht wird nur über das Menü.\n• Alles bleibt gespeichert, bis du es löschst."
        : $"Welcome to Simple Sticky!\n\n• {hotkey} creates a new sticky anytime.\n• Just type text and links – links appear as buttons below.\n• The X only hides a sticky; deleting happens via the menu.\n• Everything stays saved until you delete it.";

    public static string ColorName(string key) => (key, De) switch
    {
        ("Yellow", true) => "Gelb",
        ("Pink", true) => "Rosa",
        ("Mint", true) => "Mint",
        ("Blue", true) => "Blau",
        ("Lavender", true) => "Lavendel",
        ("Peach", true) => "Pfirsich",
        ("Graphite", true) => "Graphit",
        _ => key
    };
}
