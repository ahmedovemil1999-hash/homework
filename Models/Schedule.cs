using System;
using System.Collections.Generic;

namespace ConsoleApp25.Models;

public partial class Schedule
{
    public int Id { get; set; }

    public int? ToCityId { get; set; }

    public int? PlaneId { get; set; }

    public int? PilotId { get; set; }

    public DateTime? FlightTime { get; set; }

    public decimal? Price { get; set; }

    public virtual Pilot? Pilot { get; set; }

    public virtual Airplane? Plane { get; set; }

    public virtual ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();

    public virtual City? ToCity { get; set; }
}
