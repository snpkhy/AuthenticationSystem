using System.Windows.Media.Imaging;

namespace AuthenticationSystem.Models;

public class TwoAuthData
{
	public string?      SecretKey { get; set; }
	public BitmapImage? QrCode    { get; set; }
}
