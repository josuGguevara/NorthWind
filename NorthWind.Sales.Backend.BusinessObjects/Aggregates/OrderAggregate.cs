namespace NorthWind.Sales.Backend.BusinessObjects.Aggregates;

/// <summary>
/// UN AGREGADO ES UN GRUPO DE OBJETOS DE DOMINIO QUE PUEDEN SER TRATADOS 
/// COMO UNA UNIDAD. POR EJEMPLO: UNA ORDEN CON EL DETALLE.
/// </summary>
public class OrderAggregate : Order
{
    //ENCABEZADO DE LA ORDEN
    //public Order order;


    //UN AUXILIAR PARA EL DETALLE DE LA ORDEN
    readonly List<OrderDetail> OrderDetailsField = [];

    //DETALLE DE LA ORDEN
    public IReadOnlyCollection<OrderDetail> OrderDetails => OrderDetailsField;

    //SI LA ORDEN SE ESPECIFICAN PRODUCTOS CON EL MISMO IDENTIFICADOR DE
    // PRODUCTO, ENTONCES SOLO SE AGREGARA UN PRODUCTO CON ESE IDENTIFICADOR Y LA CANTIDAD
    // REGISTRADA SERÁ LA SUMA DE LAS CANTIDADES DE LOS PRODUCTOS CON ESE MISMO IDENTIFICADOR
    public void AddDetail(int productId, decimal unitPrice, short quantity)
    {
        var ExistingOrderDetail = OrderDetailsField.FirstOrDefault(o => o.ProductId == productId);

        if (ExistingOrderDetail != default)
        {
            quantity += ExistingOrderDetail.Quantity;
            OrderDetailsField.Remove(ExistingOrderDetail);

        }

        OrderDetailsField.Add(new OrderDetail(productId, unitPrice, quantity));
    }

    public static OrderAggregate From(CreateOrderDto orderDto) 
    {
        OrderAggregate OrderAggregate = new OrderAggregate {
            CustomerId = orderDto.CustomerId,
            ShipAddress = orderDto.ShipAddress,
            ShipCity = orderDto.ShipCity,
            ShipCountry = orderDto.ShipCountry,
            ShipPostalCode = orderDto.ShipPostalCode,
        };

        foreach (var item in orderDto.OrderDetails)
        {
            // SI EN LA ORDEN SE ESPECIFICAN PRODUCTOS CON EL MISMO IDENTIFICADOR DE
            // PRODUCTO, ENTONCES SOLO SE AGREGARA UN PRODUCTO CON ESE IDENTIFICADOR Y LA CANTIDAD
            // REGISTRADA SERÁ LA SUMA DE LAS CANTIDADES DE LOS PRODUCTOS CON ESE MISMO IDENTIFICADOR

            OrderAggregate.AddDetail(item.ProductId, item.UnitPrice, item.Quantity);
        }
        return OrderAggregate;
    }
}
