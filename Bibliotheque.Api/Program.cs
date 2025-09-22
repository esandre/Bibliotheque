using Bibliotheque.Api;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Bibliotheque.Adapter.EntityFramework;
using Bibliotheque.Api.Ports;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers().AddJsonOptions(jsonOptions =>
{
    jsonOptions.JsonSerializerOptions.SetBibliothequeApiJsonSerializerOptions();
});

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi().AddMvc();

builder.Services.Configure<ApiBehaviorOptions>(options => options.SuppressInferBindingSourcesForParameters = true);

builder.Services.AddSingleton(ctx => ctx.GetRequiredService<IOptions<JsonOptions>>().Value.JsonSerializerOptions);

builder.Services.AddEntityFrameworkRepositories(builder.Configuration);

var config = builder.Configuration;

builder.Services.AddCors(options =>
{
    options.AddPolicy("ForUI",
        policy =>
        {
            foreach (var url in config["UserInterfaceUris"]!.Split(";"))
            {
                policy.WithOrigins(url)
                    .AllowAnyHeader()
                    .AllowAnyMethod();
            }
        });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseDeveloperExceptionPage();
}

app.UseCors("ForUI");

await app.Services.EnsureDatabaseCreatedAsync(app.Lifetime.ApplicationStopping);

app.UseHttpsRedirection();

app.UseMiddleware<ExceptionMiddleware>();

app.UseAuthorization();

app.MapControllers();

await app.RunAsync();