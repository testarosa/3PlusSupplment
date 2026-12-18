using System.Net;
using System.Net.NetworkInformation;
using System.Security.Claims;
using System.Text.Json;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Server.IIS;
using Microsoft.AspNetCore.WebUtilities;

var builder = WebApplication.CreateBuilder(args);
var serviceDirectory = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData);
builder.Configuration.AddJsonFile(Path.Combine(serviceDirectory, "3PlusPortalGateway", "azure.json"), optional: true);
var portalOrigin = new Uri(builder.Configuration["Portal:Origin"] ?? "https://e3pl.com");
var backend = new Uri(builder.Configuration["Portal:Backend"] ?? "http://192.168.20.8/");
var upstreamHost = builder.Configuration["Portal:BackendHost"] ?? "api.e3pl.com";
var apBackend = new Uri(builder.Configuration["Portal:AccountsPayableBackend"] ?? "http://127.0.0.1:5164/");
var apWriteKey = builder.Configuration["Portal:AccountsPayableWriteKey"];
if (apBackend.Scheme != "http" || !IPAddress.TryParse(apBackend.Host, out var apAddress) || !IPAddress.IsLoopback(apAddress) ||
    apBackend.AbsolutePath != "/" || apBackend.Query.Length > 0 || apBackend.Fragment.Length > 0 || apBackend.UserInfo.Length > 0)
    throw new InvalidOperationException("Use a loopback HTTP origin for the accounts payable API.");
if (portalOrigin.Scheme != "https" || !IPAddress.TryParse(backend.Host, out var localAddress) ||
    !(IPAddress.IsLoopback(localAddress) || NetworkInterface.GetAllNetworkInterfaces()
        .SelectMany(network => network.GetIPProperties().UnicastAddresses)
        .Any(address => address.Address.Equals(localAddress))))
    throw new InvalidOperationException("Use an HTTPS portal origin and a backend on the same host.");

const int MaxApiBody = 2 * 1024 * 1024;
var profileFields = new HashSet<string>(["userId", "id", "userName", "name", "f_UserName",
    "branch", "branchCode", "branchId", "branchName", "fBranch", "f_Branch"], StringComparer.OrdinalIgnoreCase);
builder.Services.Configure<IISServerOptions>(options => options.MaxRequestBodySize = MaxApiBody);
builder.WebHost.ConfigureKestrel(options => options.Limits.MaxRequestBodySize = MaxApiBody);
// The legacy sign-in endpoint takes its credentials in the upstream URL.
builder.Logging.AddFilter("System.Net.Http.HttpClient", LogLevel.None);
builder.Services.AddHttpClient("billing", client => client.Timeout = TimeSpan.FromSeconds(25))
    .ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler { AllowAutoRedirect = false, UseCookies = false, UseProxy = false });
builder.Services.AddHttpClient("azure-extraction", client => client.Timeout = TimeSpan.FromSeconds(90))
    .ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler { AllowAutoRedirect = false, UseCookies = false });
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie(options =>
{
    options.Cookie.Name = "__Secure-3PlusSession";
    options.Cookie.Path = "/portal-api";
    options.Cookie.HttpOnly = true;
    options.Cookie.SameSite = SameSiteMode.Strict;
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
    options.ExpireTimeSpan = TimeSpan.FromHours(8);
    options.SlidingExpiration = false;
    options.Events.OnRedirectToLogin = context =>
        Results.Json(new { message = "Sign in to continue." }, statusCode: StatusCodes.Status401Unauthorized).ExecuteAsync(context.HttpContext);
});
builder.Services.AddAuthorization();
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.AddPolicy("mbl-extraction", context => RateLimitPartition.GetFixedWindowLimiter(
        context.User.FindFirstValue(ClaimTypes.NameIdentifier)?.ToUpperInvariant() ?? "unknown", _ => new FixedWindowRateLimiterOptions
        { PermitLimit = 50, Window = TimeSpan.FromMinutes(1) }));
    options.AddPolicy("sign-in", context => RateLimitPartition.GetFixedWindowLimiter(
        context.Connection.RemoteIpAddress?.ToString() ?? "unknown", _ => new FixedWindowRateLimiterOptions
        { PermitLimit = 30, Window = TimeSpan.FromMinutes(1) }));
    options.AddPolicy("extraction", context => RateLimitPartition.GetFixedWindowLimiter(
        context.User.FindFirstValue(ClaimTypes.NameIdentifier)?.ToUpperInvariant() ?? "unknown", _ => new FixedWindowRateLimiterOptions
        { PermitLimit = 50, Window = TimeSpan.FromMinutes(1) }));
});

