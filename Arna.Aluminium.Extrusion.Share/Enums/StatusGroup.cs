namespace Arna.Aluminium.Extrusion.Share.Enums;

public enum StatusGroup
{
    DIE = 1,
    MACHINE = 2,
    ROUTE = 3,
    ORDER = 4,
    PRODUCTION = 5,
    QUALITY = 6,
    INVENTORY = 7
}

public static class StatusGroupExtensions
{
    public static string GetDisplayName(this StatusGroup group) => group switch
    {
        StatusGroup.DIE => "Die & Tooling",
        StatusGroup.MACHINE => "Machines & Equipment",
        StatusGroup.ROUTE => "Process Routes",
        StatusGroup.ORDER => "Orders",
        StatusGroup.PRODUCTION => "Production",
        StatusGroup.QUALITY => "Quality Control",
        StatusGroup.INVENTORY => "Inventory & Warehouse",
        _ => group.ToString()
    };
}
