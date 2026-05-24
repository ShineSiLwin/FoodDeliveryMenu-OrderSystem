using System;
using System.Collections.Generic;

namespace FoodDeliveryMenu_OrderSystem2.AppDbContextModels;

public partial class TblOrderItem
{
    public int OrderItemsId { get; set; }

    public int OrderId { get; set; }

    public int MenuItemId { get; set; }

    public int Quantity { get; set; }

    public decimal Price { get; set; }

    public virtual TblMenuItem MenuItem { get; set; } = null!;

    public virtual TblOrder Order { get; set; } = null!;
}
