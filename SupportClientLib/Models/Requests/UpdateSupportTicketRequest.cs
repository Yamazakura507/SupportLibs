namespace IKP.Client.Support.Models.Requests;

/// <summary>
/// Defines the mutable metadata of a support ticket.
/// </summary>
public sealed class UpdateSupportTicketRequest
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
}
