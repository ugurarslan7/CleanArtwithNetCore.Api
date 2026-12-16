using Apı.Filters;
using Persistence.Extensions;
using Application.Extensions;
using Microsoft.Extensions.DependencyInjection;
using Apı.ExceptionHandlers;
using Apı.Extensions;
using Bus;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddControllerWithFiltersExt().AddSwaggerGenExt().AddExceptionHandlerExtensionsExt();

builder.Services.AddRepositories(builder.Configuration).AddServices(builder.Configuration).
    AddBusExt(builder.Configuration);

builder.Services.AddJwtAuthenticationExt(builder.Configuration, builder.Environment);

var app = builder.Build();

app.UseExceptionHandler(p => { });

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwaggerExt();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
