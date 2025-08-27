namespace Jahesh.SmartWallet.Domain.Common;

public readonly struct PaginationRequestModel
{
    public PaginationRequestModel(uint? pageIndex = 0, uint? pageSize = 10)
    {
        PageIndex = pageIndex!.Value;
        PageSize = pageSize!.Value;
    }

    public static PaginationRequestModel Create(uint? pageIndex, uint? pageSize)
    {
        return new PaginationRequestModel(pageIndex, pageSize);
    }

    public uint PageIndex { get; } = 0;
    public uint PageSize { get; } = 10;
}