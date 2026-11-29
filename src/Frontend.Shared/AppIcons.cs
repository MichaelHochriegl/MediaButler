namespace Frontend.Shared;

// Icons from Lucide: https://lucide.dev
// Adapted to SVG fragments for MudBlazor.
public static class AppIcons
{
    private const string Start = """
        <g fill="none" stroke="currentColor" stroke-width="2"
           stroke-linecap="round" stroke-linejoin="round">
        """;

    private const string End = "</g>";

    // Navigation and media

    // Lucide: layout-dashboard
    public const string Overview = Start + """
        <rect width="7" height="9" x="3" y="3" rx="1" />
        <rect width="7" height="5" x="14" y="3" rx="1" />
        <rect width="7" height="9" x="14" y="12" rx="1" />
        <rect width="7" height="5" x="3" y="16" rx="1" />
        """ + End;

    // Lucide: library-big
    public const string Libraries = Start + """
        <rect width="8" height="18" x="3" y="3" rx="1" />
        <path d="M7 3v18" />
        <path d="M20.4 18.9c.2.5-.1 1.1-.6 1.3l-1.9.7c-.5.2-1.1-.1-1.3-.6L11.1 5.1c-.2-.5.1-1.1.6-1.3l1.9-.7c.5-.2 1.1.1 1.3.6Z" />
        """ + End;

    // Lucide: clapperboard
    public const string Movies = Start + """
        <path d="m12.296 3.464 3.02 3.956" />
        <path d="M20.2 6 3 11l-.9-2.4c-.3-1.1.3-2.2 1.3-2.5l13.5-4c1.1-.3 2.2.3 2.5 1.3z" />
        <path d="M3 11h18v8a2 2 0 0 1-2 2H5a2 2 0 0 1-2-2z" />
        <path d="m6.18 5.276 3.1 3.899" />
        """ + End;

    // Lucide: tv
    public const string TvShows = Start + """
        <path d="m17 2-5 5-5-5" />
        <rect width="20" height="15" x="2" y="7" rx="2" />
        """ + End;

    // Lucide: hard-drive
    public const string Storage = Start + """
        <path d="M10 16h.01" />
        <path d="M2.212 11.577a2 2 0 0 0-.212.896V18a2 2 0 0 0 2 2h16a2 2 0 0 0 2-2v-5.527a2 2 0 0 0-.212-.896L18.55 5.11A2 2 0 0 0 16.76 4H7.24a2 2 0 0 0-1.79 1.11z" />
        <path d="M21.946 12.013H2.054" />
        <path d="M6 16h.01" />
        """ + End;

    // Lucide: folder-search
    public const string Scans = Start + """
        <path d="M10.7 20H4a2 2 0 0 1-2-2V5a2 2 0 0 1 2-2h3.9a2 2 0 0 1 1.69.9l.81 1.2a2 2 0 0 0 1.67.9H20a2 2 0 0 1 2 2v4.1" />
        <path d="m21 21-1.9-1.9" />
        <circle cx="17" cy="17" r="3" />
        """ + End;

    public const string ScanLibrary = Scans;

    // Lucide: settings
    public const string Settings = Start + """
        <path d="M9.671 4.136a2.34 2.34 0 0 1 4.659 0 2.34 2.34 0 0 0 3.319 1.915 2.34 2.34 0 0 1 2.33 4.033 2.34 2.34 0 0 0 0 3.831 2.34 2.34 0 0 1-2.33 4.033 2.34 2.34 0 0 0-3.319 1.915 2.34 2.34 0 0 1-4.659 0 2.34 2.34 0 0 0-3.32-1.915 2.34 2.34 0 0 1-2.33-4.033 2.34 2.34 0 0 0 0-3.831A2.34 2.34 0 0 1 6.35 6.051a2.34 2.34 0 0 0 3.319-1.915" />
        <circle cx="12" cy="12" r="3" />
        """ + End;

    // Folder picker

    // Lucide: folder-open
    public const string BrowseFolder = Start + """
        <path d="m6 14 1.5-2.9A2 2 0 0 1 9.24 10H20a2 2 0 0 1 1.94 2.5l-1.54 6a2 2 0 0 1-1.95 1.5H4a2 2 0 0 1-2-2V5a2 2 0 0 1 2-2h3.9a2 2 0 0 1 1.69.9l.81 1.2a2 2 0 0 0 1.67.9H18a2 2 0 0 1 2 2v2" />
        """ + End;

