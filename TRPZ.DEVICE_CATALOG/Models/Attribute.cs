using System;
using System.Collections.Generic;

namespace TRPZ.DEVICE_CATALOG.Models;

public partial class Attribute
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<ValueAttribute> ValueAttributes { get; set; } = new List<ValueAttribute>();
}
