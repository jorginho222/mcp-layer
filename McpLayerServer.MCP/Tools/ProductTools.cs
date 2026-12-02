using McpLayerServer.Application;
using System.ComponentModel;
using ModelContextProtocol.Server;

[McpServerToolType]
internal class ProductTools(GetProductUseCase getProductUseCase, AddProductUseCase addProductUseCase)
{
    [McpServerTool(ReadOnly = true)]
    [Description("Regresa la lista de productos con nombre y precio.")]
    public List<ProductDTO> GetProducts() => getProductUseCase.Execute();

    [McpServerTool(Destructive = false)]
    [Description("Agrega un producto con su nombre y precio, y regresalo con su id generado.")]
    public async Task<ProductDTO> AddProduct(
        [Description("Nombre del producto")] string name,
        [Description("Precio del producto")] decimal price)
    {
        var product = new ProductDTO { Id = Guid.NewGuid(), Name = name, Price = price };
        await addProductUseCase.Execute(product);
        return product;
    }
}
