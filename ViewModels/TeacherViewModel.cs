using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using InspireToStart.Models;
using InspireToStart.Services;
using System.Collections.ObjectModel;
using System.Linq;

namespace InspireToStart.ViewModels
{
    public partial class TeacherViewModel : ObservableObject
    {
        private readonly QuoteService _quoteService;
        private readonly SettingsService _settingsService;
        private readonly StartupService _startupService;

        [ObservableProperty]
        private ObservableCollection<Quote> _quotes;

        [ObservableProperty]
        private string _newQuoteText = string.Empty;

        [ObservableProperty]
        private string _newQuoteAuthor = string.Empty;

        [ObservableProperty]
        private string _currentPasscode;

        [ObservableProperty]
        private bool _isStartupEnabled;

        public event System.Action? RequestClose;

        public TeacherViewModel(QuoteService quoteService, SettingsService settingsService, StartupService startupService)
        {
            _quoteService = quoteService;
            _settingsService = settingsService;
            _startupService = startupService;

            _quotes = new ObservableCollection<Quote>(_quoteService.GetAllQuotes());
            _currentPasscode = _settingsService.CurrentSettings.TeacherPasscode;
            _isStartupEnabled = _startupService.IsStartupEnabled();
        }

        [RelayCommand]
        private void AddQuote()
        {
            if (string.IsNullOrWhiteSpace(NewQuoteText)) return;

            var quote = new Quote { Text = NewQuoteText, Author = NewQuoteAuthor };
            _quoteService.AddQuote(quote);
            Quotes.Add(quote);

            NewQuoteText = string.Empty;
            NewQuoteAuthor = string.Empty;
        }

        [RelayCommand]
        private void RemoveQuote(Quote quote)
        {
            if (quote == null) return;
            _quoteService.RemoveQuote(quote);
            Quotes.Remove(quote);
        }

        [RelayCommand]
        private void SaveSettings()
        {
            _settingsService.UpdatePasscode(CurrentPasscode);
            _startupService.SetStartup(IsStartupEnabled);
        }

        [RelayCommand]
        private void Exit()
        {
            RequestClose?.Invoke();
        }
    }
}
