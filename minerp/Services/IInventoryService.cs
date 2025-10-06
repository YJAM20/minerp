using MiniERP.DTO;

namespace MiniERP.Services;

public interface IInventoryService
{
    Task<PagedResult<ProductReadDto>> ListProductsAsync(int page, int pageSize, CancellationToken ct);
    Task<ProductReadDto> GetProductAsync(Guid id, CancellationToken ct);
    Task<ProductReadDto> CreateProductAsync(ProductCreateDto dto, CancellationToken ct);
    Task<ProductReadDto> UpdateProductAsync(Guid id, ProductUpdateDto dto, CancellationToken ct);
    Task DeleteProductAsync(Guid id, byte[] rowVersion, CancellationToken ct);
}
