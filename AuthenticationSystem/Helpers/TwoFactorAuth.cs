using OtpNet;
using QRCoder;
using System.Drawing;
using System.IO;
using System.Windows.Media.Imaging;

namespace AuthenticationSystem.Helpers;

public static class TwoFactorAuth
{
	public static string GenerateSecretKey()
	{
		var key = KeyGeneration.GenerateRandomKey(20);
		return Base32Encoding.ToString(key);
	}
	public static BitmapImage GenerateQrCode(string secretKey, string userEmail)
	{
		string issuer = "AuthenticationSystem";
		string uri = $"otpauth://totp/{issuer}:{userEmail}?secret={secretKey}&issuer={issuer}&digits=6";
		
		QRCodeGenerator qrCodeGenerator = new QRCodeGenerator();
		QRCodeData qrCodeData = qrCodeGenerator.CreateQrCode(uri, QRCodeGenerator.ECCLevel.Q);
		QRCode qrCode = new QRCode(qrCodeData);

		using (MemoryStream ms = new MemoryStream(ImageToByte(qrCode.GetGraphic(10))))
		{
			BitmapImage image = new BitmapImage();
			image.BeginInit();
			image.StreamSource = ms;
			image.CacheOption = BitmapCacheOption.OnLoad;
			image.EndInit();
			return image;
		}
	}
	private static byte[] ImageToByte(Image img)
	{
		ImageConverter converter = new ImageConverter();
		return (byte[])converter.ConvertTo(img, typeof(byte[]))!;
	}
	public static bool ValidateCode(string secretKey, string userInputCode)
	{
		var totp = new Totp(Base32Encoding.ToBytes(secretKey));
		return totp.VerifyTotp(userInputCode, out _);
	}
}