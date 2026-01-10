using Alza_TZ.DTOs;
using Alza_TZ.Models;

namespace Alza_TZ.Servises;

public interface IProductServise
{
    Task<List<ProductResponse>> GetAllProductsAsync();
    Task<PagedResult<ProductResponse>> GetAllProductsPaginatedAsync(int pageNumber, int pageSize);
    Task<ProductResponse?> GetProductByIdAsync(int id);
    Task UpdateDescriptionAsync(int id, DescriptionUpdateRequest desc, CancellationToken cancellationToken);
}