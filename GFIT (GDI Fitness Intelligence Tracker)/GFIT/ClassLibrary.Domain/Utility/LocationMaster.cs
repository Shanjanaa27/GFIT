using ClassLibrary.Domain.Gym;
using System;
using System.Collections.Generic;

namespace ClassLibrary.Domain.Utility;

public partial class LocationMaster
{
    public Guid Id { get; set; }

    public int Ci { get; set; }

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public string? Address1 { get; set; }

    public string? Address2 { get; set; }

    public string? City { get; set; }

    public string? State { get; set; }

    public string? Zip { get; set; }

    public DateTime? ArchivedOnUtc { get; set; }

    public DateTime CreatedOnUtc { get; set; }

    public DateTime ChangedOnUtc { get; set; }

    public string? Udf1 { get; set; }

    public string? Udf2 { get; set; }

    public string? Udf3 { get; set; }

    public virtual ICollection<PackageMaster> PackageMasters { get; set; } = new List<PackageMaster>();

    public virtual ICollection<Trainer> Trainers { get; set; } = new List<Trainer>();
}
