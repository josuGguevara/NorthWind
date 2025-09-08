namespace NorthWind.Sales.Entities.Dtos.CreateOrder;

#region Primary constructors c# 12
public class CreateOrderDetailDto(int productId, decimal unitPrice, short quantity)
{
    public int ProductId => productId; //utilice solo la prop de lectura
    public decimal UnitPrice => unitPrice;
    public short Quantity => quantity;
}
#endregion

#region c# 2.0
//public class CreateOrderDetailDto 
//{
//    private int _productId;
//    private decimal _unitPrice;
//    private short _quantity;

//    public CreateOrderDetailDto(int productid, decimal unitprice, short quantity) 
//    {
//        _productId = productid;
//        _unitPrice = unitprice;
//        _quantity = quantity;
//    }
//    public int ProductId
//    {
//        get { return ProductId; }
//    }

//    public decimal UnitPrice
//    {
//        get { return UnitPrice; }
//    }
//    public int Quantity
//    {
//        get { return Quantity; }
//    }


//}
#endregion

#region Propiedades automaticas c# 3.0

//public class CreateOrderDetailDto
//{
//    public int ProductId { get; private set; }
//    public decimal UnitPrice { get; private set; }
//    public short Quantity { get; private set; }

//    //ctor -> tab
//    public CreateOrderDetailDto(int productId, decimal unitPrice, short quantity)
//    {
//        ProductId = productId;
//        UnitPrice = unitPrice;
//        Quantity = quantity;
//    }
//}
#endregion
