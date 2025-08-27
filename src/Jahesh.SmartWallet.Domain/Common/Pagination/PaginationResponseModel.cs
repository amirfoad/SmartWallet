namespace Jahesh.SmartWallet.Domain.Common;

public readonly struct PaginationResponseModel<T>
{
    public PaginationResponseModel(int pageIndex, int pageSize, long totalCount, List<T> items)
    {
        PageIndex = pageIndex;
        PageSize = pageSize;
        TotalCount = totalCount;
        Items = items;
    }

    public static PaginationResponseModel<T> Create(int pageIndex, int pageSize, long totalCount, List<T> items)
    {
        return new PaginationResponseModel<T>(pageIndex, pageSize, totalCount, items);
    }

    public long TotalCount { get; }
    public int PageIndex { get; } = 0;
    public int PageSize { get; } = 10;
    public List<T> Items { get; } = new List<T>();
}