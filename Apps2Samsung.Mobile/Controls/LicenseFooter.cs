using Apps2Samsung.Helpers.Core;
using Apps2Samsung.Mobile.Localization;

namespace Apps2Samsung.Mobile.Controls;

/// <summary>
/// The licence line closing the Install tab and Settings (#820): the licence label opens the licence,
/// the name opens the website.
/// </summary>
public sealed class LicenseFooter : Label
{
	public LicenseFooter()
	{
		HorizontalOptions = LayoutOptions.Center;
		HorizontalTextAlignment = TextAlignment.Center;
		FontSize = 11;
		Opacity = 0.55;
		FormattedText = new FormattedString
		{
			Spans =
			{
				new Span { Text = "Takemichi Store · by Takemichi Games · " },
				Link("Grupo no Telegram", Constants.Links.Telegram),
				new Span { Text = "\nBaseado no " },
				Link("Apps2Samsung", Constants.Links.SourceCode),
				new Span { Text = " (código aberto " },
				Link("GPL-3.0", Constants.Links.License),
				new Span { Text = ")" },
			},
		};
	}

	private static Span Link(string text, string url)
	{
		var span = new Span { Text = text, TextDecorations = TextDecorations.Underline };
		span.GestureRecognizers.Add(new TapGestureRecognizer { Command = new Command(async () => await LinkOpener.OpenAsync(url)) });
		return span;
	}
}

/// <summary>Opens a page in the browser; a phone without one (or a cancelled chooser) just stays put.</summary>
public static class LinkOpener
{
	public static async Task OpenAsync(string url)
	{
		try { await Launcher.OpenAsync(url); }
		catch { /* no browser / cancelled */ }
	}
}
