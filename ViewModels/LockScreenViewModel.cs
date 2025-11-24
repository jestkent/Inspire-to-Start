using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using InspireToStart.Models;
using InspireToStart.Services;
using System;

namespace InspireToStart.ViewModels
{
    public partial class LockScreenViewModel : ObservableObject
    {
        private readonly QuoteService _quoteService;
        
        [ObservableProperty]
        private Quote _currentQuote;

        [ObservableProperty]
        private string _userInput = string.Empty;

        [ObservableProperty]
        private bool _isError;

        [ObservableProperty]
        private bool _isTeacherLoginVisible;

        [ObservableProperty]
        private string _teacherPasscode = string.Empty;

        public event Action? RequestUnlock;
        public event Action? RequestTeacherMode;

        public LockScreenViewModel(QuoteService quoteService)
        {
            _quoteService = quoteService;
            _currentQuote = _quoteService.GetRandomQuote();
        }

        partial void OnUserInputChanged(string value)
        {
            ValidateInput(value);
        }

        private void ValidateInput(string input)
        {
            if (string.IsNullOrEmpty(_currentQuote.Text)) return;

            if (_currentQuote.Text.Equals(input, StringComparison.Ordinal))
            {
                IsError = false;
                RequestUnlock?.Invoke();
            }
            else if (_currentQuote.Text.StartsWith(input, StringComparison.Ordinal))
            {
                IsError = false;
            }
            else
            {
                IsError = true;
            }
        }

        [RelayCommand]
        private void ShowTeacherLogin()
        {
            IsTeacherLoginVisible = !IsTeacherLoginVisible;
            TeacherPasscode = string.Empty;
        }

        [RelayCommand]
        private void SubmitPasscode()
        {
            // This will be handled by MainViewModel or we can validate here if we had SettingsService.
            // For better separation, let's fire an event with the passcode.
            // But MainViewModel has the SettingsService. 
            // Actually, let's just fire RequestTeacherMode and let MainViewModel handle the auth logic?
            // Or better, pass the passcode in the event.
            // However, to keep it simple, I'll inject SettingsService here too or just let MainViewModel handle the transition.
            // Let's fire an event.
            RequestTeacherMode?.Invoke();
        }
    }
}
