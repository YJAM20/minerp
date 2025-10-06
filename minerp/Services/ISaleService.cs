using MiniERP.DTO;

namespace MiniERP.Services;

public interface ISalesService
{
    Task<SaleReadDto> CreateSaleAsync(SaleCreateDto dto, CancellationToken ct);
}
