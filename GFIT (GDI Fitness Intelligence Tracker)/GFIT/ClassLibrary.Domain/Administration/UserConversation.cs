using ClassLibrary.Domain.Utility;
using System;
using System.Collections.Generic;

namespace ClassLibrary.Domain.Administration;

public partial class UserConversation
{
    public int Ci { get; set; }

    public Guid Id { get; set; }

    public Guid ConversationTypeId { get; set; }

    public DateTime CreatedOnUtc { get; set; }

    public DateTime? ArchivedOnUtc { get; set; }

    public string? Udf1 { get; set; }

    public string? Udf2 { get; set; }

    public string? Udf3 { get; set; }

    public virtual ReferenceItem ConversationType { get; set; } = null!;

    public virtual ICollection<UserConversationMessage> UserConversationMessages { get; set; } = new List<UserConversationMessage>();

    public virtual ICollection<UserConversationParticipant> UserConversationParticipants { get; set; } = new List<UserConversationParticipant>();
}
