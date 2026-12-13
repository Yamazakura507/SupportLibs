namespace IKP.Client.Support.Models.Responses;

/// <summary>
/// Describes a lookup value of the support, for example a status, a priority or a category.
/// </summary>
public sealed class SupportLookupResponse
{
    /// <summary>
    /// Gets or sets the identifier of the value.
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Gets or sets the code of the value.
    /// </summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the key of the localized name of the value.
    /// </summary>
    public string NameKey { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the key of the localized description of the value.
    /// </summary>
    public string DescriptionKey { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the order of the value in the lists of the client.
    /// </summary>
    public int SortOrder { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the value closes a ticket.
    /// </summary>
    public bool IsTerminal { get; set; }
}
