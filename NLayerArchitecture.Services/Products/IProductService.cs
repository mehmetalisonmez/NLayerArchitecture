namespace NLayerArchitecture.Services.Products;
public interface IProductService
{
	Task<ServiceResult<List<ProductDto>>> GetTopPriceProductAsync(int count);
	Task<ServiceResult<ProductDto>> GetByIdAsync(int id);
	Task<ServiceResult<List<ProductDto>>> GetAllListAsync();
	Task<ServiceResult<List<ProductDto>>> GetPagedAllListAsync(int pageNumber, int pageSize);
	Task<ServiceResult<CreateProductResponse>> CreateAsync(CreateProductRequest request);
	Task<ServiceResult> UpdateAsync(UpdateProductRequest request);
	Task<ServiceResult> UpdateStockAsync(UpdateProductStockRequest request);
	Task<ServiceResult> DeleteAsync(int id);
}
