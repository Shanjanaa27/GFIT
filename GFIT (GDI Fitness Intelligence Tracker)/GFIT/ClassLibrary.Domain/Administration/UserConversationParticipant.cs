using System;
using System.Collections.Generic;

namespace ClassLibrary.Domain.Administration;

public partial class UserConversationParticipant
{
    public int Ci { get; set; }

    public Guid Id { get; set; }

    public Guid ConversationId { get; set; }

    public Guid ParticipantId { get; set; }

    public Guid? LastReadMessageId { get; set; }

    public DateTime CreatedOnUtc { get; set; }

    public DateTime? ArchivedOnUtc { get; set; }

    public string? Udf1 { get; set; }

    public string? Udf2 { get; set; }

    public string? Udf3 { get; set; }

    public virtual UserConversation Conversation { get; set; } = null!;

    public virtual UserConversationMessage? LastReadMessage { get; set; }

    public virtual User Participant { get; set; } = null!;
}
