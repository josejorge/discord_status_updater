// File: App.xaml.cs
// Description: Application entry point: wires the tray icon, main window and global error handling.
// Author: Jose-Jorge HERNANDEZ
// Company: Parlee Conseiller, Inc.
// Date: 2026-06-01
// Last edit date: 2026-12-31
// Version: 1.2.0

using System.Windows;
using DiscordStatusUpdater.Services;
using DiscordStatusUpdater.ViewModels;
using FormsApp = System.Windows.Forms.Application;

namespace DiscordStatusUpdater;

public partial class App : Application
{
    private TrayIconService? _trayService;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        FormsApp.EnableVisualStyles();

        DispatcherUnhandledException += (_, ex) =>
        {
            MessageBox.Show($"An unexpected error occurred:\n\n{ex.Exception.Message}",
                "Discord Status Updater — Error", MessageBoxButton.OK, MessageBoxImage.Error);
            ex.Handled = true;
        };

        var icon = LoadTrayIcon();
        _trayService = new TrayIconService(icon);

        var window = new MainWindow();
        window.SetTrayService(_trayService);
        MainWindow = window;

        // Wire tray actions → window / VM
        _trayService.ShowWindowRequested += (_, _) => Dispatcher.Invoke(() =>
        {
            window.Show();
            window.WindowState = WindowState.Normal;
            window.Activate();
        });

        _trayService.ExitRequested += (_, _) => Dispatcher.Invoke(() =>
            window.ForceClose());

        // Tray "Auto-detect apps": toggle the master switch, and keep the menu check mark in sync with it.
        _trayService.ToggleAutoDetectRequested += (_, _) => Dispatcher.Invoke(() =>
        {
            var vm = (MainViewModel)window.DataContext;
            vm.AutoDetectEnabled = !vm.AutoDetectEnabled;
        });
        {
            var vm = (MainViewModel)window.DataContext;
            _trayService.SetAutoDetectChecked(vm.AutoDetectEnabled);
            vm.PropertyChanged += (_, e) =>
            {
                if (e.PropertyName == nameof(MainViewModel.AutoDetectEnabled))
                    _trayService.SetAutoDetectChecked(vm.AutoDetectEnabled);
            };
        }

        _trayService.UpdateStatusRequested += (_, _) => Dispatcher.Invoke(() =>
        {
            var vm = (MainViewModel)window.DataContext;
            if (vm.UpdateActivityCommand.CanExecute(null))
                vm.UpdateActivityCommand.Execute(null);
        });

        _trayService.ClearStatusRequested += (_, _) => Dispatcher.Invoke(() =>
        {
            var vm = (MainViewModel)window.DataContext;
            if (vm.ClearActivityCommand.CanExecute(null))
                vm.ClearActivityCommand.Execute(null);
        });

        // "Start minimized to the system tray": never show the window at all. Showing it minimized does not
        // work, because the StateChanged-based hide in MainWindow leaves it on the taskbar at launch.
        // The view model (and so auto-detect) already runs: it is created with the window, not when shown.
        // The tray icon's double-click / "Open" shows the window for the first time when it is needed.
        var vm2 = (MainViewModel)window.DataContext;
        if (!vm2.StartMinimized)
            window.Show();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _trayService?.Dispose();
        base.OnExit(e);
    }

    private static System.Drawing.Icon? LoadTrayIcon()
    {
        try
        {
            var stream = GetResourceStream(new Uri("pack://application:,,,/Assets/icon.ico"))?.Stream;
            return stream != null ? new System.Drawing.Icon(stream) : null;
        }
        catch { return null; }
    }
}
