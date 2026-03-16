using OpenIddict.EntityFrameworkCore.Models;

namespace OpenIdentity.Infrastructure.Data;

/// <summary>
/// Represents an OAuth 2.0 / OpenID Connect client application
/// </summary>
public class ApplicationClient
    : OpenIddictEntityFrameworkCoreApplication<Guid, ApplicationAuthorization, ApplicationToken>;
