namespace IKP.Client.Support.Models.Requests;

/// <summary>
/// Defines a public message of a support ticket.
/// </summary>
public sealed class AddSupportTicketMessageRequest
{
    /// <summary>
    /// Gets or sets the text of the message.
    /// </summary>
    public string Message { get; set; } = null!;

    /// <summary>
    /// Gets or sets the identifiers of the files that are attached to the message.
    /// </summary>
    public IReadOnlyCollection<Guid>? AttachmentFileIds { get; set; }
}
