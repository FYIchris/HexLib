using HexLib.Demo.ViewModels;
using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.Timers;
using System.Windows;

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
