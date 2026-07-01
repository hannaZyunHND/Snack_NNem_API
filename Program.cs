using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.IdentityModel.Tokens;
using Snack_NNem_BE.Data;
using Snack_NNem_BE.Models;
using Snack_NNem_BE.Repositories;
using Snack_NNem_BE.Repositories.CATE_PostCategories;
using Snack_NNem_BE.Repositories.CATE_PostCategory_Translators;
using Snack_NNem_BE.Repositories.CATE_ProductCategories;
using Snack_NNem_BE.Repositories.CATE_ProductCategory_Translators;
using Snack_NNem_BE.Repositories.CONF_WebsiteConfigs;
using Snack_NNem_BE.Repositories.CONF_WebsiteConfig_Translators;
using Snack_NNem_BE.Repositories.CUS_CustomerContacts;
using Snack_NNem_BE.Repositories.CUS_CustomerPoint_Transactions;
using Snack_NNem_BE.Repositories.CUS_Customers;
using Snack_NNem_BE.Repositories.ORD_OrderDetails;
using Snack_NNem_BE.Repositories.ORD_Orders;
using Snack_NNem_BE.Repositories.ORD_PaymentRefs;
using Snack_NNem_BE.Repositories.FAB_FoodMenuDetails;
using Snack_NNem_BE.Repositories.FAB_FoodMenus;
using Snack_NNem_BE.Repositories.FAB_FoodMenu_Translators;
using Snack_NNem_BE.Repositories.MENU_HeaderMenus;
using Snack_NNem_BE.Repositories.MENU_HeaderMenu_Translators;
using Snack_NNem_BE.Repositories.POST_PostInCategories;
using Snack_NNem_BE.Repositories.POST_Post_Translators;
using Snack_NNem_BE.Repositories.POST_Posts;
using Snack_NNem_BE.Repositories.PRO_ComboInProductDetails;
using Snack_NNem_BE.Repositories.PRO_ComboInProducts;
using Snack_NNem_BE.Repositories.PRO_ComboInProduct_Translators;
using Snack_NNem_BE.Repositories.PRO_PromotionCampaigns;
using Snack_NNem_BE.Repositories.PRO_PromotionCampaign_Translators;
using Snack_NNem_BE.Repositories.PROD_Products;
using Snack_NNem_BE.Repositories.PRO_ProductInCategories;
using Snack_NNem_BE.Repositories.PRO_Product_Translators;
using Snack_NNem_BE.Repositories.SEO_Authors;
using Snack_NNem_BE.Repositories.SEO_Author_Translators;
using Snack_NNem_BE.Repositories.SSOAuthen;
using Snack_NNem_BE.Repositories.SSOUser;
using Snack_NNem_BE.Repositories.SYS_Languages;
using Snack_NNem_BE.Repositories.VOU_VoucherGroups;
using Snack_NNem_BE.Repositories.VOU_VoucherItems;
using Snack_NNem_BE.Repositories.VOU_VoucherUsedTransactions;
using Snack_NNem_BE.Services.CMS;
using Snack_NNem_BE.Services.WEB;
using System.Security.Claims;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(connectionString));
builder.Services.AddDatabaseDeveloperPageExceptionFilter();

// Add HttpContextAccessor for repository usage
builder.Services.AddHttpContextAccessor();

