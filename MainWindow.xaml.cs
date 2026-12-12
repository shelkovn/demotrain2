using lab9.DB;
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

namespace lab9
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

        private void AuthButton_Click(object sender, RoutedEventArgs e)
        {
            string login = LoginBox.Text;
            if (string.IsNullOrEmpty(login))
            {
                MessageBox.Show("Введите логин");
                return;
            }
            using (ShelkovnDe9Context context = new ShelkovnDe9Context())
            {
                if (!context.Users.Any(u => u.Login == login))
                {
                    MessageBox.Show("Логин не найден");
                }
                GlobalVars.currentuser = context.Users.First(u => u.Login == login);
            }
            BrowsingWindow window = new BrowsingWindow();
            window.Show();
            this.Close();
        }
    }
}