using CommunityToolkit.Mvvm.ComponentModel;
using InspireToStart.Services;
using System.Windows;

namespace InspireToStart.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        private readonly QuoteService _quoteService;
        private readonly SettingsService _settingsService;
        private readonly StartupService _startupService;

        [ObservableProperty]
        private ObservableObject _currentViewModel;

        public MainViewModel()
        {
            _quoteService = new QuoteService();
            _settingsService = new SettingsService();
            _startupService = new StartupService();

            ShowLockScreen();
        }

        private void ShowLockScreen()
        {
            var vm = new LockScreenViewModel(_quoteService);
            vm.RequestUnlock += OnUnlockRequested;
            vm.RequestTeacherMode += () => OnTeacherModeRequested(vm);
            CurrentViewModel = vm;
        }

        private void OnUnlockRequested()
        {
            ((App)Application.Current).IsUnlocked = true;
            Application.Current.Shutdown();
        }

        private void OnTeacherModeRequested(LockScreenViewModel vm)
        {
            if (_settingsService.ValidatePasscode(vm.TeacherPasscode))
            {
                ShowTeacherMode();
            }
            else
            {
                // Ideally show error on VM
                // For now we can just clear the passcode or do nothing
                vm.TeacherPasscode = string.Empty; 
                // In a real app, we'd set an error message property on the VM
            }
        }

        private void ShowTeacherMode()
        {
            var vm = new TeacherViewModel(_quoteService, _settingsService, _startupService);
            vm.RequestClose += ShowLockScreen;
            CurrentViewModel = vm;
        }
    }
}
