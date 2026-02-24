using System;
using System.Collections.Generic;

namespace ConsoleApp25.Models;

public partial class Pilot
{
    public int Id { get; set; }

    public string FullName { get; set; } = null!;

    public string LicenseNo { get; set; } = null!;

    public virtual ICollection<Schedule> Schedules { get; set; } = new List<Schedule>();
}
