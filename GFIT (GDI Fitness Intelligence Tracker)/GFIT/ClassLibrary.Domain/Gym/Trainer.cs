using ClassLibrary.Domain.Administration;
using ClassLibrary.Domain.Utility;
using System;
using System.Collections.Generic;

namespace ClassLibrary.Domain.Gym;

public partial class Trainer
{
    public int Ci { get; set; }

    public Guid Id { get; set; }

    public Guid UserId { get; set; }

    public Guid LocationId { get; set; }

    public DateTime CreatedOnUtc { get; set; }

    public DateTime ChangedOnUtc { get; set; }

    public DateTime? ArchivedOnUtc { get; set; }

    public string? Udf1 { get; set; }

    public string? Udf2 { get; set; }

    public string? Udf3 { get; set; }

    public virtual LocationMaster Location { get; set; } = null!;

    public virtual ICollection<Member> Members { get; set; } = new List<Member>();

    public virtual User User { get; set; } = null!;
}
