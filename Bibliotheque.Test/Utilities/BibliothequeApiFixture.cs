using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Bibliotheque.Adapter.EntityFramework;
using Bibliotheque.Api.Abstractions.Repositories;
using Bibliotheque.Domain;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Bibliotheque.Test.Utilities;

internal class BibliothequeApiFixture
{
    private readonly WebApplicationFactory<Program> _factory;

    public BibliothequeApiFixture()
    {
        var databaseName = Guid.NewGuid().ToString();

        _factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            builder.ConfigureTestServices(services =>
            {
                services.AddExceptionHandler<XUnitConsoleExceptionHandler>();
                services.AddProblemDetails();

                services.AddEntityFrameworkRepositories(options =>
                    options.UseInMemoryDatabase(databaseName));
            });
        });
    }

    internal JsonSerializerOptions JsonSerializerOptions => _factory.Services.GetRequiredService<JsonSerializerOptions>();

    public TService GetService<TService>(bool scoped = false) where TService : notnull
    {
        var serviceProvider = scoped ? _factory.Services.CreateScope().ServiceProvider : _factory.Services;
        return serviceProvider.GetRequiredService<TService>();
    }

    public Task<HttpResponseMessage> GetAsync(string uri) 
        => _factory.CreateDefaultClient().GetAsync(new Uri(uri, UriKind.Relative), TestContext.Current.CancellationToken);

    public Task<HttpResponseMessage> DeleteAsync(string uri) 
        => _factory.CreateDefaultClient().DeleteAsync(new Uri(uri, UriKind.Relative), TestContext.Current.CancellationToken);

    public async Task<HttpResponseMessage> PutAsync<TMessage>(string uri, TMessage bodyToSerialize)
    {
        var bytes = JsonSerializer.SerializeToUtf8Bytes(bodyToSerialize, JsonSerializerOptions);

         var content = new ByteArrayContent(bytes)
         {
             Headers =
             {
                 ContentType = new MediaTypeHeaderValue("application/json", Encoding.UTF8.WebName)
             }
         };

         TestContext.Current.TestOutputHelper!.WriteLine(Encoding.UTF8.GetString(bytes));

        return await _factory.CreateDefaultClient().PutAsync(
            new Uri(uri, UriKind.Relative), 
            content,
            TestContext.Current.CancellationToken);
    }

    public async Task SimulerPrésenceLivresAsync(params Livre[] livres)
    {
        using var scope = _factory.Services.CreateScope();
        var repository = scope.ServiceProvider.GetRequiredService<ILivreRepository>();

        await Task.WhenAll(livres.Select(livre =>
            repository.AddOrReplaceAsync(livre, TestContext.Current.CancellationToken)));
    }

    private class XUnitConsoleExceptionHandler : IExceptionHandler
    {
        public ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            TestContext.Current.TestOutputHelper!.WriteLine(exception.ToString());

            return ValueTask.FromResult(false);
        }
    }
}