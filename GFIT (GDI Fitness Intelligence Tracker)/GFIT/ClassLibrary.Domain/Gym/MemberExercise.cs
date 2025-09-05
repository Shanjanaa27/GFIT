using ClassLibrary.Domain.Utility;
using System;
using System.Collections.Generic;

namespace ClassLibrary.Domain.Gym;

public partial class MemberExercise
{
    public int Ci { get; set; }

    public Guid Id { get; set; }

    public Guid MemberId { get; set; }

    public Guid ExerciseId { get; set; }

    public Guid ScheduleTypeId { get; set; }

    public int? NumberOfTimes { get; set; }

    public int? NumberOfSets { get; set; }

    public int? DurationInMinutes { get; set; }

    public string? Instruction { get; set; }

    public DateTime CreatedOnUtc { get; set; }

    public DateTime ChangedOnUtc { get; set; }

    public DateTime? ArchivedOnUtc { get; set; }

    public string? Udf1 { get; set; }

    public string? Udf2 { get; set; }

    public string? Udf3 { get; set; }

    public virtual ExerciseMaster Exercise { get; set; } = null!;

    public virtual Member Member { get; set; } = null!;

    public virtual ICollection<MemberExerciseInstance> MemberExerciseInstances { get; set; } = new List<MemberExerciseInstance>();

    public virtual ReferenceItem ScheduleType { get; set; } = null!;
}
