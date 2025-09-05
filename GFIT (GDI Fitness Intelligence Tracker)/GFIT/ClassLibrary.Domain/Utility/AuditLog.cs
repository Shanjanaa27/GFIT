using System;
using System.Collections.Generic;

namespace ClassLibrary.Domain.Utility;

public partial class AuditLog
{
    public int Ci { get; set; }

    public Guid Id { get; set; }

    public string Action { get; set; } = null!;

    public string Entity { get; set; } = null!;

    public string Data { get; set; } = null!;

    public Guid EntityKey { get; set; }

    public DateTime CreatedOnUtc { get; set; }
}
