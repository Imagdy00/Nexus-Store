using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



using System.Runtime.Serialization;

namespace Nexus.Domain.Entities.OrderAggregate;

public enum OrderStatus
{
    [EnumMember(Value = "Pending")] Pending,
    [EnumMember(Value = "Payment Received")] PaymentReceived,
    [EnumMember(Value = "Payment Failed")] PaymentFailed,
    [EnumMember(Value = "Shipped")] Shipped 
}