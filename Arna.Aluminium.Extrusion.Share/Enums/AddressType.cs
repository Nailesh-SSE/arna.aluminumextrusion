namespace Arna.Aluminium.Extrusion.Share.Enums;

public enum AddressType
{
    Shipping = 1,
    Billing = 2,
    Warehouse = 3,
    Plant = 4,
    Factory = 5,
    Site = 6,
    Office = 7,
    Other = 8
}

public static class AddressTypeExtensions
{
    public static string GetDisplayName(this AddressType type) => type switch
    {
        AddressType.Shipping => "Shipping",
        AddressType.Billing => "Billing",
        AddressType.Warehouse => "Warehouse",
        AddressType.Plant => "Plant",
        AddressType.Factory => "Factory",
        AddressType.Site => "Site",
        AddressType.Office => "Office",
        AddressType.Other => "Other",
        _ => type.ToString()
    };
}
