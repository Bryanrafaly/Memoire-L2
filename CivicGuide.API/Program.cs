using System.ComponentModel.DataAnnotations;
using System.Text;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);
var frontendRoot = Path.GetFullPath(Path.Combine(builder.Environment.ContentRootPath, "..", "CivicGuide.Web"));
var frontendWebRoot = Path.Combine(frontendRoot, "wwwroot");

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSingleton<CivicGuide.API.Services.JwtTokenService>();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "FaniloGov CivicGuide API",
        Version = "v1",
        Description = "API REST pour les demarches administratives, services publics, recherche et administration."
    });

    options.AddSecurityDefinition("FaniloGovCookie", new OpenApiSecurityScheme
    {
        Name = "Cookie",
        Type = SecuritySchemeType.ApiKey,
        In = ParameterLocation.Header,
        Description = "Collez la valeur complete du header Cookie, par exemple: FaniloGov.Auth=..."
    });

    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Saisissez uniquement le token JWT retourne par /api/auth/login ou /api/auth/register."
    });

    options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecuritySchemeReference("FaniloGovCookie", document, null),
            []
        }
    });

    options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecuritySchemeReference("Bearer", document, null),
            []
        }
    });
});

var useInMemoryData = builder.Configuration.GetValue<bool>("UseInMemoryData");
if (useInMemoryData)
{
    builder.Services.AddSingleton<CivicGuide.API.Services.ICivicGuideRepository, CivicGuide.API.Services.InMemoryCivicGuideRepository>();
    builder.Services.AddSingleton<CivicGuide.API.Services.IUserStore, CivicGuide.API.Services.InMemoryUserStore>();
}
else
{
    builder.Services.AddDbContext<CivicGuide.Data.FaniloGovDbContext>(options =>
        options.UseSqlServer(builder.Configuration.GetConnectionString("FaniloGovDb")));
    builder.Services.AddScoped<CivicGuide.API.Services.ICivicGuideRepository, CivicGuide.API.Services.EfCivicGuideRepository>();
    builder.Services.AddScoped<CivicGuide.API.Services.IUserStore, CivicGuide.API.Services.EfUserStore>();
}
var jwtIssuer = builder.Configuration["Jwt:Issuer"] ?? "FaniloGov";
var jwtAudience = builder.Configuration["Jwt:Audience"] ?? "FaniloGov.Api";
var jwtSecret = builder.Configuration["Jwt:Key"] ?? string.Empty;

builder.Services
    .AddAuthentication(options =>
    {
        options.DefaultScheme = "FaniloGov.SmartAuth";
        options.DefaultChallengeScheme = "FaniloGov.SmartAuth";
    })
    .AddPolicyScheme("FaniloGov.SmartAuth", "Cookie ou JWT", options =>
    {
        options.ForwardDefaultSelector = context =>
        {
            var authorization = context.Request.Headers.Authorization.ToString();

            return authorization.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase)
                ? JwtBearerDefaults.AuthenticationScheme
                : CookieAuthenticationDefaults.AuthenticationScheme;
        };
    })
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.LogoutPath = "/Account/Logout";
        options.AccessDeniedPath = "/Account/Login";
        options.Cookie.Name = "FaniloGov.Auth";
        options.ExpireTimeSpan = TimeSpan.FromDays(14);
        options.SlidingExpiration = true;
    })
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateIssuerSigningKey = true,
            ValidateLifetime = true,
            ValidIssuer = jwtIssuer,
            ValidAudience = jwtAudience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret)),
            ClockSkew = TimeSpan.FromMinutes(2)
        };
    });
builder.Services.AddAuthorization();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
else
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "FaniloGov CivicGuide API v1");
        options.RoutePrefix = "swagger";
        options.DocumentTitle = "FaniloGov API";
    });
}

app.UseHttpsRedirection();
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(frontendWebRoot)
});
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

var authApi = app.MapGroup("/api/auth").AllowAnonymous();

authApi.MapPost("/register", (
    CivicGuide.API.Services.IUserStore userStore,
    CivicGuide.API.Services.JwtTokenService tokenService,
    CivicGuide.API.Models.AuthRegisterRequest request) =>
{
    var validationErrors = ValidateRequest(request);

    if (validationErrors.Count > 0)
    {
        return Results.ValidationProblem(validationErrors);
    }

    try
    {
        var user = userStore.Create(request.FullName, request.Email, request.Password, request.Commune);
        var token = tokenService.CreateToken(user);
        return Results.Created($"/api/users/{user.Id}", token);
    }
    catch (InvalidOperationException exception)
    {
        return Results.Conflict(new { message = exception.Message });
    }
});

