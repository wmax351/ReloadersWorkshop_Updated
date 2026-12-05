using Microsoft.Extensions.DependencyInjection;

namespace ReloadersWorkShop.Companion;

public partial class App : Application
{
	public App()
	{
		InitializeComponent();
	}

	protected override Window CreateWindow(IActivationState? activationState)
	{
		ContentPage splash = new()
		{
			BackgroundColor = Colors.Black,
			Content = new Image { Source = "workshop.jpg", Aspect = Aspect.AspectFit }
		};
		Window window = new(splash);
		bool started = false;
		splash.Appearing += async (_, _) =>
		{
			if (started) return;
			started = true;
			await Task.Delay(1200);
			if (window.Page == splash) window.Page = new AppShell();
		};
		return window;
	}
}