using System.ComponentModel;
using System.Windows;

namespace InspireToStart.Views
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            Closing += OnClosing;
        }

        private void OnClosing(object? sender, CancelEventArgs e)
        {
            var app = (App)Application.Current;
            if (!app.IsUnlocked)
            {
                e.Cancel = true;
            }
        }
    }
}
