using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Data.Core;
using Avalonia.Data.Core.Plugins;
using Avalonia.Markup.Xaml;
using MVC.Models;
using MVC.ViewModels;
using MVC.Views;
using System;
using System.Linq;
using System.Threading.Tasks;
using Velopack;
using Velopack.Sources;

namespace MVC
{

    public partial class App : Application
    {
        public static TopLevel TopLevel { get; private set; }
        public override void Initialize()
        {
            AvaloniaXamlLoader.Load(this);
        }

        public override void OnFrameworkInitializationCompleted()
        {
            if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
            {
                //DisableAvaloniaDataAnnotationValidation();
                desktop.MainWindow = new MainWindow
                {
                    DataContext = new MainWindowViewModel(),
                };
                TopLevel = TopLevel.GetTopLevel(desktop.MainWindow);
                desktop.MainWindow.Opened += async (_, _) => await VerifyUpdatesAsync();
            }

            base.OnFrameworkInitializationCompleted();
        }

        private async Task VerifyUpdatesAsync()
        {
            try
            {
                var src = new GithubSource("https://github.com/TomB-Git/MVC_MultiVideoConverter", null, false);
                var manager = new UpdateManager(src);

                if (!manager.IsInstalled) return;

                var newVersion = await manager.CheckForUpdatesAsync();
                if (newVersion != null) return;

                await manager.DownloadUpdatesAsync(newVersion);
                manager.ApplyUpdatesAndRestart(newVersion);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur lors de la vérification des mises à jour : {ex.Message}");
            }
        }

        /*private void DisableAvaloniaDataAnnotationValidation()
        {
            // Get an array of plugins to remove
            var dataValidationPluginsToRemove =
                BindingPlugins.DataValidators.OfType<DataAnnotationsValidationPlugin>().ToArray();

            // remove each entry found
            foreach (var plugin in dataValidationPluginsToRemove)
            {
                BindingPlugins.DataValidators.Remove(plugin);
            }
        }*/
    }
}