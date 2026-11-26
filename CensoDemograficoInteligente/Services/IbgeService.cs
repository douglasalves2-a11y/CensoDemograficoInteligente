using System.Net.Http.Json;
using CensoDemograficoInteligente.Models;

namespace CensoDemograficoInteligente.Services;

public class IbgeService
{
    private readonly HttpClient _http = new()
    {
        BaseAddress = new Uri("https://servicodados.ibge.gov.br/"),
        Timeout = TimeSpan.FromSeconds(30)
    };

    // Endpoint 1 - Localidades
    public async Task<List<Estado>> GetEstadosAsync() =>
        await _http.GetFromJsonAsync<List<Estado>>("api/v1/localidades/estados?orderBy=nome")
        ?? new();

    public async Task<List<Municipio>> GetMunicipiosAsync(int estadoId) =>
        await _http.GetFromJsonAsync<List<Municipio>>(
            $"api/v1/localidades/estados/{estadoId}/municipios?orderBy=nome")
        ?? new();

    // Endpoint 2 - Nomes (Censo 2022) usando o id da localidade
    public async Task<NomesLocalidade> GetNomesAsync(int localidadeId)
    {
        var resp = await _http.GetFromJsonAsync<NomesResponse>(
            $"api/v3/nomes/2022/localidade/{localidadeId}") ?? new NomesResponse();

        return new NomesLocalidade
        {
            Homens = Mapear(resp.Homens),
            Mulheres = Mapear(resp.Mulheres),
            Sobrenomes = Mapear(resp.Sobrenomes)
        };
    }

    private static List<NomeFrequencia> Mapear(List<NomeItem>? itens) =>
        (itens ?? new List<NomeItem>())
            .Select((n, i) => new NomeFrequencia
            {
                Posicao = i + 1,
                Nome = Capitalizar(n.Nome),
                Frequencia = n.Frequencia
            })
            .ToList();

    private static string Capitalizar(string texto) =>
        string.IsNullOrWhiteSpace(texto)
            ? texto
            : char.ToUpperInvariant(texto[0]) + texto[1..].ToLowerInvariant();
}
