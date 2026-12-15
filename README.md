# AuthenticationSystem

A Windows desktop app that implements sign-up and sign-in with **two-factor authentication (TOTP)**: after the password, the user scans a QR code with Google Authenticator, Microsoft Authenticator or any other TOTP app and enters the 6-digit code.

## Features

- **Registration and login** with input validation (required fields, email format).
- **TOTP two-factor authentication.** Each user gets a Base32 secret on registration. On login the app renders an `otpauth://` QR code and verifies the 6-digit one-time code with [Otp.NET](https://github.com/kspearrin/Otp.NET).
- **Local user store** in SQLite through Entity Framework Core.
- **MVVM with Prism.** Views are swapped through Prism regions, and the login and 2FA screens talk through the event aggregator.
- **Modern UI** with MahApps.Metro dialogs and styles.
- **Experimental webcam capture.** `FFmpeg/` contains a reader, decoder and frame converter built on FFmpeg.AutoGen that grabs frames from a DirectShow camera. It is a groundwork for face-based verification and is switched off in the current build.

## Tech stack

| Area | Technology |
|---|---|
| UI | WPF (.NET 9), [MahApps.Metro](https://mahapps.com) |
| Architecture | MVVM with [Prism](https://prismlibrary.com) (Unity container, regions, event aggregator) |
| 2FA | [Otp.NET](https://github.com/kspearrin/Otp.NET) (TOTP), [QRCoder](https://github.com/codebude/QRCoder) |
| Storage | SQLite via Entity Framework Core 9 |
| Video (experimental) | [FFmpeg.AutoGen](https://github.com/Ruslan-B/FFmpeg.AutoGen), SkiaSharp |

## Getting started

Requirements: Windows 10/11 and the [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0).

```powershell
git clone https://github.com/snpkhy/AuthenticationSystem.git
cd AuthenticationSystem
dotnet run --project AuthenticationSystem
```

The SQLite database (`DataBase.db`) is created next to the executable on first run.

1. **Register** with a name, email and password.
2. **Log in.** The app shows a QR code: scan it with your authenticator app.
3. **Enter the 6-digit code** from the app to finish signing in.

## Project structure

```
AuthenticationSystem/
├── Views/            Login, Registration, 2FA and the main window (XAML)
├── ViewModels/       One view model per view (Prism BindableBase)
├── Helpers/          TwoFactorAuth (secret, QR code, code check), EmailValidator
├── DataBase/         EF Core context (SQLite)
├── Models/           User, TwoAuthData
├── EventAggregator/  TwoAuthEvent: hands the secret from login to the 2FA screen
├── FFmpeg/           Experimental camera reader/decoder/frame converter
└── Utils/            File logger
```

## Sign-in flow

```
Registration ──▶ user + TOTP secret saved to SQLite
Login (email + password) ──▶ QR code (otpauth://totp/...) ──▶ authenticator app
                         ──▶ 6-digit code ──▶ Otp.NET verify ──▶ signed in
```

## Roadmap

- Hash passwords with a slow KDF (PBKDF2 or Argon2) instead of storing them as entered.
- Show the QR code only once, at registration, and add recovery codes.
- Finish camera capture and add face verification as a third factor.