var app = builder.Build();
app.Use(async (context, next) =>
{
    var request = context.Request;
    context.Response.Headers.CacheControl = "no-store";
    context.Response.Headers.XContentTypeOptions = "nosniff";
    if (!request.IsHttps || !StringComparer.OrdinalIgnoreCase.Equals(request.Host.Value, portalOrigin.Authority))
    {
        context.Response.StatusCode = StatusCodes.Status404NotFound;
        return;
    }
    if (!HttpMethods.IsGet(request.Method) && request.Headers.Origin != portalOrigin.GetLeftPart(UriPartial.Authority))
    {
        context.Response.StatusCode = StatusCodes.Status403Forbidden;
        return;
    }
    try { await next(context); }
    catch (Exception error) when (error is HttpRequestException or OperationCanceledException or JsonException)
    {
        if (context.Response.HasStarted) context.Abort();
        else if (!context.RequestAborted.IsCancellationRequested)
            await Results.Json(new { message = "The billing service did not respond. Try again." }, statusCode: StatusCodes.Status502BadGateway).ExecuteAsync(context);
    }
});
app.UseAuthentication();
app.UseAuthorization();
app.UseRateLimiter();

app.MapPost("/session/login", async (Credentials credentials, HttpContext context, IHttpClientFactory clients) =>
{
    if (string.IsNullOrWhiteSpace(credentials.Username) || credentials.Username.Length > 128 ||
        string.IsNullOrEmpty(credentials.Password) || credentials.Password.Length > 256)
        return Results.BadRequest(new { message = "Enter a valid username and password." });

    var path = QueryHelpers.AddQueryString("/Auth/Login", new Dictionary<string, string?>
    { ["userId"] = credentials.Username, ["password"] = credentials.Password });
    using var request = CreateRequest(HttpMethod.Post, path);
    request.Content = new ByteArrayContent([]);
    using var response = await clients.CreateClient("billing").SendAsync(request, context.RequestAborted);
    if (response.StatusCode is HttpStatusCode.BadRequest or HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden)
        return Results.Json(new { message = "Username or password was not accepted." }, statusCode: 401);
    if (!response.IsSuccessStatusCode)
        return Results.Json(new { message = "The billing sign-in service is unavailable." }, statusCode: 502);

    using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync(context.RequestAborted));
    var result = document.RootElement;
    if (result.ValueKind != JsonValueKind.Object || !result.TryGetProperty("success", out var success) ||
        success.ValueKind != JsonValueKind.True || !result.TryGetProperty("data", out var account) ||
        account.ValueKind != JsonValueKind.Object)
        return Results.Json(new { message = "Username or password was not accepted." }, statusCode: 401);

    var profile = account.EnumerateObject().Where(field => profileFields.Contains(field.Name) &&
        field.Value.ValueKind is JsonValueKind.String or JsonValueKind.Number)
        .ToDictionary(field => field.Name, field => (object)field.Value.Clone(), StringComparer.Ordinal);
    if (!profile.Keys.Any(field => field.Equals("userid", StringComparison.OrdinalIgnoreCase) || field.Equals("id", StringComparison.OrdinalIgnoreCase)))
        profile["userId"] = credentials.Username;
    await context.SignInAsync(new ClaimsPrincipal(new ClaimsIdentity(
        [new Claim(ClaimTypes.NameIdentifier, credentials.Username)], CookieAuthenticationDefaults.AuthenticationScheme)));
    return Results.Ok(new { success = true, data = profile });
}).RequireRateLimiting("sign-in");

app.MapPost("/session/logout", async (HttpContext context) =>
{
    await context.SignOutAsync();
    return Results.NoContent();
});

