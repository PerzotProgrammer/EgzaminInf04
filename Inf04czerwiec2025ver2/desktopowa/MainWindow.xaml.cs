using konsolowa;
using Microsoft.Win32;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace desktopowa
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Szyfruj_OnClick(object sender, RoutedEventArgs e)
        {
            int klucz;
            if (!int.TryParse(TbKlucz.Text, out klucz)) klucz = 0;

            TblkWyjscie.Text = Cezar.Szyfruj(TbTresc.Text, klucz);
        }

        private void ZapiszDoPliku_OnClick(object sender, RoutedEventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();

            if (sfd.ShowDialog() != true) return;

            using StreamWriter sw = new StreamWriter(sfd.OpenFile());
            sw.WriteLine(TblkWyjscie.Text);
        }
    }
}