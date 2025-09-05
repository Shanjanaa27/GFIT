using ClassLibrary.Domain.Gym;
using ClassLibrary.Domain.Utility;
using System;
using System.Collections.Generic;

namespace ClassLibrary.Domain.Administration;

public partial class User
{
    public int Ci { get; set; }

    public Guid Id { get; set; }

    public string UserName { get; set; } = null!;

    public string FirstName { get; set; } = null!;

    public string? MiddleName { get; set; }

    public string LastName { get; set; } = null!;

    public string? PrefferedName { get; set; }

    public string? Email { get; set; }

    public bool? EmailConfirmed { get; set; }

    public string Salt { get; set; } = null!;

    public byte[] Hash { get; set; } = null!;

    public string PhoneNumber { get; set; } = null!;

    public bool PhoneNumberConfirmed { get; set; }

    public string? Address1 { get; set; }

    public string? Address2 { get; set; }

    public string? City { get; set; }

    public string? State { get; set; }

    public string? Zip { get; set; }

    public DateOnly? Dob { get; set; }

    public Guid GenderId { get; set; }

    public string? BarCode { get; set; }

    public string? PictureBlobUrl { get; set; }

    public byte[]? Picture { get; set; }

    public string? PictureHeader { get; set; }

    public bool TwoFactorEnabled { get; set; }

    public DateTime? LockoutEndDateUtc { get; set; }

    public bool? LockoutEnabled { get; set; }

    public int? AccessFailedCount { get; set; }

    public DateTime CreatedOnUtc { get; set; }

    public DateTime ChangedOnUtc { get; set; }

    public DateTime? ArchivedOnUtc { get; set; }

    public string? Udf1 { get; set; }

    public string? Udf2 { get; set; }

    public string? Udf3 { get; set; }

    public virtual ReferenceItem Gender { get; set; } = null!;

    public virtual ICollection<Member> Members { get; set; } = new List<Member>();

    public virtual ICollection<Trainer> Trainers { get; set; } = new List<Trainer>();

    public virtual ICollection<UserClaim> UserClaims { get; set; } = new List<UserClaim>();

    public virtual ICollection<UserConversationMessage> UserConversationMessages { get; set; } = new List<UserConversationMessage>();

    public virtual ICollection<UserConversationParticipant> UserConversationParticipants { get; set; } = new List<UserConversationParticipant>();
}
