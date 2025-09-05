using ClassLibrary.Domain.Administration;
using ClassLibrary.Domain.Utility;
using System;
using System.Collections.Generic;

namespace ClassLibrary.Domain.Gym;

public partial class Member
{
    public int Ci { get; set; }

    public Guid Id { get; set; }

    public Guid UserId { get; set; }

    public Guid PackageId { get; set; }

    public Guid TrainerId { get; set; }

    public DateTime StartDate { get; set; }

    public DateTime EndDate { get; set; }

    public bool? AutoRenew { get; set; }

    public string? Notes { get; set; }

    public string? HealthCondition { get; set; }

    public DateTime CreatedOnUtc { get; set; }

    public DateTime ChangedOnUtc { get; set; }

    public DateTime? ArchivedOnUtc { get; set; }

    public string? Udf1 { get; set; }

    public string? Udf2 { get; set; }

    public string? Udf3 { get; set; }

    public virtual ICollection<MemberExercise> MemberExercises { get; set; } = new List<MemberExercise>();

    public virtual PackageMaster Package { get; set; } = null!;

    public virtual Trainer Trainer { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
