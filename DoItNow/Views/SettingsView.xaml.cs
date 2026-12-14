using System.Windows;
using System.Windows.Controls;

namespace DoItNow.Views
{
    public partial class SettingsView : UserControl
    {
        public SettingsView()
        {
            InitializeComponent();
        }

        /// <summary>Abre la guía de IA; desde aquí no se ofrece saltar a Configuración.</summary>
        private void OpenAiGuide_Click(object sender, RoutedEventArgs e)
        {
            var guide = new AiSetupWindow
            {
                Owner = Window.GetWindow(this)
            };
            guide.ShowDialog();
        }

        /// <summary>Abre la papelera y refresca las secciones al cerrar si hubo cambios.</summary>
        private void OpenTrash_Click(object sender, RoutedEventArgs e)
        {
            var owner = Window.GetWindow(this);
            var main = owner?.DataContext as DoItNow.ViewModels.MainViewModel;

            var trash = new TrashWindow(() => main?.RefreshAfterTrash())
            {
                Owner = owner
            };
            trash.ShowDialog();
        }
    }
}
