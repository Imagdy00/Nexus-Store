using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Nexus.API.Errors;
using Nexus.API.Helpers;
using Nexus.API.Middleware;
using Nexus.Domain.Entities;
using Nexus.Domain.Interfaces;
using Nexus.Infrastructure.Data;
using Nexus.Infrastructure.Repositories;
using Nexus.Infrastructure.Services;
using StackExchange.Redis;
using Serilog;
using System.Text;
Log.Logger = new LoggerConfiguration()
.MinimumLevel.Information()
.WriteTo.Console()
.WriteTo.File("Logs/nexus-log-.txt", rollingInterval: RollingInterval.Day)
.CreateLogger();
try
{
    Log.Information("Nexus API is starting up..."); var builder = WebApplication.CreateBuilder(args);

    builder.Host.UseSerilog();

    builder.Services.AddControllers().ConfigureApiBehaviorOptions(options =>
    {
        options.InvalidModelStateResponseFactory = actionContext =>
        {
            var errors = actionContext.ModelState
                .Where(e => e.Value!.Errors.Count > 0)
                .SelectMany(x => x.Value!.Errors)
                .Select(x => x.ErrorMessage).ToArray();

            var errorResponse = new ApiValidationErrorResponse { Errors = errors };
            return new BadRequestObjectResult(errorResponse);
        };
    });

    builder.Services.AddEndpointsApiExplorer();

    builder.Services.AddSwaggerGen(c =>
    {
        var securitySchema = new OpenApiSecurityScheme
        {
            Description = "JWT Auth Bearer Scheme",
            Name = "Authorization",
            In = ParameterLocation.Header,
            Type = SecuritySchemeType.Http,
            Scheme = "Bearer",
            Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
        };
        c.AddSecurityDefinition("Bearer", securitySchema);
        var securityRequirement = new OpenApiSecurityRequirement { { securitySchema, new[] { "Bearer" } } };
        c.AddSecurityRequirement(securityRequirement);
    });

    // 1. قواعد البيانات
    builder.Services.AddDbContext<StoreContext>(options =>
        options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

    builder.Services.AddDbContext<AppIdentityDbContext>(options =>
        options.UseSqlServer(builder.Configuration.GetConnectionString("IdentityConnection")));

    builder.Services.AddSingleton<IConnectionMultiplexer>(c =>
    {
        var options = ConfigurationOptions.Parse(builder.Configuration.GetConnectionString("Redis")!, true);
        return ConnectionMultiplexer.Connect(options);
    });

    // 2. تسجيل الخدمات (Services)
    builder.Services.AddSingleton<IResponseCacheService, ResponseCacheService>();
    builder.Services.AddScoped<IPaymentService, PaymentService>();
    builder.Services.AddScoped<ITokenService, TokenService>();
    builder.Services.AddScoped<IOrderService, OrderService>();

    // التعديل هنا: تسجيل خدمة رفع الصور
    builder.Services.AddScoped<IPhotoService, PhotoService>();

    // 3. تسجيل الـ Repositories والـ Unit of Work
    builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
    builder.Services.AddScoped<IBasketRepository, BasketRepository>();
    builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

    builder.Services.AddAutoMapper(cfg => { cfg.AddProfile<MappingProfiles>(); });
    builder.Services.AddScoped<ProductUrlResolver>();
    builder.Services.AddScoped<OrderItemUrlResolver>();




    builder.Services.AddScoped<IEmailService, EmailService>();




    // 4. إعداد Identity (مع التعديل الجوهري للـ Roles)
    builder.Services.AddIdentityCore<AppUser>(opt =>
    {
        opt.Password.RequireNonAlphanumeric = false;
        opt.Password.RequiredLength = 6;
    })
    .AddRoles<IdentityRole>() // مهم جداً لدعم الأدوار (Admin/Member)
    .AddRoleManager<RoleManager<IdentityRole>>() // مهم لإدارة الأدوار
    .AddEntityFrameworkStores<AppIdentityDbContext>()
    .AddSignInManager<SignInManager<AppUser>>();

    // 5. إعداد الـ Authentication
    builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
        .AddJwtBearer(options =>
        {
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Token:Key"]!)),
                ValidIssuer = builder.Configuration["Token:Issuer"],
                ValidateIssuer = true,
                ValidateAudience = false
            };
        });

    builder.Services.AddCors(opt =>
    {
        opt.AddPolicy("CorsPolicy", policy =>
        {
            policy.AllowAnyHeader().AllowAnyMethod().AllowAnyOrigin();
        });
    });

    var app = builder.Build();

    app.UseMiddleware<ExceptionMiddleware>();
    app.UseSerilogRequestLogging();

    if (app.Environment.IsDevelopment())
    {
        app.UseSwagger();
        app.UseSwaggerUI();
    }

    app.UseStatusCodePagesWithReExecute("/errors/{0}");
    app.UseStaticFiles();
    app.UseCors("CorsPolicy");
    app.UseAuthentication();
    app.UseAuthorization();
    app.MapControllers();

    // 6. تشغيل المايجريشن والـ Seeding مع إضافة يوزر الأدمن
    using (var scope = app.Services.CreateScope())
    {
        var services = scope.ServiceProvider;
        try
        {
            var storeContext = services.GetRequiredService<StoreContext>();
            await storeContext.Database.MigrateAsync();
            await StoreContextSeed.SeedAsync(storeContext);

            var identityContext = services.GetRequiredService<AppIdentityDbContext>();
            // استخراج مدراء الهوية عشان نبعتهم للـ Seed
            var userManager = services.GetRequiredService<UserManager<AppUser>>();
            var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();

            await identityContext.Database.MigrateAsync();

            // السطر ده هو اللي هيكريت لك يوزر الـ Admin والباسورد بتاعته
            await AppIdentityDbContextSeed.SeedUsersAsync(userManager, roleManager);
        }
        catch (Exception ex)
        {
            Log.Error(ex, "An error occurred during migration/seeding");
        }
    }

    app.Run();
}

catch (Exception ex)
{
    Log.Fatal(ex, "The application failed to start correctly!");
}
finally
{
    Log.CloseAndFlush();
}