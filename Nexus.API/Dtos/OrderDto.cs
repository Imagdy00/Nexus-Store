namespace Nexus.API.Dtos;

public class OrderDto
{
    public string BasketId { get; set; } = null!;
    public int DeliveryMethodId { get; set; }
    public AddressDto ShipToAddress { get; set; } = null!; // هنستخدم الـ AddressDto اللي عملناه قبل كدة
}