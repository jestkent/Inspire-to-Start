# Inspire to Start

A motivational lock screen application for students.

## Overview
Inspire to Start is a Windows desktop application that launches at startup and locks the screen until the user types a displayed motivational quote correctly. It is designed to be simple, secure, and easy for teachers to manage.

## Features
- **Startup Lock**: Automatically launches and covers the screen on login.
- **Typing Challenge**: Users must type the quote exactly to unlock.
- **Visual Feedback**: Real-time highlighting of typing errors.
- **Teacher Mode**: Protected area to manage quotes and settings.
- **Secure**: Prevents closing via Alt+F4.

## Installation
1. **Prerequisites**: Ensure .NET 8 Desktop Runtime is installed on the target machine.
2. **Build**: Publish the application to a single executable or folder.
   ```bash
   dotnet publish -c Release -r win-x64 --self-contained
   ```
3. **Deploy**: Copy the published files to a permanent location (e.g., `C:\Apps\InspireToStart`).
4. **First Run**: Run `InspireToStart.exe`. It will create default `quotes.json` and `settings.json` files.
5. **Enable Startup**: Enter Teacher Mode and check "Run at Startup".

## Teacher Mode
To access Teacher Mode:
1. On the lock screen, click the "Teacher Mode" button (bottom right).
2. Enter the passcode. **Default Passcode: 1234**
3. In Teacher Mode, you can:
   - **Add/Remove Quotes**: Manage the list of motivational quotes.
   - **Change Passcode**: Update the security code.
   - **Toggle Startup**: Enable or disable the auto-start feature.

## Configuration Files
- `quotes.json`: Stores the list of quotes. Can be edited manually if needed.
- `settings.json`: Stores the passcode and startup preference.

## Troubleshooting
- **App not starting**: Check if the file path in the Registry (`HKCU\Software\Microsoft\Windows\CurrentVersion\Run`) is correct.
- **Cannot unlock**: Ensure you are typing the quote exactly, including punctuation and capitalization.
