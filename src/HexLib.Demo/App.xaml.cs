using System.Configuration;
using System.Data;
using System.Windows;
using HexLib.Demo.ViewModels;

namespace HexLib.Demo
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            var main = new MainWindow
            {
                DataContext = new MainVm()
            };

            main.Show();
        }
    }
}
