using Apps2Samsung.Catalog;
using Apps2Samsung.Models;
using Microsoft.Maui.Storage;

namespace Apps2Samsung.Mobile.Catalog;

/// <summary>
/// Catálogo da TAKEMICHI STORE (by Takemichi Games).
///
/// Decisão do dono do projeto: a loja lista SOMENTE os nossos apps, mais a opção de o
/// usuário instalar o próprio arquivo .wgt/.tpk (na tela Instalar). Nada do catálogo da
/// comunidade do Apps2Samsung entra aqui — por isso esta classe não busca manifesto
/// remoto, não lê fontes do usuário e não consulta releases de terceiros.
///
/// Quando um app nosso tiver download hospedado (URL pública real), basta preencher
/// <see cref="Asset.DownloadUrl"/> do item correspondente em <see cref="OurApps"/>.
/// </summary>
public sealed class CatalogService
{
	/// <summary>
	/// Mantido apenas para compatibilidade com páginas internas não expostas na v1
	/// (fontes/repositórios do usuário). Não é consultado pelo catálogo da loja.
	/// </summary>
	public Apps2Samsung.Catalog.Repositories.SignedRepositories Repositories { get; }

	public CatalogService(HttpClient http, ResolvedCatalogService resolvedCatalog, DownloadStatsService downloadStats)
	{
		// Parâmetros mantidos pela assinatura original (DI); o catálogo nosso é local.
		_ = resolvedCatalog;
		_ = downloadStats;
		Repositories = new Apps2Samsung.Catalog.Repositories.SignedRepositories(http, Path.Combine(FileSystem.AppDataDirectory, "repositories"));
	}

	/// <summary>Sem "info view" de terceiros na Takemichi Store: resultado vazio.</summary>
	public Task<BuildInfoResult> LoadBuildInfoAsync()
		=> Task.FromResult(new BuildInfoResult(Array.Empty<BuildInfoItem>(), Array.Empty<BuildInfoItem>()));

	/// <summary>O catálogo mais quantos provedores falharam (aqui: nenhum, é local).</summary>
	public sealed record CatalogResult(IReadOnlyList<GitHubRelease> Releases, int Failed, int Total,
		IReadOnlyList<CommunityCatalogRemoved>? Removed = null, DateTimeOffset? SavedAt = null);

	/// <summary>Os apps da Takemichi Games, na ordem da vitrine (VIVA TV primeiro).</summary>
	public static IReadOnlyList<GitHubRelease> OurApps() => new List<GitHubRelease>
	{
		new()
		{
			Name = "VIVA TV",
			TagName = "v5.1.9",
			Category = AppCategories.Takemichi,
			Author = "Takemichi Games",
			Description =
				"TV ao vivo brasileira da Takemichi Games para Samsung Smart TV (Tizen): " +
				"47 canais com guia de programação (EPG), player em tela cheia e navegação " +
				"pelo controle remoto ou teclado. " +
				"Nesta versão o download direto ainda não está hospedado: instale pelo " +
				"arquivo .tpk em \"Instalar arquivo\" ou peça o pacote no grupo do Telegram " +
				"(t.me/takemichistore).",
			// Sem Asset com DownloadUrl por enquanto: não existe URL pública real do
			// pacote. A folha do app mostra a descrição e o botão de instalar fica
			// desativado; o fluxo que funciona é o "Instalar arquivo .wgt/.tpk".
			Assets = new List<Asset>(),
		},
	};

	/// <summary>Carrega o catálogo da loja: só os nossos apps, sem rede.</summary>
	public Task<CatalogResult> LoadReleasesAsync()
	{
		var apps = OurApps();
		return Task.FromResult(new CatalogResult(apps, Failed: 0, Total: apps.Count));
	}

	/// <summary>
	/// Manifesto vazio de propósito: nenhum provedor de terceiros é consultado.
	/// (A assinatura é mantida porque páginas internas ainda a chamam.)
	/// </summary>
	public Task<ProviderManifest> GetManifestAsync()
		=> Task.FromResult(new ProviderManifest());
}