// register repository (Generic Base + SYS_Config + SSO)
builder.Services.AddScoped(typeof(IBaseRepository<>), typeof(BaseRepository<>));
builder.Services.AddScoped<ISYS_ConfigRepository, SYS_ConfigRepository>();
builder.Services.AddScoped<ICUS_CustomerContactRepository, CUS_CustomerContactRepository>();
builder.Services.AddScoped<ICUS_CustomerRepository, CUS_CustomerRepository>();
builder.Services.AddScoped<ICUS_CustomerPoint_TransactionRepository, CUS_CustomerPoint_TransactionRepository>();
builder.Services.AddScoped<IORD_OrderRepository, ORD_OrderRepository>();
builder.Services.AddScoped<IORD_OrderDetailRepository, ORD_OrderDetailRepository>();
builder.Services.AddScoped<IORD_PaymentRefRepository, ORD_PaymentRefRepository>();
builder.Services.AddScoped<ISYS_LanguageRepository, SYS_LanguageRepository>();
builder.Services.AddScoped<ICONF_WebsiteConfigRepository, CONF_WebsiteConfigRepository>();
builder.Services.AddScoped<ICONF_WebsiteConfig_TranslatorRepository, CONF_WebsiteConfig_TranslatorRepository>();
builder.Services.AddScoped<ICATE_PostCategoryRepository, CATE_PostCategoryRepository>();
builder.Services.AddScoped<ICATE_PostCategory_TranslatorRepository, CATE_PostCategory_TranslatorRepository>();
builder.Services.AddScoped<ICATE_ProductCategoryRepository, CATE_ProductCategoryRepository>();
builder.Services.AddScoped<ICATE_ProductCategory_TranslatorRepository, CATE_ProductCategory_TranslatorRepository>();
builder.Services.AddScoped<IPROD_ProductRepository, PROD_ProductRepository>();
builder.Services.AddScoped<IPRO_Product_TranslatorRepository, PRO_Product_TranslatorRepository>();
builder.Services.AddScoped<IPRO_ProductInCategoryRepository, PRO_ProductInCategoryRepository>();
builder.Services.AddScoped<IPOST_PostRepository, POST_PostRepository>();
builder.Services.AddScoped<IPOST_Post_TranslatorRepository, POST_Post_TranslatorRepository>();
builder.Services.AddScoped<IPOST_PostInCategoryRepository, POST_PostInCategoryRepository>();
builder.Services.AddScoped<ISEO_AuthorRepository, SEO_AuthorRepository>();
builder.Services.AddScoped<ISEO_Author_TranslatorRepository, SEO_Author_TranslatorRepository>();
builder.Services.AddScoped<IMENU_HeaderMenuRepository, MENU_HeaderMenuRepository>();
builder.Services.AddScoped<IMENU_HeaderMenu_TranslatorRepository, MENU_HeaderMenu_TranslatorRepository>();
builder.Services.AddScoped<IPRO_ComboInProductRepository, PRO_ComboInProductRepository>();
builder.Services.AddScoped<IPRO_ComboInProduct_TranslatorRepository, PRO_ComboInProduct_TranslatorRepository>();
builder.Services.AddScoped<IPRO_ComboInProductDetailRepository, PRO_ComboInProductDetailRepository>();
builder.Services.AddScoped<IFAB_FoodMenuRepository, FAB_FoodMenuRepository>();
builder.Services.AddScoped<IFAB_FoodMenu_TranslatorRepository, FAB_FoodMenu_TranslatorRepository>();
builder.Services.AddScoped<IFAB_FoodMenuDetailRepository, FAB_FoodMenuDetailRepository>();
builder.Services.AddScoped<IFAB_FoodMenuDetailService, FAB_FoodMenuDetailService>();
builder.Services.AddScoped<IPRO_PromotionCampaignRepository, PRO_PromotionCampaignRepository>();
builder.Services.AddScoped<IPRO_PromotionCampaign_TranslatorRepository, PRO_PromotionCampaign_TranslatorRepository>();
builder.Services.AddScoped<IPRO_PromotionCampaignService, PRO_PromotionCampaignService>();
builder.Services.AddScoped<IVOU_VoucherGroupRepository, VOU_VoucherGroupRepository>();
builder.Services.AddScoped<IVOU_VoucherItemRepository, VOU_VoucherItemRepository>();
builder.Services.AddScoped<IVOU_VoucherUsedTransactionRepository, VOU_VoucherUsedTransactionRepository>();
builder.Services.AddScoped<IVOU_VoucherGroupService, VOU_VoucherGroupService>();
builder.Services.AddScoped<ICONF_WebsiteConfigService, CONF_WebsiteConfigService>();
builder.Services.AddScoped<ISYS_LanguageService, SYS_LanguageService>();
builder.Services.AddScoped<ICATE_ProductCategoryService, CATE_ProductCategoryService>();
builder.Services.AddScoped<ICATE_PostCategoryService, CATE_PostCategoryService>();
builder.Services.AddScoped<IPROD_ProductService, PROD_ProductService>();
builder.Services.AddScoped<IPOST_PostService, POST_PostService>();
builder.Services.AddScoped<ISEO_AuthorService, SEO_AuthorService>();
builder.Services.AddScoped<ICONF_WebsiteConfig_TranslatorService, CONF_WebsiteConfig_TranslatorService>();
builder.Services.AddScoped<IMENU_HeaderMenuService, MENU_HeaderMenuService>();
builder.Services.AddScoped<IPRO_ComboInProductService, PRO_ComboInProductService>();
builder.Services.AddScoped<IFAB_FoodMenuService, FAB_FoodMenuService>();
builder.Services.AddScoped<IWebsiteCommonService, WebsiteCommonService>();
builder.Services.AddScoped<IMenuService, MenuService>();
builder.Services.AddHttpClient<IUploadService, UploadService>();

builder.Services.AddIdentity<ApplicationUser, IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();
builder.Services.AddControllersWithViews()
    .AddNewtonsoftJson();
builder.Services.AddRazorPages();

// Add CORS policy
// Lấy danh sách allowed origins từ configuration
var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>()
    ?? new[]
    {
        "https://iq_system.hndedu.com",
        "https://iq_app.hndedu.com",
        "https://iq_sys_api.hndedu.com",
        "http://localhost:3000",
        "https://localhost:3000",
        "http://localhost:3100",
        "http://localhost:5019"
    };

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.WithOrigins(allowedOrigins)
              .AllowAnyMethod()
              .AllowAnyHeader()
              .AllowCredentials(); // Cho phép credentials (cookies, auth headers)
    });
});

// Add HttpClient for Keycloak communication
builder.Services.AddHttpClient<ISSOAuthenRepository, SSOAuthenRepository>();
builder.Services.AddHttpClient<ISSOUserRepository, SSOUserRepository>();

