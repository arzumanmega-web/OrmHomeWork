using System;
using System.Collections.Generic;

namespace OrmHomeWork.Models;

public partial class Ticket
{
    public int Id { get; set; }

    public int? CityId { get; set; }

    public int? AirplaneId { get; set; }

    public int? PilotId { get; set; }

    public int? ScheduleId { get; set; }

    public virtual Airplane? Airplane { get; set; }

    public virtual City? City { get; set; }

    public virtual Pilot? Pilot { get; set; }

    public virtual ICollection<Purchase> Purchases { get; set; } = new List<Purchase>();

    public virtual Schedule? Schedule { get; set; }
}
