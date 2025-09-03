namespace NorthWind.Sales.Entities.Dtos.CreateOrder;

// Primary constructors c# 12
public class CreateOrderDetailDto(int productId, decimal unitPrice, short quantiy)
{
    public int ProductId => productId; //utilice solo la prop de lectura
    public decimal UnitPrice => unitPrice;
    public short Quantity => quantiy;
}
