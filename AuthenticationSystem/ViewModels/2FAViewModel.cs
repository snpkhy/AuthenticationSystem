using MahApps.Metro.Controls.Dialogs;
using System.Windows.Media.Imaging;
using AuthenticationSystem.EventAggregator;
using AuthenticationSystem.Helpers;
using AuthenticationSystem.Models;

namespace AuthenticationSystem.ViewModels;

public class _2FAViewModel : BindableBase
{
	private readonly IDialogCoordinator _dialogCoordinator;
	private string?                     _secretKey;

	#region BitmapImage? QrCode

	private BitmapImage? _qrCode;
	public BitmapImage? QrCode
	{
		get => _qrCode;
		set => SetProperty(ref _qrCode, value);
	}

	#endregion

	#region string? UserInputCode

	private string? _userInputCode;
	public string? UserInputCode
	{
		get => _userInputCode;
		set => SetProperty(ref _userInputCode, value);
	}

	#endregion

	public _2FAViewModel(IDialogCoordinator dialogCoordinator, IEventAggregator eventAggregator)
	{
		_dialogCoordinator = dialogCoordinator;
		VerifyCommand      = new DelegateCommand(Verify);
		eventAggregator.GetEvent<TwoAuthEvent>().Subscribe(OnDataReceived);
	}

	#region DelegateCommand VerifyCommand

	public DelegateCommand VerifyCommand { get; }
	private async void Verify()
	{
		if (TwoFactorAuth.ValidateCode(_secretKey!, UserInputCode!))
		{
			await _dialogCoordinator.ShowMessageAsync(this, "Успішно", "Особу підтверджено!");
		}
		else
		{
			_dialogCoordinator.ShowMessageAsync(this, "Помилка", "Особу не підтверджено!");
		}
	}

	#endregion

	private void OnDataReceived(TwoAuthData data)
	{
		_secretKey = data.SecretKey;
		QrCode     = data.QrCode;
	}
}