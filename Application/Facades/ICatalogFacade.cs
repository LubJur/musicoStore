using Application.DTOs.Catalog;
using Application.Services.Result;

namespace Application.Facades
{
    public interface ICatalogFacade
    {
        Task<ServiceResult<CatalogDto>> GetCatalogIndexAsync(CatalogIndexRequest request);
    }
}
