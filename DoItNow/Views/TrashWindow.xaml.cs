using DoItNow.ViewModels;
using System;
using System.Windows;
using System.Windows.Input;

namespace DoItNow.Views
{
    /// <summary>
    /// Ventana modal de la papelera. Lista lo eliminado y permite restaurarlo
    /// o borrarlo definitivamente sin salir de Configuración.
    /// </summary>
    public partial class TrashWindow : Window
    {
        private readonly TrashViewModel _viewModel;

        public TrashWindow(Action? onChanged = null)
        {
            InitializeComponent();

            _viewModel = new TrashViewModel(onChanged);
            DataContext = _viewModel;

            Loaded += async (_, _) => await _viewModel.LoadAsync();
        }

        private void Header_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ButtonState == MouseButtonState.Pressed)
                DragMove();
        }

        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Escape)
            {
                Close();
                e.Handled = true;
            }
        }

        private void Close_Click(object sender, RoutedEventArgs e) => Close();
    }
}
