using OpenIddict.EntityFrameworkCore.Models;

namespace OpenIdentity.Infrastructure.Data;

/// <summary>
/// Represents an OAuth 2.0 / OpenID Connect authorization
/// </summary>
public class ApplicationAuthorization
    : OpenIddictEntityFrameworkCoreAuthorization<Guid, ApplicationClient, ApplicationToken>;
