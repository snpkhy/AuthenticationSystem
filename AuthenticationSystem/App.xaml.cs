using System.Windows;
using AuthenticationSystem.DataBase;
using AuthenticationSystem.Views;
using MahApps.Metro.Controls.Dialogs;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace AuthenticationSystem;

/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public partial class App
{
	protected override Window CreateShell()
	{
		return Container.Resolve<MainWindow>();
	}
	protected override void OnStartup(StartupEventArgs e)
	{
		DatabaseFacade facade = new DatabaseFacade(new UserDataContext());
		facade.EnsureCreated();
		base.OnStartup(e);
	}
	protected override void RegisterTypes(IContainerRegistry containerRegistry)
	{
		containerRegistry.RegisterSingleton<IDialogCoordinator, DialogCoordinator>();
		//containerRegistry.RegisterSingleton<IEventAggregator, Prism.Events.EventAggregator>();
		containerRegistry.RegisterForNavigation<LoginView>();
		containerRegistry.RegisterForNavigation<RegistrationView>();
		containerRegistry.RegisterForNavigation<_2FAView>();
	}
}