var routes = new (string Method, string Path)[]
{
    ("POST", "/RateManagement/Cards/Match"), ("GET", "/RateManagement/Cards/{id:int}/Templates"),
    ("GET", "/RateManagement/Templates/{id:int}/Snapshot"), ("POST", "/RateManagement/Templates/Save"),
    ("GET", "/RateManagement/Cards"), ("GET", "/RateManagement/Cards/{id:int}"),
    ("GET", "/RateManagement/Cards/{id:int}/History"), ("POST", "/RateManagement/Cards/Save"),
    ("POST", "/RateManagement/Cards/{id:int}/Publish"), ("POST", "/RateManagement/Cards/{id:int}/Archive"),
    ("POST", "/ApVendorMapping/Resolve"), ("POST", "/ApVendorMapping/{id:int}/Map"),
    ("POST", "/CrDrAgent/Resolve"), ("POST", "/CrDrAgent/{id:int}/Map"),
    ("GET", "/AgentCompany/SearchByName"), ("GET", "/BillingCode/GetBillingCode"),
    ("GET", "/Customer/GetCustomers"), ("GET", "/api/FreightType"),
    ("GET", "/Invoice/GetInvoice/{reference}"), ("GET", "/Invoice/GetInvoiceByInvoiceId/{id}"),
    ("GET", "/Invoice/SearchInvoices"), ("POST", "/Invoice/SaveInvoice"),
    ("DELETE", "/Invoice/DeleteInvoice/{id}"), ("DELETE", "/Invoice/DeleteInvoice"), ("POST", "/Invoice/DeleteInvoice"),
    ("GET", "/Crdr/GetCrdrs"), ("GET", "/Crdr/GetCrdrById/{id}"),
    ("GET", "/Crdr/GetCRDRByRefNumber"), ("GET", "/Crdr/GetAirImportShipment"), ("POST", "/Crdr/SaveCrdr"),
    ("GET", "/CrdrTemplate/GetTemplate"), ("GET", "/CrdrTemplate/GetByAgentName"),
    ("GET", "/CrdrTemplate/GetByAgentId"), ("POST", "/CrdrTemplate/Insert"),
    ("POST", "/CrdrTemplate/Update"), ("DELETE", "/CrdrTemplate/Delete/{id}"), ("POST", "/CrdrTemplate/Delete/{id}"),
    ("GET", "/api/InvoiceTemplates"), ("GET", "/api/InvoiceTemplates/by-customer"),
    ("GET", "/api/InvoiceTemplates/{id}"), ("POST", "/api/InvoiceTemplates"),
    ("PUT", "/api/InvoiceTemplates/{id}"), ("DELETE", "/api/InvoiceTemplates/{id}")
};
foreach (var (method, path) in routes)
    app.MapMethods(path, [method], (HttpContext context, IHttpClientFactory clients) => ProxyBilling(context, clients))
        .RequireAuthorization();

foreach (var path in new[] { "/api/accounts-payable/invoices", "/api/accounts-payable/invoices/{id:int}",
    "/api/accounts-payable/invoices/{id:int}/lines", "/api/accounts-payable/invoices/{id:int}/edit",
    "/api/accounts-payable/vendors", "/api/accounts-payable/billing-codes",
    "/api/air-import/shipment-by-reference", "/api/ocean-import/resolve-shipment", "/api/credit-debit-memos/memos",
    "/api/credit-debit-memos/memos/{id:int}/print-data", "/api/billing-users",
    "/api/accounts-receivable/invoices" })
    app.MapGet(path, (HttpContext context, IHttpClientFactory clients) => ProxyBilling(context, clients, apBackend))
        .RequireAuthorization();

foreach (var path in new[] { "/api/ocean-inbound/company-mappings", "/api/ocean-inbound/location-mappings", "/api/ocean-inbound/schema", "/api/ocean-inbound/companies", "/api/ocean-inbound/ports", "/api/ocean-inbound/vessels", "/api/ocean-inbound/carrier-by-scac", "/api/ocean-inbound/billing-codes",
    "/api/ocean-inbound/shipments/{id:int}" })
    app.MapGet(path, (HttpContext context, IHttpClientFactory clients) => ProxyBilling(context, clients, apBackend)).RequireAuthorization();
app.MapGet("/api/ocean-inbound/shipments", ProxyWithPlusOperator).RequireAuthorization();
app.MapGet("/api/ocean-inbound/container-allocation", ProxyWithPlusOperator).RequireAuthorization();
app.MapPost("/api/ocean-inbound/shipments", ProxyWithPlusOperator).RequireAuthorization();
app.MapPut("/api/ocean-inbound/shipments/{id:int}", ProxyWithPlusOperator).RequireAuthorization();
app.MapPost("/api/ocean-inbound/shipments/schedule", ProxyWithPlusOperator).RequireAuthorization();
app.MapPost("/api/ocean-inbound/location-mappings", ProxyWithPlusOperator).RequireAuthorization();
app.MapPost("/api/ocean-inbound/company-mappings", ProxyWithPlusOperator).RequireAuthorization();

