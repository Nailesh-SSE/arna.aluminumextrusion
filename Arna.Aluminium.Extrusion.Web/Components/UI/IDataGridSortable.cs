namespace Arna.Aluminium.Extrusion.Web.Components.UI;

public interface IDataGridSortable
{
    string? CurrentSortColumn { get; }
    bool IsSortAscending { get; }
    void SortBy(string propertyName);
}

public class DataGridRowContext<TItem>
{
    public TItem Item { get; }
    public int Index { get; }

    public DataGridRowContext(TItem item, int index)
    {
        Item = item;
        Index = index;
    }
}
