using OpenIddict.EntityFrameworkCore.Models;

namespace OpenIdentity.Infrastructure.Data;

/// <summary>
/// Represents an OAuth 2.0 / OpenID Connect token
/// </summary>
public class ApplicationToken
    : OpenIddictEntityFrameworkCoreToken<Guid, ApplicationClient, ApplicationAuthorization>;
