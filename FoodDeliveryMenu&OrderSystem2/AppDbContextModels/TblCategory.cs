using System;
using System.Collections.Generic;

namespace FoodDeliveryMenu_OrderSystem2.AppDbContextModels;

public partial class TblCategory
{
    public int CategoryId { get; set; }

    public string CategoryName { get; set; } = null!;

    public string ImageUrl { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public virtual ICollection<TblMenuItem> TblMenuItems { get; set; } = new List<TblMenuItem>();
}
