using CensoDemograficoInteligente.Models;
using CensoDemograficoInteligente.Services;

namespace CensoDemograficoInteligente.Views;

public partial class MainPage : ContentPage
{
    private readonly IbgeService _service = new();
    private List<Estado> _estados = new();
    private List<Municipio> _municipios = new();

    public MainPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (_estados.Count > 0) return;

        await ExecutarAsync(async () =>
        {
            _estados = await _service.GetEstadosAsync();
            PickerEstado.ItemsSource = _estados;
            LblStatus.Text = "Selecione um estado.";
        }, "Carregando estados...");
    }

    private async void OnEstadoChanged(object? sender, EventArgs e)
    {
        if (PickerEstado.SelectedItem is not Estado uf) return;

        await ExecutarAsync(async () =>
        {
            _municipios = await _service.GetMunicipiosAsync(uf.Id);
            PickerMunicipio.ItemsSource = _municipios;
            PickerMunicipio.SelectedIndex = -1;
            PickerMunicipio.IsEnabled = true;

            // consulta encadeada: ID do estado -> API de Nomes
            await CarregarNomesAsync(uf.Id, uf.Nome);
        }, "Consultando...");
    }

    private async void OnMunicipioChanged(object? sender, EventArgs e)
    {
        if (PickerMunicipio.SelectedItem is not Municipio m) return;
        await ExecutarAsync(() => CarregarNomesAsync(m.Id, m.Nome), "Consultando...");
    }

    private async Task CarregarNomesAsync(int id, string nomeLocal)
    {
        var dados = await _service.GetNomesAsync(id);

        ListaHomens.ItemsSource = dados.Homens;
        ListaMulheres.ItemsSource = dados.Mulheres;
        ListaSobrenomes.ItemsSource = dados.Sobrenomes;

        var total = dados.Homens.Count + dados.Mulheres.Count + dados.Sobrenomes.Count;
        LblStatus.Text = total == 0
            ? $"Sem dados para {nomeLocal}."
            : $"Resultados: {nomeLocal}";
    }

    private async Task ExecutarAsync(Func<Task> acao, string mensagem)
    {
        try
        {
            Loading.IsRunning = true;
            LblStatus.Text = mensagem;
            await acao();
        }
        catch (Exception ex)
        {
            LblStatus.Text = "Erro ao acessar a API do IBGE.";
            await DisplayAlert("Erro", ex.Message, "OK");
        }
        finally
        {
            Loading.IsRunning = false;
        }
    }
}
