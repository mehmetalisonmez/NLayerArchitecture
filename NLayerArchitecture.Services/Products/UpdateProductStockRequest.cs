namespace NLayerArchitecture.Services.Products;
public record UpdateProductStockRequest(
	int ProductId,
	int Quantity);

