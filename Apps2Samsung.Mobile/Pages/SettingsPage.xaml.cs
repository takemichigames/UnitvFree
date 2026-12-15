using Apps2Samsung.Helpers.Core;
using Apps2Samsung.Mobile.Controls;
using Apps2Samsung.Mobile.Localization;
using Apps2Samsung.Mobile.Resources.Styles;
using Apps2Samsung.Mobile.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Maui.ApplicationModel;

namespace Apps2Samsung.Mobile.Pages;

/// <summary>
/// The Settings hub (#755): the update card and Beta toggle, then a row per area that pushes its own
/// page. The pages themselves hold the settings; this one only summarises them.
/// </summary>
public partial class SettingsPage : ContentPage
{
	private bool _loaded;

	public SettingsPage()
	{
		InitializeComponent();
		AppVersionLabel.Text = $"{L10n.Get("lblVersion")} {AppInfo.Current.VersionString}";
		// Shows the app version (ApplicationDisplayVersion), so it stays in sync with the build.
		VersionLabel.Text = $"v{AppInfo.Current.VersionString}";
	}

	protected override void OnAppearing()
	{
		base.OnAppearing();

		// Load current values without firing the change handlers; a sub-page may have changed them.
		_loaded = false;
		InstallingSummary.Text = CertificateName(MobileSettings.CertificatePreference);
		LanguageSummary.Text = L10n.GetDisplayName(L10n.CurrentLanguage);
		ShowUpdateState();
		try { BackupDot.IsVisible = Apps2Samsung.Certificate.CertificateBackups.Status() is { Profiles.Count: > 0, AllBackedUp: false }; }
		catch { BackupDot.IsVisible = false; }
		_loaded = true;
	}

	/// <summary>The certificate choice as the Installing page's switch names it, with "Tizen" in
	/// front when the Tizen certificate is chosen (#988).</summary>
	internal static string CertificateName(string preference)
	{
		var level = preference == MobileSettings.CertificatePreferenceAuto ? L10n.Get("lblCertificateAutomatic") : preference;
		return MobileSettings.UsesTizenCertificate ? $"{L10n.Get("lblCertificateTizen")} \u00b7 {level}" : level;
	}

	// Sem auto-update na v1: novidades são divulgadas no grupo do Telegram.
	private void ShowUpdateState()
	{
		UpdateStateLabel.Text = "Novidades no grupo do Telegram";
		UpdateDot.IsVisible = false;
	}

	private async void OnInstallingTapped(object? sender, TappedEventArgs e) => await Navigation.PushAsync(new SettingsInstallPage());

	private async void OnAppsTapped(object? sender, TappedEventArgs e) => await Navigation.PushAsync(new SettingsAppsPage());

	private async void OnLanguageTapped(object? sender, TappedEventArgs e) => await Navigation.PushAsync(new SettingsLanguagePage());

	private async void OnBackupTapped(object? sender, TappedEventArgs e) => await Navigation.PushAsync(new SettingsBackupPage());

	private async void OnAdvancedTapped(object? sender, TappedEventArgs e) => await Navigation.PushAsync(new SettingsAdvancedPage());

	// The Contribute rows (#820): the row's CommandParameter names the page. Add an app opens
	// the form first; it sends the user on to GitHub itself.
	private async void OnLinkTapped(object? sender, TappedEventArgs e)
	{
		var url = e.Parameter switch
		{
			"telegram" => Constants.Links.Telegram,
			"code" => Constants.Links.SourceCode,
			_ => null,
		};
		if (url is not null)
			await LinkOpener.OpenAsync(url);
	}
}
