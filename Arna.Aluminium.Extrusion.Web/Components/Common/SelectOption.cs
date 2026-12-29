namespace Arna.Aluminium.Extrusion.Web.Components.Common;

public class SelectOption<TValue>
{
    public TValue Value { get; set; } = default!;
    public string Text { get; set; } = string.Empty;
    public string? SubText { get; set; }
    public string? Icon { get; set; }
    public string? Group { get; set; }
    public bool Disabled { get; set; }

    public SelectOption() { }

    public SelectOption(TValue value, string text, string? subText = null, string? icon = null, string? group = null, bool disabled = false)
    {
        Value = value;
        Text = text;
        SubText = subText;
        Icon = icon;
        Group = group;
        Disabled = disabled;
    }
}