    // Lucide: folder
    public const string Folder = Start + """
        <path d="M20 20a2 2 0 0 0 2-2V8a2 2 0 0 0-2-2h-7.9a2 2 0 0 1-1.69-.9L9.6 3.9A2 2 0 0 0 7.93 3H4a2 2 0 0 0-2 2v13a2 2 0 0 0 2 2Z" />
        """ + End;

    // Lucide: chevron-right
    public const string EnterFolder = Start + """
        <path d="m9 18 6-6-6-6" />
        """ + End;

    // Lucide: arrow-up
    public const string ParentFolder = Start + """
        <path d="m5 12 7-7 7 7" />
        <path d="M12 19V5" />
        """ + End;

    public const string SelectFolder = Confirm;
    public const string RemovePath = Close;

    // Shared actions

    // Lucide: plus
    public const string Add = Start + """
        <path d="M5 12h14" />
        <path d="M12 5v14" />
        """ + End;

    public const string CreateLibrary = Add;

    // Lucide: check
    public const string Confirm = Start + """
        <path d="M20 6 9 17l-5-5" />
        """ + End;

    // Lucide: x
    public const string Close = Start + """
        <path d="M18 6 6 18" />
        <path d="m6 6 12 12" />
        """ + End;

    // Lucide: refresh-cw
    public const string Refresh = Start + """
        <path d="M3 12a9 9 0 0 1 9-9 9.75 9.75 0 0 1 6.74 2.74L21 8" />
        <path d="M21 3v5h-5" />
        <path d="M21 12a9 9 0 0 1-9 9 9.75 9.75 0 0 1-6.74-2.74L3 16" />
        <path d="M8 16H3v5" />
        """ + End;

    // Lucide: search
    public const string Search = Start + """
        <path d="m21 21-4.34-4.34" />
        <circle cx="11" cy="11" r="8" />
        """ + End;

    // Lucide: list-filter
    public const string Filter = Start + """
        <path d="M2 5h20" />
        <path d="M6 12h12" />
        <path d="M9 19h6" />
        """ + End;

    // Lucide: pencil
    public const string Edit = Start + """
        <path d="M21.174 6.812a1 1 0 0 0-3.986-3.987L3.842 16.174a2 2 0 0 0-.5.83l-1.321 4.352a.5.5 0 0 0 .623.622l4.353-1.32a2 2 0 0 0 .83-.497z" />
        <path d="m15 5 4 4" />
        """ + End;

    // Lucide: trash
    public const string Delete = Start + """
        <path d="M10 11v6" />
        <path d="M14 11v6" />
        <path d="M19 6v14a2 2 0 0 1-2 2H7a2 2 0 0 1-2-2V6" />
        <path d="M3 6h18" />
        <path d="M8 6V4a2 2 0 0 1 2-2h4a2 2 0 0 1 2 2v2" />
        """ + End;

    // Lucide: ellipsis-vertical
    public const string MoreActions = Start + """
        <circle cx="12" cy="12" r="1" />
        <circle cx="12" cy="5" r="1" />
        <circle cx="12" cy="19" r="1" />
        """ + End;

    // States

    // Lucide: circle-check
    public const string Success = Start + """
        <circle cx="12" cy="12" r="10" />
        <path d="m16 9-5.5 5.5L8 12" />
        """ + End;

    // Lucide: triangle-alert
    public const string Warning = Start + """
        <path d="m21.73 18-8-14a2 2 0 0 0-3.48 0l-8 14A2 2 0 0 0 4 21h16a2 2 0 0 0 1.73-3" />
        <path d="M12 9v4" />
        <path d="M12 17h.01" />
        """ + End;

    // Lucide: circle-alert
    public const string Error = Start + """
        <circle cx="12" cy="12" r="10" />
        <line x1="12" x2="12" y1="8" y2="12" />
        <line x1="12" x2="12.01" y1="16" y2="16" />
        """ + End;

    // Lucide: clock
    public const string Queued = Start + """
        <circle cx="12" cy="12" r="10" />
        <path d="M12 6v6l4 2" />
        """ + End;

    // Lucide: square
    public const string StopScan = Start + """
        <rect width="18" height="18" x="3" y="3" rx="2" />
        """ + End;
}