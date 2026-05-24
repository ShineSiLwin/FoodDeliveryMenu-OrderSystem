using System;
using System.Collections.Generic;

namespace FoodDeliveryMenu_OrderSystem2.AppDbContextModels;

public partial class TblOrder
{
    public int OrderId { get; set; }

    public int UserId { get; set; }

    public decimal TotalPrice { get; set; }

    public string DeliveryAddress { get; set; } = null!;

    public DateTime? CreatedAt { get; set; }

    public virtual ICollection<TblOrderItem> TblOrderItems { get; set; } = new List<TblOrderItem>();

    public virtual TblUser User { get; set; } = null!;
}
