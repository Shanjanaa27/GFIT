using ClassLibrary.Domain.Gym;
using System;
using System.Collections.Generic;

namespace ClassLibrary.Domain.Utility;

public partial class ExerciseMaster
{
    public Guid Id { get; set; }

    public int Ci { get; set; }

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public string? Instruction { get; set; }

    public string? Equipment { get; set; }

    public Guid ExerciseTypeId { get; set; }

    public DateTime? ArchivedOnUtc { get; set; }

    public DateTime CreatedOnUtc { get; set; }

    public DateTime ChangedOnUtc { get; set; }

    public string? Udf1 { get; set; }

    public string? Udf2 { get; set; }

    public string? Udf3 { get; set; }

    public virtual ReferenceItem ExerciseType { get; set; } = null!;

    public virtual ICollection<MemberExercise> MemberExercises { get; set; } = new List<MemberExercise>();
}
