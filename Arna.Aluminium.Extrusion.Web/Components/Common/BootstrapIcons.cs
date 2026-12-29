namespace Arna.Aluminium.Extrusion.Web.Components.Common;

/// <summary>
/// Centralized repository of Bootstrap Icons for Form Master and navigation menus.
/// </summary>
public static class BootstrapIcons
{
    public record IconItem(string Value, string Label, string Category = "General");

    /// <summary>
    /// Comprehensive collection of Bootstrap icons categorized for easy selection.
    /// </summary>
    public static readonly IReadOnlyList<IconItem> List = new List<IconItem>
    {
        // ── Navigation & Dashboard ──
        new("speedometer2", "Dashboard (Gauge)", "Dashboard"),
        new("speedometer", "Speedometer", "Dashboard"),
        new("grid-fill", "Grid Layout", "Dashboard"),
        new("grid-3x3-gap-fill", "Grid 3x3", "Dashboard"),
        new("layers-fill", "Layers", "Dashboard"),

        // ── Users & Access Management ──
        new("people-fill", "Users Management (People)", "Users & Roles"),
        new("people", "Users Outline", "Users & Roles"),
        new("person-fill", "User (Person)", "Users & Roles"),
        new("person", "Person Outline", "Users & Roles"),
        new("person-gear", "Users in Role", "Users & Roles"),
        new("person-badge-fill", "User Profile / ID Badge", "Users & Roles"),
        new("person-vcard-fill", "Virtual Card / Profile", "Users & Roles"),
        new("person-lock", "User Security", "Users & Roles"),
        new("person-check-fill", "Verified User", "Users & Roles"),

        // ── Roles, Permissions & Security ──
        new("shield-check", "Roles (Shield Check)", "Security"),
        new("shield-fill-check", "Shield Solid Check", "Security"),
        new("shield-lock-fill", "Security (Shield Lock)", "Security"),
        new("shield-shaded", "Shield Shaded", "Security"),
        new("key-fill", "Permissions (Key)", "Security"),
        new("key", "Key Outline", "Security"),
        new("lock-fill", "Lock Key", "Security"),
        new("unlock-fill", "Unlock Access", "Security"),
        new("fingerprint", "Biometric / Auth", "Security"),

        // ── Organization & Branch ──
        new("building", "Branch / Organization", "Organization"),
        new("building-fill", "Building Solid", "Organization"),
        new("buildings", "Multiple Buildings", "Organization"),
        new("bank", "Bank / Enterprise", "Organization"),
        new("geo-alt-fill", "Location / Branch", "Organization"),

        // ── Configuration & Settings ──
        new("sliders", "Configuration (Sliders)", "Settings"),
        new("sliders2", "Advanced Sliders", "Settings"),
        new("gear-fill", "Settings (Gear)", "Settings"),
        new("gear", "Gear Outline", "Settings"),
        new("wrench-adjustable", "Tools / Maintenance", "Settings"),
        new("cpu-fill", "System / Hardware", "Settings"),

        // ── Categories & Tags ──
        new("tags-fill", "Categories (Tags Solid)", "Categories"),
        new("tags", "Tags Outline", "Categories"),
        new("tag-fill", "Single Tag Solid", "Categories"),
        new("bookmark-fill", "Bookmark", "Categories"),

        // ── Forms & Rules ──
        new("ui-checks-grid", "Form Master (UI Checks Grid)", "Forms & Rules"),
        new("ui-checks", "UI Checkboxes", "Forms & Rules"),
        new("list-check", "Business Rules (List Check)", "Forms & Rules"),
        new("card-checklist", "Checklist Card", "Forms & Rules"),
        new("file-earmark-text-fill", "Documents / Forms", "Forms & Rules"),
        new("journal-text", "Journal / Log", "Forms & Rules"),

        // ── QR Codes & Scanning ──
        new("qr-code-scan", "QR Code Scanner", "QR Codes"),
        new("qr-code", "QR Code", "QR Codes"),
        new("upc-scan", "Barcode Scanner", "QR Codes"),
        new("camera-fill", "Camera", "QR Codes"),

        // ── Analytics & Reports ──
        new("bar-chart-fill", "Bar Chart", "Analytics"),
        new("bar-chart-line-fill", "Bar Chart Line", "Analytics"),
        new("graph-up-arrow", "Growth / Trends", "Analytics"),
        new("pie-chart-fill", "Pie Chart", "Analytics"),

        // ── Storage & Data ──
        new("database-fill", "Database Storage", "Data & Cloud"),
        new("database", "Database Outline", "Data & Cloud"),
        new("server", "Server Infrastructure", "Data & Cloud"),
        new("cloud-fill", "Cloud Storage", "Data & Cloud"),
        new("folder-fill", "Folder Container", "Data & Cloud"),

        // ── Notifications & Communications ──
        new("bell-fill", "Notifications", "Communication"),
        new("envelope-fill", "Messages / Mail", "Communication"),
        new("chat-dots-fill", "Chat / Comments", "Communication")
    };

    /// <summary>
    /// Ensures proper CSS class prefix formatting for rendering Bootstrap icons.
    /// </summary>
    public static string FormatClass(string? icon)
    {
        if (string.IsNullOrWhiteSpace(icon))
            return "bi bi-grid-fill";

        string trimmed = icon.Trim();

        if (trimmed.StartsWith("bi ", StringComparison.OrdinalIgnoreCase) ||
            trimmed.StartsWith("fa ", StringComparison.OrdinalIgnoreCase) ||
            trimmed.StartsWith("fas ", StringComparison.OrdinalIgnoreCase) ||
            trimmed.StartsWith("far ", StringComparison.OrdinalIgnoreCase))
        {
            return trimmed;
        }

        if (trimmed.StartsWith("bi-", StringComparison.OrdinalIgnoreCase))
        {
            return $"bi {trimmed}";
        }

        return $"bi bi-{trimmed}";
    }
}
