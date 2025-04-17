using AuthenticationSystem.Utils;

namespace AuthenticationSystem.Helpers;

public static class EmailValidator
{
	public static bool IsValidEmail(string email)
	{
		var trimmedEmail = email.Trim();

		if (trimmedEmail.EndsWith("."))
		{
			return false;
		}

		try
		{
			var addr = new System.Net.Mail.MailAddress(email);
			return addr.Address == trimmedEmail;
		}
		catch (Exception ex)
		{
			Logger.LogInfo($"Email validation failed: {ex.ToString()}");
			return false;
		}
	}
}