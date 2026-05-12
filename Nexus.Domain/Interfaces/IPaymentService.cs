using Nexus.Domain.Entities;

namespace Nexus.Domain.Interfaces;

public interface IPaymentService
{
    Task<CustomerBasket?> CreateOrUpdatePaymentIntent(string basketId);
}