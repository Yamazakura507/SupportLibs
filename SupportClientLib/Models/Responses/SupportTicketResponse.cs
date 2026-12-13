namespace IKP.Client.Support.Models.Responses;

/// <summary>
/// Describes a support ticket of the user.
/// </summary>
public sealed class SupportTicketResponse
{
    /// <summary>
    /// Gets or sets the identifier of the ticket.
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Gets or sets the human-facing number of the ticket.
    /// </summary>
    public long Number { get; set; }

    /// <summary>
    /// Gets or sets the subject of the ticket.
    /// </summary>
    public string Subject { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the identifier of the author of the ticket.
    /// </summary>
    public Guid CreatedByUserId { get; set; }

    /// <summary>
    /// Gets or sets the identifier of the category of the ticket.
    /// </summary>
    public Guid CategoryId { get; set; }

    /// <summary>
    /// Gets or sets the code of the category of the ticket.
    /// </summary>
    public string CategoryCode { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the identifier of the priority of the ticket.
    /// </summary>
    public Guid PriorityId { get; set; }

    /// <summary>
    /// Gets or sets the code of the priority of the ticket.
    /// </summary>
    public string PriorityCode { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the identifier of the status of the ticket.
    /// </summary>
    public Guid StatusId { get; set; }

    /// <summary>
    /// Gets or sets the code of the status of the ticket.
    /// </summary>
    public string StatusCode { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the identifier of the user that handles the ticket.
    /// </summary>
    public Guid? AssignedToUserId { get; set; }

    /// <summary>
    /// Gets or sets the moment of the last message of the ticket.
    /// </summary>
    public DateTime LastMessageAt { get; set; }

    /// <summary>
    /// Gets or sets the moment when the ticket was resolved.
    /// </summary>
    public DateTime? ResolvedAt { get; set; }

    /// <summary>
    /// Gets or sets the moment when the ticket was closed.
    /// </summary>
    public DateTime? ClosedAt { get; set; }

    /// <summary>
    /// Gets or sets the moment when the ticket was created.
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Gets or sets the moment when the ticket was changed.
    /// </summary>
    public DateTime? UpdatedAt { get; set; }
}
