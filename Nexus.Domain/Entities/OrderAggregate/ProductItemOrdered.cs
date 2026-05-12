using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nexus.Domain.Entities.OrderAggregate;

public class ProductItemOrdered
{
    public ProductItemOrdered() { }
    public ProductItemOrdered(int productId, string productName, string pictureUrl)
    {
        ProductItemId = productId;
        ProductName = productName;
        PictureUrl = pictureUrl;
    }

    public int ProductItemId { get; set; }
    public string ProductName { get; set; } = null!;
    public string PictureUrl { get; set; } = null!;
}