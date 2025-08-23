using System.Windows;

namespace GUI
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            // DAOs typically lazy-load from Storage<T>. Nothing else needed here yet.
        }

        protected override void OnExit(ExitEventArgs e)
        {
            // If DAOs persist on each mutation (recommended), nothing to do.
            // If you add an explicit SaveAll later, call it here.
            base.OnExit(e);
        }
    }
}
