    using MelekProject.API.Contexts;
    using MelekProject.API.Services;
    using Microsoft.EntityFrameworkCore;
    using FluentValidation;
    using FluentValidation.AspNetCore;
    using Microsoft.OpenApi.Models;
    using TableComponent.Extensions;
    using FilterComponent.Services;

    var builder = WebApplication.CreateBuilder(args);

    builder.Services.AddControllers();
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen(c =>
    {
        c.SwaggerDoc("v1", new OpenApiInfo
        {
            Title = "AutoAPI",
            Version = "v1",
            Description = "Automatic Entity Generator API"
        });
    });

    builder.Services.AddHttpClient();
    builder.Services.AddDbContext<AppDbContext>(opt =>
    {
        opt.UseSqlServer(builder.Configuration.GetConnectionString("MSSQL"));
        opt.UseSqlServer(b => b.MigrationsHistoryTable("__EFMigrationsHistory", "melek_b74d"));
    });

    
    builder.Services.AddFluentValidationAutoValidation();
    builder.Services.AddValidatorsFromAssemblyContaining<Program>();

    builder.Services.AddScoped<MelekService>();
    builder.Services.AddHttpContextAccessor();
    builder.Services.AddScoped<DbContext, AppDbContext>();
    builder.Services.AddScoped<EntitySetProvider>();
    builder.Services.AddScoped<GetQueryHelper>();

    builder.RegisterFilterComponent("MongoDb");

    var app = builder.Build();

    app.UseSwagger(c =>
    {
        c.OpenApiVersion = Microsoft.OpenApi.OpenApiSpecVersion.OpenApi2_0;
    });
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("v1/swagger.json", "AutoAPI v1");
        c.RoutePrefix = "swagger";
    });

    app.UseHttpsRedirection();
    app.UseAuthorization();
    app.MapControllers();

    app.Run();