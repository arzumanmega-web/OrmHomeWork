using System;
using System.Collections.Generic;

namespace OrmHomeWork.Models;

public partial class Purchase
{
    public int Id { get; set; }

    public int? TicketId { get; set; }

    public virtual Ticket? Ticket { get; set; }
}
