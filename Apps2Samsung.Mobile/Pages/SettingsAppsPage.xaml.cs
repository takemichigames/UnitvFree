using Microsoft.Extensions.DependencyInjection;

namespace Apps2Samsung.Mobile.Pages;

/// <summary>
/// Ajustes &gt; Personalização de aplicativos. Na Takemichi Store v1 não há
/// personalização de apps de terceiros (Jellyfin, TizenTube etc.): só os ícones
/// dos nossos apps.
/// </summary>
public partial class SettingsAppsPage : ContentPage
{
	public SettingsAppsPage()
	{
		InitializeComponent();
	}

	private async void OnAppIconsTapped(object? sender, TappedEventArgs e) =>
		await Navigation.PushAsync(IPlatformApplication.Current!.Services.GetRequiredService<AppIconsPage>());
}
