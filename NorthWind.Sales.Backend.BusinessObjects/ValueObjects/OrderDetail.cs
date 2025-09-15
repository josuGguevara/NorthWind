namespace NorthWind.Sales.Backend.BusinessObjects.ValueObjects;

/// <summary>
/// LOS VALUE OBJECTS: TIENES 2 CARACTERISTICAS PRINCIPALES
/// - NO TIENEN IDENTIDAD
/// - SON INMUTABLES (READONLY)
/// </summary>
/// <param name="productId"></param>
/// <param name="unitPrice"></param>
/// <param name="quantity"></param>
public class OrderDetail(int productId, decimal unitPrice, short quantity)
{
    //public int ProductId { get; } = productId;
    public int ProductId => productId; //al a la propiedad ProdcuctId asignale el valor del parametro productId
    public decimal UnitPrice => unitPrice;
    public short Quantity => quantity;
}
