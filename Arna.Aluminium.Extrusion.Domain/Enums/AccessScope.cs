namespace Arna.Aluminium.Extrusion.Domain.Enums;

public enum AccessScope
{
    Branch = 1,    // User can access and see all plants of the branch
    Plant = 2,      // User access is restricted to specific selected plant(s)
    Company = 3  // User can access all branches and plants under their Company
}
