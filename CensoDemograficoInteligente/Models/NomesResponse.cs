using System.Text.Json.Serialization;

namespace CensoDemograficoInteligente.Models;

// Mapeia o JSON da API: { "localidade": 3170701, "mulheres": [...], "homens": [...], "sobrenomes": [...] }
public class NomesResponse
{
    [JsonPropertyName("localidade")] public int Localidade { get; set; }
    [JsonPropertyName("homens")] public List<NomeItem>? Homens { get; set; }
    [JsonPropertyName("mulheres")] public List<NomeItem>? Mulheres { get; set; }
    [JsonPropertyName("sobrenomes")] public List<NomeItem>? Sobrenomes { get; set; }
}

public class NomeItem
{
    [JsonPropertyName("nome")] public string Nome { get; set; } = "";
    [JsonPropertyName("frequencia")] public long Frequencia { get; set; }
}
