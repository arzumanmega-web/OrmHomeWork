using System;
using System.Collections.Generic;

namespace OrmHomeWork.Models;

public partial class Pilot
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string Surname { get; set; } = null!;

    public int? FlyingHour { get; set; }

    public virtual ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
}