authApi.MapPost("/login", (
    CivicGuide.API.Services.IUserStore userStore,
    CivicGuide.API.Services.JwtTokenService tokenService,
    CivicGuide.API.Models.AuthLoginRequest request) =>
{
    var validationErrors = ValidateRequest(request);

    if (validationErrors.Count > 0)
    {
        return Results.ValidationProblem(validationErrors);
    }

    var user = userStore.FindByEmail(request.Email);

    if (user is null || !userStore.ValidatePassword(user, request.Password))
    {
        return Results.Unauthorized();
    }

    return Results.Ok(tokenService.CreateToken(user));
});

app.MapGet("/api/categories", (CivicGuide.API.Services.ICivicGuideRepository repository) =>
    Results.Ok(repository.GetCategories()))
    .RequireAuthorization();

app.MapGet("/api/procedures", (
    CivicGuide.API.Services.ICivicGuideRepository repository,
    string? q,
    CivicGuide.Data.ProcedureCategory? category,
    string? commune,
    CivicGuide.API.Models.ProcedureCostFilter? cost,
    CivicGuide.API.Models.ProcedureSearchSort? sort) =>
    Results.Ok(repository.SearchProcedures(new CivicGuide.API.Models.ProcedureSearchCriteria(
        q,
        category,
        commune,
        cost ?? CivicGuide.API.Models.ProcedureCostFilter.All,
        sort ?? CivicGuide.API.Models.ProcedureSearchSort.Popularity))))
    .RequireAuthorization();

app.MapGet("/api/procedures/{slug}", (CivicGuide.API.Services.ICivicGuideRepository repository, string slug) =>
{
    var procedure = repository.GetProcedureBySlug(slug);
    return procedure is null ? Results.NotFound() : Results.Ok(procedure);
})
    .RequireAuthorization();

app.MapPost("/api/procedures", (CivicGuide.API.Services.ICivicGuideRepository repository, CivicGuide.API.Models.ProcedureInput input) =>
    Results.Created($"/api/procedures/{input.Slug}", repository.CreateProcedure(input)))
    .RequireAuthorization(policy => policy.RequireRole("Admin", "Agent"));

app.MapPut("/api/procedures/{id:int}", (CivicGuide.API.Services.ICivicGuideRepository repository, int id, CivicGuide.API.Models.ProcedureInput input) =>
    repository.UpdateProcedure(id, input) ? Results.NoContent() : Results.NotFound())
    .RequireAuthorization(policy => policy.RequireRole("Admin", "Agent"));

app.MapGet("/api/search", (
    CivicGuide.API.Services.ICivicGuideRepository repository,
    string q,
    CivicGuide.Data.ProcedureCategory? category,
    string? commune,
    CivicGuide.API.Models.ProcedureCostFilter? cost,
    CivicGuide.API.Models.ProcedureSearchSort? sort) =>
    Results.Ok(repository.SearchProcedures(new CivicGuide.API.Models.ProcedureSearchCriteria(
        q,
        category,
        commune,
        cost ?? CivicGuide.API.Models.ProcedureCostFilter.All,
        sort ?? CivicGuide.API.Models.ProcedureSearchSort.Relevance))))
    .RequireAuthorization();

app.MapGet("/api/services", (CivicGuide.API.Services.ICivicGuideRepository repository) =>
    Results.Ok(repository.GetOffices()))
    .RequireAuthorization();

app.MapGet("/api/admin/stats", (CivicGuide.API.Services.ICivicGuideRepository repository) =>
    Results.Ok(repository.GetDashboard()))
    .RequireAuthorization(policy => policy.RequireRole("Admin"));

app.MapGet("/api/demarches", (
    CivicGuide.API.Services.ICivicGuideRepository repository,
    string? q,
    CivicGuide.Data.ProcedureCategory? category,
    string? commune,
    CivicGuide.API.Models.ProcedureCostFilter? cost,
    CivicGuide.API.Models.ProcedureSearchSort? sort) =>
    Results.Ok(repository.SearchProcedures(new CivicGuide.API.Models.ProcedureSearchCriteria(
        q,
        category,
        commune,
        cost ?? CivicGuide.API.Models.ProcedureCostFilter.All,
        sort ?? CivicGuide.API.Models.ProcedureSearchSort.Popularity))))
    .RequireAuthorization();

