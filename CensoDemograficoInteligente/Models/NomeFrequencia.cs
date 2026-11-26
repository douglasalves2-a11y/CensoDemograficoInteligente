namespace CensoDemograficoInteligente.Models;

public class NomeFrequencia
{
    public int Posicao { get; set; }
    public string Nome { get; set; } = "";
    public long Frequencia { get; set; }
    public string FrequenciaTexto => Frequencia > 0 ? Frequencia.ToString("N0") : "-";
}

public class NomesLocalidade
{
    public List<NomeFrequencia> Homens { get; set; } = new();
    public List<NomeFrequencia> Mulheres { get; set; } = new();
    public List<NomeFrequencia> Sobrenomes { get; set; } = new();
}
