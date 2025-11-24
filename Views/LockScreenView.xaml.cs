using System.Windows.Controls;
using System.Windows.Input;

namespace InspireToStart.Views
{
    public partial class LockScreenView : UserControl
    {
        public LockScreenView()
        {
            InitializeComponent();
            Loaded += (s, e) => 
            {
                InputBox.Focus();
                Keyboard.Focus(InputBox);
            };
        }
    }
}
