using ClassLibrary.Domain.Administration;
using ClassLibrary.Domain.Gym;
using System;
using System.Collections.Generic;

namespace ClassLibrary.Domain.Utility;

public partial class ReferenceItem
{
    public int Ci { get; set; }

    public Guid Id { get; set; }

    public Guid ReferenceId { get; set; }

    public string Code { get; set; } = null!;

    public string Description { get; set; } = null!;

    public DateTime? ArchivedOnUtc { get; set; }

    public DateTime CreatedOnUtc { get; set; }

    public DateTime ChangedOnUtc { get; set; }

    public string? Udf1 { get; set; }

    public string? Udf2 { get; set; }

    public string? Udf3 { get; set; }

    public virtual ICollection<ExerciseMaster> ExerciseMasters { get; set; } = new List<ExerciseMaster>();

    public virtual ICollection<MemberExercise> MemberExercises { get; set; } = new List<MemberExercise>();

    public virtual ICollection<PackageMaster> PackageMasters { get; set; } = new List<PackageMaster>();

    public virtual Reference Reference { get; set; } = null!;

    public virtual ICollection<UserConversation> UserConversations { get; set; } = new List<UserConversation>();

    public virtual ICollection<User> Users { get; set; } = new List<User>();
}
