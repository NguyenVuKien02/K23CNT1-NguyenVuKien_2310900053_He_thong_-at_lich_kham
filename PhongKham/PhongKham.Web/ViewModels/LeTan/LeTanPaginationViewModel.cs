namespace PhongKham.Web.ViewModels.LeTan;

public class LeTanPaginationViewModel
{
    public int PageIndex { get; set; }

    public int TotalPages { get; set; }

    public int TotalCount { get; set; }

    public int StartItem { get; set; }

    public int EndItem { get; set; }

    public bool HasPreviousPage => PageIndex > 1;

    public bool HasNextPage => PageIndex < TotalPages;

    public string ItemLabel { get; set; } = "mục";

    public string Controller { get; set; } = string.Empty;

    public string Action { get; set; } = "Index";

    public IDictionary<string, string?> RouteValues { get; set; } = new Dictionary<string, string?>();
}
