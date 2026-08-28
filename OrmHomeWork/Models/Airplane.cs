using System;
using System.Collections.Generic;

namespace OrmHomeWork.Models;

public partial class Airplane
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
}
