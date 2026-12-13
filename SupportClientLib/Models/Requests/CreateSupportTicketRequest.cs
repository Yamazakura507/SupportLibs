namespace IKP.Client.Support.Models.Requests;

/// <summary>
/// Defines a new support ticket of the user.
/// </summary>
public sealed class CreateSupportTicketRequest
{
    /// <summary>
    /// Gets or sets the subject of the ticket.
    /// </summary>
    public string Subject { get; set; } = null!;

    /// <summary>
    /// Gets or sets the identifier of the category of the ticket.
    /// </summary>
    public Guid CategoryId { get; set; }

    /// <summary>
    /// Gets or sets the identifier of the priority of the ticket.
    /// </summary>
    public Guid PriorityId { get; set; }

    /// <summary>
    /// Gets or sets the text of the first message of the ticket.
    /// </summary>
    public string Message { get; set; } = null!;

    /// <summary>
    /// Gets or sets the identifiers of the files that are attached to the first message.
    /// </summary>
    public IReadOnlyCollection<Guid>? AttachmentFileIds { get; set; }
}
