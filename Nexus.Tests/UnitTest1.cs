using Nexus.Domain.Entities.OrderAggregate; // ?? ???? ???? Order ? Address
using System.Net;
using Xunit;

namespace Nexus.Tests;

public class UnitTest1
{
    [Fact]
    public void GetTotal_ShouldReturnSubtotalPlusShipping()
    {
        // Arrange
        var deliveryMethod = new DeliveryMethod { Price = 50.00m };
        var subtotal = 100.00m;

        // ??????? ????? (buyerEmail, address, deliveryMethod, items, subtotal)
        var order = new Order("test@nexus.com", new Address(), deliveryMethod, new List<OrderItem>(), subtotal);

        // Act
        var total = order.GetTotal();

        // Assert
        Assert.Equal(150.00m, total);
    }
}