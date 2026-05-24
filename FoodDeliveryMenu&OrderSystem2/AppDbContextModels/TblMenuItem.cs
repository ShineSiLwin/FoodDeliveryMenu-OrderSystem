using System;
using System.Collections.Generic;

namespace FoodDeliveryMenu_OrderSystem2.AppDbContextModels;

public partial class TblMenuItem
{
    public int MenuId { get; set; }

    public int? CategoryId { get; set; }

    public string? Name { get; set; }

    public string? Description { get; set; }

    public decimal? Price { get; set; }

    public string? ImageUrl { get; set; }

    public bool? IsAvailable { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual TblCategory? Category { get; set; }

    public virtual ICollection<TblOrderItem> TblOrderItems { get; set; } = new List<TblOrderItem>();
}
