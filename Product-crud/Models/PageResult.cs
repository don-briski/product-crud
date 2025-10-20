using System;

namespace Product_crud.Models;

public class PageResult<T>
{
    public IEnumerable<T> Data { get; set; } = Enumerable.Empty<T>();
    public int PageNumebr { get; set; }
    public int PageSize { get; set; }
    public int TotalRecords { get; set; }
    public int TotalPages { get; set; }
    public bool HasPrevious => PageNumebr > 1;
    public bool HasNext => PageNumebr < TotalPages;


}
