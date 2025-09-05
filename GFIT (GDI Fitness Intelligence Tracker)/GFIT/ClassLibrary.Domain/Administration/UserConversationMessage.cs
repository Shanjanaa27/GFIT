using System;
using System.Collections.Generic;

namespace ClassLibrary.Domain.Administration;

public partial class UserConversationMessage
{
    public int Ci { get; set; }

    public Guid Id { get; set; }

    public Guid ConversationId { get; set; }

    public Guid SenderId { get; set; }

    public string Content { get; set; } = null!;

    public byte[]? Attachment { get; set; }

    public string? AttachmentHeader { get; set; }

    public DateTime SentDate { get; set; }

    public DateTime CreatedOnUtc { get; set; }

    public DateTime? ArchivedOnUtc { get; set; }

    public string? Udf1 { get; set; }

    public string? Udf2 { get; set; }

    public string? Udf3 { get; set; }

    public virtual UserConversation Conversation { get; set; } = null!;

    public virtual User Sender { get; set; } = null!;

    public virtual ICollection<UserConversationParticipant> UserConversationParticipants { get; set; } = new List<UserConversationParticipant>();
}
