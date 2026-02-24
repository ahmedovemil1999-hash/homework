using System;
using System.Collections.Generic;

namespace ConsoleApp25.Models;

public partial class Ticket
{
    public int Id { get; set; }

    public int? ScheduleId { get; set; }

    public string? PassengerName { get; set; }

    public string? Type { get; set; }

    public decimal? FinalPrice { get; set; }

    public virtual Schedule? Schedule { get; set; }
}
