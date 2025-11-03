namespace NLayerArchitecture.Repositories.Products;
public class Product
{
	public int Id { get; set; } // Bir değer geçmez isem otomatik 0 alır. ancak referans tiplerde durum farklıdır
	public string Name { get; set; } = default!;  // null geçilebilir ama null geçmeyeceğimizi belirtir. Ayrıca EFCore kolon oluştururken null olamaz olarak işaretler bu sayede
	public decimal Price { get; set; }
	public int Stock { get; set; }
}
