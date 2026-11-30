using System.IO;
using System.Windows;
using System.Windows.Threading;
using Questify.Data;
using Questify.Services;
using Questify.ViewModels;
using Questify.Views;

namespace Questify
{
    public partial class App : Application
    {
        private static Mutex? _singleInstanceMutex;

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            _singleInstanceMutex = new Mutex(true, @"Local\Questify.SingleInstance", out var isFirst);
            if (!isFirst)
            {
                MessageBox.Show("Questify가 이미 실행 중입니다.", "Questify",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                Shutdown();
                return;
            }

            DispatcherUnhandledException += OnDispatcherUnhandledException;
            AppDomain.CurrentDomain.UnhandledException += (_, args) =>
                WriteErrorLog(args.ExceptionObject as Exception);

            try
            {
                DatabaseService.Initialize();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"데이터베이스를 열 수 없습니다.\n\n{ex.Message}", "Questify",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                Shutdown(1);
                return;
            }

            var viewModel = new MainViewModel(new DatabaseService(), new DialogService());
            var window = new MainWindow(viewModel);
            MainWindow = window;
            window.Show();
        }

        protected override void OnExit(ExitEventArgs e)
        {
            _singleInstanceMutex?.Dispose();
            base.OnExit(e);
        }

        /// <summary>예기치 못한 오류를 %AppData%\Questify\error.log 에 남긴다.</summary>
        private static void WriteErrorLog(Exception? ex)
        {
            if (ex == null) return;
            try
            {
                Directory.CreateDirectory(AppDbContext.DataFolder);
                File.AppendAllText(Path.Combine(AppDbContext.DataFolder, "error.log"),
                    $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {ex}\n\n");
            }
            catch
            {
                // 로그 기록 실패는 무시
            }
        }

        private static void OnDispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
        {
            WriteErrorLog(e.Exception);
            MessageBox.Show($"예상치 못한 오류가 발생했습니다.\n\n{e.Exception.Message}", "Questify",
                MessageBoxButton.OK, MessageBoxImage.Error);
            e.Handled = true;
        }
    }
}
