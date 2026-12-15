using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Storage;

namespace Apps2Samsung.Mobile.Pages;

public partial class InstallCompletePage : ContentPage
{
	private const string TelegramUrl = "https://t.me/takemichistore";

	/// <param name="note">One more line under the message, such as why the app went in as a separate
	/// app (#1028); null for none.</param>
	public InstallCompletePage(string appName, string? note = null)
	{
		InitializeComponent();
		MessageLabel.Text = $"{appName} foi instalado com sucesso!";
		NoteLabel.Text = note;
		NoteLabel.IsVisible = !string.IsNullOrWhiteSpace(note);

	}

	private async void OnTelegramClicked(object? sender, EventArgs e)
	{
		try { await Launcher.OpenAsync(TelegramUrl); }
		catch { /* no browser / cancelled */ }
		await Navigation.PopModalAsync();
	}

	private async void OnCloseClicked(object? sender, EventArgs e) =>
		await Navigation.PopModalAsync();
}