app.MapGet("/api/demarches/{slug}", (CivicGuide.API.Services.ICivicGuideRepository repository, string slug) =>
{
    var procedure = repository.GetProcedureBySlug(slug);
    return procedure is null ? Results.NotFound() : Results.Ok(procedure);
})
    .RequireAuthorization();

app.MapGet("/api/services-publics", (CivicGuide.API.Services.ICivicGuideRepository repository) =>
    Results.Ok(repository.GetOffices()))
    .RequireAuthorization();

app.MapGet("/api/notifications", (CivicGuide.API.Services.ICivicGuideRepository repository) =>
    Results.Ok(repository.GetUpdates()))
    .RequireAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

if (!useInMemoryData)
{
    await CivicGuide.Data.DbInitializer.InitializeAsync(app.Services);
}


// --- PROCEDURES : suppression -----------------------------------------------
app.MapDelete("/api/procedures/{id:int}", (CivicGuide.API.Services.ICivicGuideRepository repository, int id) =>
    repository.DeleteProcedure(id) ? Results.NoContent() : Results.NotFound())
    .RequireAuthorization(policy => policy.RequireRole("Admin", "Agent"));

// --- SERVICES PUBLICS : detail + filtrage -----------------------------------
app.MapGet("/api/services/{id:int}", (CivicGuide.API.Services.ICivicGuideRepository repository, int id) =>
{
    var office = repository.GetOfficesByIds([id]).FirstOrDefault();
    return office is null ? Results.NotFound() : Results.Ok(office);
}).RequireAuthorization();

// --- PROFIL UTILISATEUR ------------------------------------------------------
app.MapGet("/api/users/profile", (
    CivicGuide.API.Services.IUserStore userStore,
    System.Security.Claims.ClaimsPrincipal principal) =>
{
    var idClaim = principal.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
    if (!Guid.TryParse(idClaim, out var userId)) return Results.Unauthorized();
    var user = userStore.FindById(userId);
    if (user is null) return Results.NotFound();
    return Results.Ok(new {
        user.Id,
        user.FullName,
        user.Email,
        user.Role,
        user.Commune,
        user.CreatedAt
    });
}).RequireAuthorization();

app.MapPut("/api/users/profile", (
    CivicGuide.API.Services.IUserStore userStore,
    System.Security.Claims.ClaimsPrincipal principal,
    CivicGuide.API.Models.UpdateProfileRequest request) =>
{
    var idClaim = principal.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
    if (!Guid.TryParse(idClaim, out var userId)) return Results.Unauthorized();
    var user = userStore.FindById(userId);
    if (user is null) return Results.NotFound();
    var updated = userStore.UpdateProfile(userId, request.FullName, request.Commune);
    return updated ? Results.NoContent() : Results.NotFound();
}).RequireAuthorization();

// --- ADMINISTRATION : gestion des utilisateurs -------------------------------
app.MapGet("/api/admin/users", (CivicGuide.API.Services.IUserStore userStore) =>
{
    var users = userStore.GetUsers().Select(u => new {
        u.Id,
        u.FullName,
        u.Email,
        u.Role,
        u.Commune,
        u.CreatedAt
    });
    return Results.Ok(users);
}).RequireAuthorization(policy => policy.RequireRole("Admin"));

app.MapPut("/api/admin/users/{id:guid}/role", (
    CivicGuide.API.Services.IUserStore userStore,
    Guid id,
    CivicGuide.API.Models.UpdateRoleRequest request) =>
{
    var validRoles = new[] { "Citoyen", "Agent", "Admin" };
    if (!validRoles.Contains(request.Role))
        return Results.BadRequest(new { message = "Role invalide. Valeurs acceptees : Citoyen, Agent, Admin." });
    return userStore.UpdateRole(id, request.Role) ? Results.NoContent() : Results.NotFound();
}).RequireAuthorization(policy => policy.RequireRole("Admin"));

app.Run();

static Dictionary<string, string[]> ValidateRequest<TRequest>(TRequest request)
{
    var results = new List<ValidationResult>();
    var context = new ValidationContext(request!);

    if (Validator.TryValidateObject(request!, context, results, validateAllProperties: true))
    {
        return [];
    }

    return results
        .SelectMany(result => result.MemberNames.DefaultIfEmpty(string.Empty), (result, memberName) => new { result.ErrorMessage, memberName })
        .GroupBy(error => error.memberName)
        .ToDictionary(
            group => group.Key,
            group => group
                .Select(error => error.ErrorMessage ?? "Valeur invalide.")
                .ToArray());
}
