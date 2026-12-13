namespace IKP.Client.Support.Models.Requests;

/// <summary>
/// Defines the change of the status of a support ticket.
/// </summary>
public sealed class SetSupportTicketStatusRequest
{
    /// <summary>
    /// Gets or sets the identifier of the new status of the ticket.
    /// </summary>
    public Guid StatusId { get; set; }
}