app.MapPut("/api/accounts-payable/invoices/{id:int}/edit", ProxyWithPlusOperator).RequireAuthorization();
app.MapPost("/api/accounts-payable/invoices/from-shipment", ProxyWithPlusOperator).RequireAuthorization();

async Task ProxyWithPlusOperator(HttpContext context, IHttpClientFactory clients)
{
    var employee = context.User.FindFirstValue(ClaimTypes.NameIdentifier);
    if (string.IsNullOrWhiteSpace(apWriteKey))
    {
        var title = HttpMethods.IsGet(context.Request.Method) ? "Shipment search is not configured." : "AP invoice saving is not configured.";
        await Results.Json(new { title }, statusCode: 503).ExecuteAsync(context);
        return;
    }
    if (string.IsNullOrWhiteSpace(employee) || employee.Length > 10 || employee.Any(value => value < 33 || value > 126))
    {
        await Results.Json(new { title = "Your employee ID cannot be recorded in PLUS." }, statusCode: 400).ExecuteAsync(context);
        return;
    }
    await ProxyBilling(context, clients, apBackend, employee);
}

CrdrExtraction.Map(app);
OceanShipmentSummary.Map(app, apBackend, apWriteKey);
BillingAssistant.Map(app);
BillingTemplateBatchChat.Map(app);
RateWorkbookAi.Map(app);

app.Run();

HttpRequestMessage CreateRequest(HttpMethod method, string pathAndQuery)
{
    var request = new HttpRequestMessage(method, new Uri(backend, pathAndQuery));
    request.Headers.Host = upstreamHost;
    request.Headers.Accept.ParseAdd("application/json, text/plain");
    return request;
}

async Task ProxyBilling(HttpContext context, IHttpClientFactory clients, Uri? alternateBackend = null, string? apEditor = null)
{
    var incoming = context.Request;
    if (incoming.RouteValues.Values.OfType<string>().Any(value => value is "." or ".." || value.IndexOfAny(['/', '\\', '%']) >= 0))
    {
        context.Response.StatusCode = StatusCodes.Status400BadRequest;
        return;
    }
    var path = incoming.Path.ToUriComponent() + incoming.QueryString.ToUriComponent();
    using var request = alternateBackend is null
        ? CreateRequest(new HttpMethod(incoming.Method), path)
        : new HttpRequestMessage(new HttpMethod(incoming.Method), new Uri(alternateBackend, path));
    if (incoming.Path.StartsWithSegments("/RateManagement") && HttpMethods.IsPost(incoming.Method))
    {
        var key = app.Configuration["RateManagement:WriteKey"];
        var rateOperator = context.User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(key) || string.IsNullOrWhiteSpace(rateOperator))
        {
            await Results.Json(new { message = "Rate management writes are not configured." }, statusCode: 503).ExecuteAsync(context);
            return;
        }
        request.Headers.Add("X-Rate-Write-Key", key);
        request.Headers.Add("X-Rate-Operator", rateOperator);
    }
    if (apEditor is not null)
    {
        request.Headers.Add("X-AP-Write-Key", apWriteKey!);
        request.Headers.Add("X-AP-Operator", apEditor);
    }
    if (HttpMethods.IsPost(incoming.Method) || HttpMethods.IsPut(incoming.Method))
    {
        if (!incoming.HasJsonContentType())
        {
            context.Response.StatusCode = StatusCodes.Status415UnsupportedMediaType;
            return;
        }
        request.Content = new StreamContent(incoming.Body);
        request.Content.Headers.ContentType = new("application/json");
    }

    using var timeout = CancellationTokenSource.CreateLinkedTokenSource(context.RequestAborted);
    timeout.CancelAfter(TimeSpan.FromSeconds(25));
    using var upstream = await clients.CreateClient("billing").SendAsync(request, HttpCompletionOption.ResponseHeadersRead, timeout.Token);
    var mediaType = upstream.Content.Headers.ContentType?.MediaType;
    if ((int)upstream.StatusCode is >= 300 and < 400 || mediaType is not (null or "application/json" or "text/plain" or "application/problem+json"))
    {
        await Results.Json(new { message = "Unexpected response from the billing service." }, statusCode: StatusCodes.Status502BadGateway).ExecuteAsync(context);
        return;
    }
    context.Response.StatusCode = (int)upstream.StatusCode;
    if (upstream.Content.Headers.ContentType is { } contentType) context.Response.ContentType = contentType.ToString();
    await upstream.Content.CopyToAsync(context.Response.Body, timeout.Token);
}

record Credentials(string? Username, string? Password);
