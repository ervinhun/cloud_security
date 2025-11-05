


using Api;

using Api.Contracts;

using DataAccess;

using Microsoft.AspNetCore.Identity;

using Microsoft.EntityFrameworkCore;

using Scalar.AspNetCore;



var builder = WebApplication.CreateBuilder(args);



// Add services to the container.



builder.Services.AddControllers();

builder.Services.AddScoped<IS3Service, S3Service>();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi

builder.Services.AddOpenApi();



var connectionString = builder.Configuration.GetConnectionString("AppDb");

builder.Services.AddDbContext<AppDbContext>(options =>

    options

        .UseNpgsql(connectionString, b => b.MigrationsAssembly("Api"))

        .UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking)

);



builder

    .Services.AddOptionsWithValidateOnStart<S3Options>()

    .Bind(builder.Configuration.GetSection("S3"))

    .ValidateDataAnnotations();



builder.Services.AddAuthorization();







builder.Services.AddIdentityApiEndpoints<IdentityUser>()



    .AddRoles<IdentityRole>()



    .AddEntityFrameworkStores<AppDbContext>();



var app = builder.Build();



using (var scope = app.Services.CreateScope())



{



    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();



}







app.UsePathBase(new PathString("/api"));

app.MapIdentityApi<IdentityUser>();



// Configure the HTTP request pipeline.

if (app.Environment.IsDevelopment())

{

    app.MapOpenApi();

    app.MapScalarApiReference();

}



// app.UseHttpsRedirection();



app.UseAuthorization();



app.MapControllers();



app.Run();
