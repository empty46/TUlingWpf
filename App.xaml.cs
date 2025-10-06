using System.Configuration;
using System.Data;
using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using TUlingWpf.ViewModels;
using TUlingWpf.Views;

namespace TUlingWpf
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        public new static App? Current = (App)Application.Current;
        public IServiceProvider? Service { get; private set; }

        public App()
        {
            Service = ConfigureServices();
            this.InitializeComponent();
        }

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            //启动主窗体
            Service.GetService<MainWindow>()?.Show();
        }

        private IServiceProvider? ConfigureServices()
        {
            var services = new ServiceCollection();

            //注入UI
            services.AddSingleton<MainWindow>();
            services.AddSingleton<MainWindowViewModel>();
            services.AddSingleton<LoginView>();
            services.AddSingleton<LoginViewModel>();

            return services.BuildServiceProvider();
        }
    }
}