// Add JWT Authentication
builder.Services.AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        })
        .AddJwtBearer(options =>
        {
            options.RequireHttpsMetadata = false; // For development only

            // .NET JWT configuration
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                ValidIssuer = builder.Configuration["Jwt:Issuer"],
                ValidAudience = builder.Configuration["Jwt:Audience"],
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:SecretKey"])),
                ClockSkew = TimeSpan.Zero,
                NameClaimType = ClaimTypes.NameIdentifier,
                RoleClaimType = ClaimTypes.Role
            };

            // Debug events
            options.Events = new JwtBearerEvents
            {
                OnAuthenticationFailed = context =>
                {
                    Console.WriteLine($"Authentication failed: {context.Exception.Message}");
                    return Task.CompletedTask;
                },
                OnTokenValidated = context =>
                {
                    Console.WriteLine("Token validated successfully");
                    return Task.CompletedTask;
                }
            };
        });

builder.Services.AddAuthorization();

// Add Swagger/OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "IQ System API",
        Version = "v1",
        Description = "API Documentation for IQ System",
        Contact = new Microsoft.OpenApi.Models.OpenApiContact
        {
            Name = "IQ System",
            Email = "support@iqsystem.com"
        }
    });

    // Add JWT Authentication to Swagger
    c.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme. Enter 'Bearer' [space] and then your token in the text input below.",
        Name = "Authorization",
        In = Microsoft.OpenApi.Models.ParameterLocation.Header,
        Type = Microsoft.OpenApi.Models.SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });

    c.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
    {
        {
            new Microsoft.OpenApi.Models.OpenApiSecurityScheme
            {
                Reference = new Microsoft.OpenApi.Models.OpenApiReference
                {
                    Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });

    // Include XML comments if available
    var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
    {
        c.IncludeXmlComments(xmlPath);
    }
});

var app = builder.Build();

// Log CORS configuration
var logger = app.Services.GetRequiredService<ILogger<Program>>();
logger.LogInformation("🔒 CORS configured with {Count} allowed origin(s):", allowedOrigins.Length);
foreach (var origin in allowedOrigins)
{
    logger.LogInformation("   ✅ {Origin}", origin);
}

// Ensure database is created and migrated
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    var migrationLogger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();

    try
    {
        migrationLogger.LogInformation("🔄 Starting database migration process...");

        // Log all available migrations from the assembly
        var allMigrations = context.Database.GetMigrations().ToList();
        migrationLogger.LogInformation("📋 Found {Count} migration(s) in assembly", allMigrations.Count);
        foreach (var migration in allMigrations)
        {
            migrationLogger.LogDebug("   - {MigrationId}", migration);
        }

        // Check current database state
        if (!context.Database.CanConnect())
        {
            migrationLogger.LogWarning("⚠️  Database does not exist. It will be created by migrations.");
        }
        else
        {
            // Get pending migrations
            var pendingMigrations = context.Database.GetPendingMigrations();
            var pendingList = pendingMigrations.ToList();

            if (pendingList.Any())
            {
                migrationLogger.LogInformation("📝 {Count} pending migration(s) will be applied:", pendingList.Count);
                foreach (var migration in pendingList)
                {
                    migrationLogger.LogInformation("   → {MigrationId}", migration);
                }
            }
            else
            {
                migrationLogger.LogInformation("✅ Database is up to date - no pending migrations");
            }
        }

        // Apply migrations (this will apply ALL pending migrations in order)
        migrationLogger.LogInformation("🔄 Applying migrations...");
        context.Database.Migrate();
        migrationLogger.LogInformation("✅ All database migrations applied successfully!");
    }
    catch (Exception ex)
    {
        migrationLogger.LogError(ex, "❌ Failed to apply database migrations");

        // In production, fail fast - don't use EnsureCreated as fallback
        if (app.Environment.IsProduction())
        {
            migrationLogger.LogCritical("💥 Application cannot start without successful migrations in Production environment");
            throw; // Re-throw to prevent app from starting
        }

        // In development, fallback to EnsureCreated
        migrationLogger.LogWarning("⚠️  Falling back to EnsureCreated() in Development mode");
        try
        {
            context.Database.EnsureCreated();
            migrationLogger.LogInformation("✅ Database created using EnsureCreated()");
        }
        catch (Exception ensureEx)
        {
            migrationLogger.LogError(ensureEx, "❌ Failed to create database");
            throw; // Fail if we can't even create the database
        }
    }
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}

// ⚠️ Tạm thời bật Swagger ở mọi môi trường (để tiện kiểm tra).
// Khi deploy production chính thức, có thể comment/bao điều kiện lại để tránh expose public.
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "IQ System API v1");
    c.RoutePrefix = "swagger"; // Swagger UI sẽ sẵn tại /swagger
    c.DisplayRequestDuration();
});

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// Enable CORS
app.UseCors();

app.UseAuthentication();
app.UseAuthorization();

// Map controllers với attribute routing
app.MapControllers();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
app.MapRazorPages();

// Health check endpoint
app.MapGet("/health", () => "Healthy");

app.Run();
