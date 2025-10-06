using Microsoft.Extensions.DependencyInjection;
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
using TUlingWpf.ViewModels;
using TUlingWpf.Views;

namespace TUlingWpf
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            DataContext = App.Current?.Service?.GetService<MainWindowViewModel>();
            InitLoginView();
        }

        private void InitLoginView()
        {
            MainView.Content = App.Current?.Service?.GetService<LoginView>();
            //登录成功则跳转
        }

        private void MainWindow_OnMouseMove(object sender, MouseEventArgs e)
        {
            if (e.OriginalSource is TextBox || e.OriginalSource is PasswordBox)
            {
                return;
            }

            if (e.LeftButton == MouseButtonState.Pressed)
            {
                this.DragMove(); // 触发窗体拖动
            }
        }
    }
}