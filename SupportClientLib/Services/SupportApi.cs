using IKP.Client.Api.Models.Requests.Query;
using IKP.Client.Api.Models.Responses.Query;
using IKP.Client.Api.Services;
using IKP.Client.Support.Models.Requests;
using IKP.Client.Support.Models.Responses;

namespace IKP.Client.Support.Services;

/// <summary>
/// The operations of the support of the server.
/// </summary>
public sealed class SupportApi(ApiClient client)
{
    /// <summary>
    /// Reads the tickets of the user.
    /// </summary>
    /// <param name="request">The request of the query.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The page of the tickets.</returns>
    public Task<PagedResponse<SupportTicketResponse>> GetTicketsAsync(UniversalQueryRequest request, CancellationToken cancellationToken = default)
        => client.PostAsync<UniversalQueryRequest, PagedResponse<SupportTicketResponse>>("api/support/tickets/query", request, cancellationToken);

    /// <summary>
    /// Reads one ticket with the messages that the user can see.
    /// </summary>
    /// <param name="ticketId">The identifier of the ticket.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The ticket with its messages.</returns>
    public Task<SupportTicketDetailResponse> GetTicketAsync(Guid ticketId, CancellationToken cancellationToken = default)
        => client.GetAsync<SupportTicketDetailResponse>($"api/support/tickets/{ticketId}", cancellationToken);

    /// <summary>
    /// Creates a ticket with its first message.
    /// </summary>
    /// <param name="request">The request of the creation.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The created ticket.</returns>
    public Task<SupportTicketResponse> CreateTicketAsync(CreateSupportTicketRequest request, CancellationToken cancellationToken = default)
        => client.PostAsync<CreateSupportTicketRequest, SupportTicketResponse>("api/support/tickets", request, cancellationToken);

    /// <summary>
    /// Changes the subject, the category and the priority of a ticket.
    /// </summary>
    /// <param name="ticketId">The identifier of the ticket.</param>
    /// <param name="request">The request of the change.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The changed ticket.</returns>
    public Task<SupportTicketResponse> UpdateTicketAsync(Guid ticketId, UpdateSupportTicketRequest request, CancellationToken cancellationToken = default)
        => client.PutAsync<UpdateSupportTicketRequest, SupportTicketResponse>($"api/support/tickets/{ticketId}", request, cancellationToken);

    /// <summary>
    /// Changes the status of a ticket.
    /// </summary>
    /// <param name="ticketId">The identifier of the ticket.</param>
    /// <param name="request">The request of the change.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The changed ticket.</returns>
    public Task<SupportTicketResponse> SetStatusAsync(Guid ticketId, SetSupportTicketStatusRequest request, CancellationToken cancellationToken = default)
        => client.PutAsync<SetSupportTicketStatusRequest, SupportTicketResponse>($"api/support/tickets/{ticketId}/status", request, cancellationToken);

    /// <summary>
    /// Adds a public message to a ticket.
    /// </summary>
    /// <param name="ticketId">The identifier of the ticket.</param>
    /// <param name="request">The request of the message.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The added message.</returns>
    public Task<SupportTicketMessageResponse> AddMessageAsync(Guid ticketId, AddSupportTicketMessageRequest request, CancellationToken cancellationToken = default)
        => client.PostAsync<AddSupportTicketMessageRequest, SupportTicketMessageResponse>($"api/support/tickets/{ticketId}/messages", request, cancellationToken);

    /// <summary>
    /// Removes a ticket of the user.
    /// </summary>
    /// <param name="ticketId">The identifier of the ticket.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    public Task DeleteTicketAsync(Guid ticketId, CancellationToken cancellationToken = default)
        => client.DeleteAsync($"api/support/tickets/{ticketId}", cancellationToken);

    /// <summary>
    /// Reads the statuses of the tickets.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The active statuses.</returns>
    public Task<IReadOnlyList<SupportLookupResponse>> GetStatusesAsync(CancellationToken cancellationToken = default)
        => client.GetAsync<IReadOnlyList<SupportLookupResponse>>("api/support/lookups/statuses", cancellationToken);

    /// <summary>
    /// Reads the priorities of the tickets.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The active priorities.</returns>
    public Task<IReadOnlyList<SupportLookupResponse>> GetPrioritiesAsync(CancellationToken cancellationToken = default)
        => client.GetAsync<IReadOnlyList<SupportLookupResponse>>("api/support/lookups/priorities", cancellationToken);

    /// <summary>
    /// Reads the categories of the tickets.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The active categories.</returns>
    public Task<IReadOnlyList<SupportLookupResponse>> GetCategoriesAsync(CancellationToken cancellationToken = default)
        => client.GetAsync<IReadOnlyList<SupportLookupResponse>>("api/support/lookups/categories", cancellationToken);
}
