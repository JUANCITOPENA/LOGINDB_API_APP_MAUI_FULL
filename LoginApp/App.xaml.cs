using Microsoft.Extensions.DependencyInjection;
using LoginApp.Views;

namespace LoginApp;

public partial class App : Application
{
	public App()
	{
		InitializeComponent();
	}

	protected override Window CreateWindow(IActivationState? activationState)
	{
		return new Window(new NavigationPage(new Views.ConfigPage()));
	}
}