using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Pipes;
using System.Linq;
using System.Threading;

namespace ModernFlyouts.AppLifecycle
{
    public class AppLifecycleManager
    {
        /// <summary>
        /// This constant allows us to distinguish between beta and stable releases and will helps us to enable/disable features for a certain build.<br/>
        /// This value could be changed by adding or removing '-beta' suffix to the app version in the *.csproj.<br/>
        /// <strong>For example:</strong> 'x.y.z.i-beta' would make this value <see langword="true" /> and removing '-beta' would make this <see langword="false"/>.
        /// </summary>
        public const bool IsBuildBetaChannel =
#if BETA
            true;
#else
            false;

#endif

        #region App activation & Single instancing

        private static readonly Mutex mutex = new(true, Program.AppName);

        /// <summary>
        /// Starts the application as single instance and redirects the command line arguments from subsequent instances to the first instance.
        /// </summary>
        /// <param name="args">Commandline arguments to process or pass to the first instance.</param>
        /// <param name="action">The action to perform after the first instance has been initialized.</param>
        public static void StartApplication(string[] args, Action action)
        {
            if (mutex.WaitOne(TimeSpan.Zero, true))
            {
                ProcessCommandLineArgs(args);

                CreateRemoteService(Program.AppName);

                action();
            }
            else
            {
                SignalFirstInstance(Program.AppName, args);
            }
        }

        private static async void CreateRemoteService(string channelName)
        {
            using NamedPipeServerStream pipeServer = new(channelName, PipeDirection.In, 1, PipeTransmissionMode.Byte, PipeOptions.Asynchronous | PipeOptions.CurrentUserOnly);
            while (true)
            {
                await pipeServer.WaitForConnectionAsync().ConfigureAwait(false);
                StreamReader reader = new(pipeServer);
                var rawArgs = await reader.ReadToEndAsync();

                IList<string> args = rawArgs.Split(JumpListHelper.arg_delimiter);

                ProcessCommandLineArgs(args, false);

                pipeServer.Disconnect();
            }
        }

        public static void ProcessCommandLineArgs(IList<string> args, bool isFirstInstance = true)
        {
            // FullTrustProcessLauncher may include activation arguments of its own.
            var command = args.FirstOrDefault(a => a.StartsWith("/", StringComparison.Ordinal))?.ToLowerInvariant();
            switch (command)
            {
                case null:
                    if (!isFirstInstance)
                        Program.RunCommand(RunCommandType.ShowSettings);
                    break;
                case "/start":
                    break;
                case "/win10":
                    Program.ApplyStyle(DefaultFlyout.Windows10);
                    break;
                case "/win11":
                    Program.ApplyStyle(DefaultFlyout.Windows11);
                    break;
                case "/modern":
                    Program.ApplyStyle(DefaultFlyout.ModernFlyouts);
                    break;
                case "/system":
                    Program.ApplyStyle(DefaultFlyout.WindowsDefault);
                    break;
                case "/none":
                    Program.ApplyStyle(DefaultFlyout.None);
                    break;
                case JumpListHelper.arg_settings:
                    Program.RunCommand(RunCommandType.ShowSettings);
                    break;
                case JumpListHelper.arg_restore:
                case JumpListHelper.arg_exit:
                    if (isFirstInstance)
                        Environment.Exit(0);
                    Program.RunCommand(command == JumpListHelper.arg_restore
                        ? RunCommandType.RestoreDefault : RunCommandType.SafeExit);
                    break;
                case JumpListHelper.arg_appupdated:
                    Program.RunCommand(RunCommandType.AppUpdated);
                    break;
            }
        }

        private static void SignalFirstInstance(string channelName, string[] args)
        {
            string rawArgs = string.Empty;
            foreach (var arg in args)
            {
                rawArgs += arg + JumpListHelper.arg_delimiter;
            }

            using NamedPipeClientStream pipeClient = new(".", channelName, PipeDirection.Out);
            pipeClient.Connect(3000);

            StreamWriter writer = new(pipeClient) { AutoFlush = true };
            writer.Write(rawArgs);
            writer.Flush();
            writer.Close();
            pipeClient.Dispose();

            Environment.Exit(0);
        }

        #endregion

        /// <summary>
        /// 😠 You did your best application. Now, <strong>prepare to die!</strong> <i>*pew*</i> <i>*pew*</i> <i>*pew*</i>.
        /// </summary>
        /// <remarks>
        /// There was an issue where the <see cref="mutex"/> still being held by this instance which prevented the app from restarting after an update.
        /// So, after registering for restart, we also have to release the <see cref="mutex"/>.
        /// </remarks>
        public static void PrepareToDie()
        {
            mutex.ReleaseMutex();
            mutex.Dispose();
        }
    }
}
