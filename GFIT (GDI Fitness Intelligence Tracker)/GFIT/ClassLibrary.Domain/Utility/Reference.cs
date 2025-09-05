using System;
using System.Collections.Generic;

namespace ClassLibrary.Domain.Utility;

public partial class Reference
{
    public int Ci { get; set; }

    public Guid Id { get; set; }

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public DateTime? ArchivedOnUtc { get; set; }

    public DateTime CreatedOnUtc { get; set; }

    public DateTime ChangedOnUtc { get; set; }

    public virtual ICollection<ReferenceItem> ReferenceItems { get; set; } = new List<ReferenceItem>();
}
