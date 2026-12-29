using ModernFlyouts.AppLifecycle;
using ModernFlyouts.Core.Interop;
using ModernFlyouts.Helpers;
using System;
using System.Reflection;
using System.Threading;

namespace ModernFlyouts
{
    public class Program
    {
        public const string AppName = "ModernFlyouts";
        public const string AppHostName = "ModernFlyouts";

        [STAThread]
        private static void Main(string[] args)
        {
            AppDomain.CurrentDomain.UnhandledException += (_, e) =>
            {
                if (e.ExceptionObject is Exception exception)
                    WriteCrashLog(exception);
            };

            Thread thread = new(() => {
                AppLifecycleManager.StartApplication(args, () =>
                {
                    InitializePrivateUseClasses();

                    AppDataMigration.Perform();

                    NativeFlyoutHandler.Instance = new NativeFlyoutHandler();
                    NativeFlyoutHandler.Instance.Initialize();

                    LocalizationHelper.Initialize();

                    var app = new App();
                    app.Run();
                });
            });

            //If you lauch directly from the host bridge it won't be STA.
            thread.SetApartmentState(ApartmentState.STA);
            thread.Start();
        }

        private static void WriteCrashLog(Exception error)
        {
            try
            {
                var folder = System.IO.Path.Combine(Environment.GetFolderPath(
                    Environment.SpecialFolder.LocalApplicationData), "Komorebi-Luna", AppName);
                System.IO.Directory.CreateDirectory(folder);
                using var log = System.IO.File.CreateText(System.IO.Path.Combine(folder, "last-error.log"));
                log.WriteLine($"{DateTimeOffset.Now:O} {AppVersion} {Environment.OSVersion}");
                for (; error != null; error = error.InnerException)
                {
                    log.WriteLine($"{error.GetType().FullName} 0x{error.HResult:X8}");
                    log.WriteLine(error.StackTrace);
                }
            }
            catch (Exception) { /* A logging failure must not mask the original error. */ }
        }

        internal static void ApplyStyle(DefaultFlyout style)
        {
            void Apply()
            {
                var handler = FlyoutHandler.Instance;
                handler.DefaultFlyout = style;
                AppDataHelper.DefaultFlyout = style;
                if (style is DefaultFlyout.Windows10 or DefaultFlyout.Windows11 or DefaultFlyout.ModernFlyouts)
                    handler.ProcessFlyoutTrigger(new() { TriggerType = FlyoutTriggerType.Volume });
            }

            if (FlyoutHandler.HasInitialized)
                System.Windows.Application.Current.Dispatcher.InvokeAsync(Apply);
            else
                FlyoutHandler.Initialized += (_, _) => Apply();
        }

        internal static void RunCommand(RunCommandType runCommandType)
        {
            switch (runCommandType)
            {
                case RunCommandType.ShowSettings:
                    {
                        if (FlyoutHandler.HasInitialized)
                        {
                            FlyoutHandler.ShowSettingsWindow();
                        }
                        else
                        {
                            FlyoutHandler.Initialized += (_, __) => FlyoutHandler.ShowSettingsWindow();
                        }
                        break;
                    }
                case RunCommandType.RestoreDefault:
                    {
                        NativeFlyoutHandler.Instance.VerifyNativeFlyoutCreated();
                        FlyoutHandler.SafelyExitApplication();
                        break;
                    }
                case RunCommandType.SafeExit:
                    {
                        FlyoutHandler.SafelyExitApplication();
                        break;
                    }
                case RunCommandType.AppUpdated:
                    {
                        //if (AppLifecycleManager.IsBuildBetaChannel)
                        //{
                        //    MessageBox.Show("App update successfully!", AppName);
                        //}

                        break;
                    }
                default:
                    break;
            }
        }

        public static string AppVersion
        {
            get => Assembly.GetExecutingAssembly()
                .GetCustomAttribute<AssemblyInformationalVersionAttribute>().InformationalVersion.Split('+')[0];
        }

        internal static void InitializePrivateUseClasses()
        {
#if Screenshots
            FlyoutHandler.Initialized += (_, __) => Private.ScreenshotHelper.Initialize();
#endif
        }
    }

    internal enum RunCommandType
    {
        ShowSettings = 0,
        RestoreDefault = 1,
        SafeExit = 2,
        AppUpdated = 3
    }
}
