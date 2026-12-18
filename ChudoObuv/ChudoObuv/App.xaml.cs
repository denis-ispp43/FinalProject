using System.Windows;
using ChudoObuv.Data;

namespace ChudoObuv
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            DbInitializer.Initialize();
        }
    }
}
