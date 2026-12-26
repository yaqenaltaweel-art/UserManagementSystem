using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using Scalar.AspNetCore;
using UserManagement.Service;
var builder = WebApplication.CreateBuilder(args);
UserManagement.Data.DependencyInjection.RegisterServices(builder.Services, builder.Configuration);
UserManagement.Repository.DependencyInjection.RegisterServices(builder.Services);
UserManagement.Service.DependencyInjection.RegisterServices(builder.Services, builder.Configuration);
UserManagement.API.DependencyInjection.RegisterServices(builder.Services, builder.Configuration);
var app = builder.Build();
if (app.Environment.IsDevelopment())
{
    app.UseSwagger(options => options.RouteTemplate = "openapi/{documentName}.json");
    app.MapScalarApiReference().AllowAnonymous();
}
app.UseHttpsRedirection();
app.Use(async (context, next) =>
{
    try
    {
        await next(context);
    }
    catch (ServiceException error)
    {
        context.Response.StatusCode = error.Status;
        await context.Response.WriteAsJsonAsync(new { message = error.Message });
    }
    catch (DbUpdateException error) when (error.InnerException is SqlException sql && (sql.Number == 2601 || sql.Number == 2627))
    {
        context.Response.StatusCode = 409;
        await context.Response.WriteAsJsonAsync(new { message = "Duplicate value" });
    }
});
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
using (var scope = app.Services.CreateScope())
{
    await scope.ServiceProvider.GetRequiredService<SeedData>().Initialize();
}
app.Run();
