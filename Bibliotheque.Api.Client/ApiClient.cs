using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Bibliotheque.Api.Controllers.Contracts;
using Bibliotheque.Domain;

namespace Bibliotheque.Api.Client
{
    public class ApiClient
    {
        private readonly HttpClient _client;
        private readonly JsonSerializerOptions _jsonSerializerOptions;

        public ApiClient(HttpClient client, JsonSerializerOptions jsonSerializerOptions)
        {
            _client = client;
            _jsonSerializerOptions = jsonSerializerOptions;
        }

        public async Task<IEnumerable<Livre>> GetLivresAsync(CancellationToken token)
        {
            var response = await GetAsync("Livres", token);
            response.EnsureSuccessStatusCode();

            var contracts = await JsonSerializer.DeserializeAsync<LivreOutputContract[]>(
                await response.Content.ReadAsStreamAsync(token),
                _jsonSerializerOptions,
                cancellationToken: token
            );

            if (contracts is null) 
                throw new FormatException($"Cannot deserialize response body to {typeof(LivreOutputContract[])}");

            return contracts.Select(contract => new Livre(
                contract.ISBN13, 
                contract.Titre, 
                contract.Auteur, 
                contract.DatePublication, 
                contract.Resume, 
                Genre.Parse(contract.Genre)));
        }

        public async Task<Livre?> GetLivreAsync(ulong isbn13, CancellationToken token)
        {
            var response = await GetAsync($"Livres/{isbn13}", token);
            if (response.StatusCode == HttpStatusCode.NotFound) return null;

            response.EnsureSuccessStatusCode();

            var contract = await JsonSerializer.DeserializeAsync<LivreOutputContract>(
                await response.Content.ReadAsStreamAsync(token),
                _jsonSerializerOptions,
                cancellationToken: token
            );

            if (contract is null) 
                throw new FormatException($"Cannot deserialize response body to {typeof(LivreOutputContract)}");

            return new Livre(
                contract.ISBN13, 
                contract.Titre, 
                contract.Auteur, 
                contract.DatePublication, 
                contract.Resume, 
                Genre.Parse(contract.Genre));
        }

        /// <summary>
        /// Insère le livre, quitte à remplacer l'existant.
        /// </summary>
        /// <returns>true if added, false if replaced</returns>
        public async Task<bool> PutLivreAsync(Livre livre, CancellationToken token)
        {
            var putResponse = await PutAsync(
                $"Livres/{livre.ISBN13}", 
                new LivreInputDataContract(
                    livre.Titre, 
                    livre.Auteur, 
                    livre.DatePublication, 
                    livre.Résumé, 
                    livre.Genre.ToString()), 
                token);

            return putResponse.StatusCode switch
            {
                HttpStatusCode.Accepted => false,
                HttpStatusCode.Created => true,
                _ => throw new HttpRequestException(
                    $"Expected 201 - Created or 202 - Accepted, got {putResponse.StatusCode}")
            };
        }

        public async Task DeleteLivreAsync(ulong isbn13, CancellationToken token)
        {
            var response = await DeleteAsync($"Livres/{isbn13}", token);

            if (response.StatusCode != HttpStatusCode.NoContent) 
                throw new HttpRequestException($"Expected 204 - NoContent. Got {response.StatusCode}.");
        }

        private Task<HttpResponseMessage> GetAsync(string uri, CancellationToken token) 
            => _client.GetAsync(new Uri(uri, UriKind.Relative), token);

        private Task<HttpResponseMessage> DeleteAsync(string uri, CancellationToken token) 
            => _client.DeleteAsync(new Uri(uri, UriKind.Relative), token);

        private async Task<HttpResponseMessage> PutAsync<TMessage>(string uri, TMessage bodyToSerialize, CancellationToken token) =>
            await _client.PutAsJsonAsync(
                new Uri(uri, UriKind.Relative), 
                bodyToSerialize,
                _jsonSerializerOptions,
                token);
    }
}
