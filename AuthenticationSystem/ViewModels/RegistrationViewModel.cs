using AuthenticationSystem.DataBase;
using AuthenticationSystem.Helpers;
using AuthenticationSystem.Models;
using MahApps.Metro.Controls.Dialogs;

namespace AuthenticationSystem.ViewModels;

public class RegistrationViewModel : BindableBase
{
	private readonly IRegionManager     _regionManager;
	private readonly IDialogCoordinator _dialogCoordinator;

	#region string? Name

	private string? _name;
	public string? Name
	{
		get => _name;
		set => SetProperty(ref _name, value);
	}

	#endregion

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

	public RegistrationViewModel(IRegionManager regionManager, IDialogCoordinator dialogCoordinator)
	{
		_regionManager       = regionManager;
		_dialogCoordinator   = dialogCoordinator;
		GoToLoginViewCommand = new DelegateCommand(GoToLoginView);
		RegisterCommand      = new DelegateCommand(Register);
	}

	#region DelegateCommand GoToLoginViewCommand

	public DelegateCommand GoToLoginViewCommand { get; }
	private void GoToLoginView()
	{
		_regionManager.RequestNavigate("ContentRegion", "LoginView");
	}

	#endregion

	#region DelegateCommand RegisterCommand

	public DelegateCommand RegisterCommand { get; }
	private async void Register()
	{
		if (string.IsNullOrEmpty(Name) || string.IsNullOrEmpty(Password))
		{
			await _dialogCoordinator.ShowMessageAsync(this, "Помилка", "Ім'я або пароль не можуть бути пусті!");
		}

		if (!EmailValidator.IsValidEmail(Email!))
		{
			await _dialogCoordinator.ShowMessageAsync(this, "Помилка", "Пошта введена не правильно! Спробуйте ще раз.");
			return;
		}

		using (var userDataContext = new UserDataContext())
		{
			var newUser = new User
			{
				Name       = Name,
				Email      = Email,
				Password   = Password,
				TwoAuthKey = TwoFactorAuth.GenerateSecretKey()
			};

			userDataContext.Users.Add(newUser);
			userDataContext.SaveChanges();

			await _dialogCoordinator.ShowMessageAsync(this, "Успішно", "Користувач успішно зареєстрований!");
		}
	}

	#endregion
}