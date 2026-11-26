# Censo Demográfico Inteligente – Nomes mais comuns por localidade (Censo 2022)

Aplicativo **.NET MAUI** que consome, de forma encadeada, duas APIs públicas do IBGE para mostrar os **nomes mais comuns de homens e mulheres, além dos sobrenomes**, de um estado ou município brasileiro.

Atividade da disciplina de Tecnologias Móveis – UNIS (Centro Universitário do Sul de Minas) – Análise e Desenvolvimento de Sistemas.

## 👥 Integrantes

- Douglas Henrique Alves

  
"O vídeo mostra uma simulação do funcionamento, porque o emulador Android não iniciou no meu notebook. O código completo está no repositório e compila."
## 🔗 Fluxo (consulta encadeada)

1. Ao iniciar, o app consulta a **API de Localidades** e popula o Picker de **Estados**.
2. Ao escolher um estado, carrega os **Municípios** dele no segundo Picker e já consulta os nomes do estado.
3. Ao escolher um município, consulta os nomes do município.
4. Cada consulta usa o `id` da localidade na **API de Nomes (Censo 2022)**.
5. O JSON é processado e exibido em três listas: **Homens**, **Mulheres** e **Sobrenomes**.

## 🌐 APIs utilizadas

| API | Endpoint |
|---|---|
| Estados | `https://servicodados.ibge.gov.br/api/v1/localidades/estados` |
| Municípios por estado | `https://servicodados.ibge.gov.br/api/v1/localidades/estados/{id}/municipios` |
| Nomes (Censo 2022) | `https://servicodados.ibge.gov.br/api/v3/nomes/2022/localidade/{id_localidade}` |

Documentação: https://servicodados.ibge.gov.br/api/docs

## 🏗️ Arquitetura em camadas

```
CensoDemograficoInteligente/
├── Models/      Localidade.cs, NomeFrequencia.cs
├── Services/    IbgeService.cs  (HttpClient + JSON)
├── Views/       MainPage.xaml / MainPage.xaml.cs  (Picker + CollectionView)
├── Platforms/Android/
├── App.xaml / AppShell.xaml / MauiProgram.cs
```

| Camada | Responsabilidade |
|---|---|
| Apresentação (Views) | `Picker`, `CollectionView`, indicador de carregamento |
| Serviços (Services) | Requisições HTTP e desserialização JSON das APIs do IBGE |
| Modelos (Models) | Classes que representam os dados (Estado, Município, Nome, Frequência) |

## ⚙️ Pré-requisitos

- Visual Studio 2022 (17.8+) com a carga **Desenvolvimento de aplicativos móveis com .NET**
- .NET SDK compatível e workload MAUI (`dotnet workload install maui`)
- Emulador Android (API 34, por exemplo) ou dispositivo físico
- Internet (as APIs são consumidas em tempo real)

## ▶️ Como executar

1. `git clone https://github.com/douglasalves2-a11y/Censo-Demogr-fico-Inteligente.git`
2. Abra `CensoDemograficoInteligente.sln` no Visual Studio.
3. Selecione um emulador Android como destino de depuração.
4. Pressione **F5**.

Pelo terminal: `dotnet build CensoDemograficoInteligente/CensoDemograficoInteligente.csproj -t:Run -f net8.0-android`

## 📱 Como usar

1. Aguarde carregar a lista de estados.
2. Selecione um **estado** – as listas aparecem automaticamente.
3. (Opcional) Selecione um **município**.

## ⚠️ Observações

- O IBGE não divulga resultados quando há poucas ocorrências, então algumas localidades podem vir com poucos dados.
- O app mostra mensagem de erro se a API estiver indisponível ou sem internet.

## 🎥 Vídeo de demonstração

[Link do vídeo](COLE_O_LINK_AQUI)
