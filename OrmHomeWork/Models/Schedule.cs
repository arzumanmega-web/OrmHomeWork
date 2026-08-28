using System;
using System.Collections.Generic;

namespace OrmHomeWork.Models;

public partial class Schedule
{
    public int Id { get; set; }

    public DateTime FlyTime { get; set; }

    public virtual ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
}
