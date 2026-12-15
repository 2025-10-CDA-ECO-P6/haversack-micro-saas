using Microsoft.AspNetCore.Http;

namespace Haversack.Presentation.Core.Http.Security;

public delegate string? ResponseContentSecurityPolicy(HttpContext context);
