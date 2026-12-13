namespace IKP.Client.Support.Models.Responses;

/// <summary>
/// Describes one message of a support ticket.
/// </summary>
public sealed class SupportTicketMessageResponse
{
    /// <summary>
    /// Gets or sets the identifier of the message.
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Gets or sets the identifier of the ticket of the message.
    /// </summary>
    public Guid TicketId { get; set; }

    /// <summary>
    /// Gets or sets the identifier of the author of the message.
    /// </summary>
    public Guid AuthorUserId { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the message is an internal note of the support.
    /// </summary>
    public bool IsInternal { get; set; }

    /// <summary>
    /// Gets or sets the text of the message.
    /// </summary>
    public string Content { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the moment when the message was sent.
    /// </summary>
    public DateTime SentAt { get; set; }

    /// <summary>
    /// Gets or sets the identifiers of the files that are attached to the message.
    /// </summary>
    public IReadOnlyList<Guid> AttachmentFileIds { get; set; } = [];
}
