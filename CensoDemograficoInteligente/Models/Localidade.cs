using System.Text.Json.Serialization;

namespace CensoDemograficoInteligente.Models;

public class Estado
{
    [JsonPropertyName("id")] public int Id { get; set; }
    [JsonPropertyName("sigla")] public string Sigla { get; set; } = "";
    [JsonPropertyName("nome")] public string Nome { get; set; } = "";

    public override string ToString() => $"{Nome} ({Sigla})";
}

public class Municipio
{
    [JsonPropertyName("id")] public int Id { get; set; }
    [JsonPropertyName("nome")] public string Nome { get; set; } = "";

    public override string ToString() => Nome;
}
