using System;

namespace Product_crud.Models;

public class ProductFilterParams : PaginationParams
{
    public string? SearchTerm { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    public int? MinStock { get; set; }
    public int? MaxStock { get; set; }
    public string SortByDate { get; set; } = "CreatedAt";
    public string SortOrder { get; set; } = "desc";

}
