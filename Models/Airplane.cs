using System;
using System.Collections.Generic;

namespace ConsoleApp25.Models;

public partial class Airplane
{
    public int Id { get; set; }

    public string ModelName { get; set; } = null!;

    public int Capacity { get; set; }

    public virtual ICollection<Schedule> Schedules { get; set; } = new List<Schedule>();
}
