namespace Arna.Aluminium.Extrusion.Web.ViewModels.AccessControlViewModel;

public class SidebarMenuModel
{
    public int Id { get; set; }
    public int? ParentId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string FormName { get => Title; set => Title = value; }
    public string Icon { get; set; } = string.Empty;
    public string Route { get; set; } = string.Empty;
    public string RouteUrl { get => Route; set => Route = value; }
    public string FormCode { get; set; } = string.Empty;
    public int Order { get; set; }
    public int DisplayOrder { get => Order; set => Order = value; }
    public bool IsVisible { get; set; } = true;
    public bool ShowInMenu { get => IsVisible; set => IsVisible = value; }
    public bool IsEnabled { get; set; } = true;
    public bool HasChildren => Children != null && Children.Count > 0;
    public List<SidebarMenuModel> Children { get; set; } = new();
    public string? Permission { get; set; }
    public string? Badge { get; set; }
}

public class SidebarGroupModel
{
    public string? Label { get; set; }
    public List<SidebarMenuModel> Items { get; set; } = new();
}
