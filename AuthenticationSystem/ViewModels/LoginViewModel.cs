using AuthenticationSystem.DataBase;
using AuthenticationSystem.Helpers;
using MahApps.Metro.Controls.Dialogs;
using System.Windows.Media.Imaging;
using AuthenticationSystem.EventAggregator;
using AuthenticationSystem.Models;

namespace AuthenticationSystem.ViewModels;

public class LoginViewModel : BindableBase
{
	private readonly IRegionManager     _regionManager;
	private readonly IDialogCoordinator _dialogCoordinator;
	private readonly IEventAggregator   _eventAggregator;

	#region string? Email

	private string? _email;
	public string? Email
	{
		get => _email;
		set => SetProperty(ref _email, value);
	}

	#endregion

	#region public string? Password

	private string? _password;
	public string? Password
	{
		get => _password;
		set => SetProperty(ref _password, value);
	}

	#endregion

	public LoginViewModel(IRegionManager regionManager, IDialogCoordinator dialogCoordinator, IEventAggregator eventAggregator)
	{
		_regionManager              = regionManager;
		_dialogCoordinator          = dialogCoordinator;
		_eventAggregator            = eventAggregator;
		GoToRegistrationViewCommand = new DelegateCommand(GoToRegistrationView);
		LoginCommand                = new DelegateCommand(Login);
	}

	#region DelegateCommand GoToRegistrationViewCommand

	public DelegateCommand GoToRegistrationViewCommand { get; }
	private void GoToRegistrationView()
	{  
		_regionManager.RequestNavigate("ContentRegion", "RegistrationView");
	}

	#endregion

	#region DelegateCommand LoginCommand

	public DelegateCommand LoginCommand { get; }
	private async void Login()
	{
		if (string.IsNullOrEmpty(Email) || string.IsNullOrEmpty(Password))
		{
			await _dialogCoordinator.ShowMessageAsync(this, "Помилка", "Ім'я або пароль не можуть бути пусті!");
		}

		if (!EmailValidator.IsValidEmail(Email!))
		{
			await _dialogCoordinator.ShowMessageAsync(this, "Помилка", "Пошта введена не правильно! Спробуйте ще раз.");
			return;
		}

		using var userDataContext = new UserDataContext();
		var user = userDataContext.Users.FirstOrDefault(u => u.Email == Email && u.Password == Password);
		if (user != null)
		{
			await _dialogCoordinator.ShowMessageAsync(this, "Успішно", "Користувача успішно знайдено!");

			BitmapImage qrCode = TwoFactorAuth.GenerateQrCode(user.TwoAuthKey!, Email!);
			_regionManager.RequestNavigate("ContentRegion", "_2FAView");
			_eventAggregator.GetEvent<TwoAuthEvent>().Publish(new TwoAuthData { SecretKey = user.TwoAuthKey, QrCode = qrCode });
		}
		else
		{
			await _dialogCoordinator.ShowMessageAsync(this, "Помилка", "Такого користувача не існує!");
		}
	}

	#endregion
}