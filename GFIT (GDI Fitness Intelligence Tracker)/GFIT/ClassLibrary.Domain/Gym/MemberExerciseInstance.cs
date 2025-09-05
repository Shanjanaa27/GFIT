using System;
using System.Collections.Generic;

namespace ClassLibrary.Domain.Gym;

public partial class MemberExerciseInstance
{
    public int Ci { get; set; }

    public Guid Id { get; set; }

    public Guid MemberExerciseId { get; set; }

    public DateTime InstanceDate { get; set; }

    public bool Completed { get; set; }

    public string? Feedback { get; set; }

    public string? Notes { get; set; }

    public DateTime CreatedOnUtc { get; set; }

    public DateTime ChangedOnUtc { get; set; }

    public DateTime? ArchivedOnUtc { get; set; }

    public string? Udf1 { get; set; }

    public string? Udf2 { get; set; }

    public string? Udf3 { get; set; }

    public virtual MemberExercise MemberExercise { get; set; } = null!;
}
