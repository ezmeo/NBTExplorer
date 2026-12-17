using System;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using NBTExplorer.Windows;

namespace NBTExplorer
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main (string[] args)
        {
            Application.ThreadException += AppThreadFailureHandler;
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);

            AppDomain.CurrentDomain.UnhandledException += AppDomainFailureHandler;

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }

        public static void StaticInitFailure (Exception e)
        {
            //Console.WriteLine("Static Initialization Failure:");

            Exception original = e;
            while (e != null) {
                Console.WriteLine(e.Message);
                Console.WriteLine(e.StackTrace);
                e = e.InnerException;
            }

            MessageBox.Show(Properties.Resources.ErrorStaticInit + original.Message);
            Application.Exit();
        }

        private static void AppThreadFailureHandler (object sender, ThreadExceptionEventArgs e)
        {
            ProcessException(e.Exception);
        }

        private static void AppDomainFailureHandler (object sender, UnhandledExceptionEventArgs e)
        {
            if (e.ExceptionObject is Exception)
                ProcessException(e.ExceptionObject as Exception);
            else if (e.IsTerminating) {
                MessageBox.Show(Properties.Resources.ErrorUnhandledException + e.ExceptionObject.GetType().FullName,
                    Properties.Resources.ErrorTitle, MessageBoxButtons.OK, MessageBoxIcon.Error);
                Application.Exit();
            }
        }

        private static void ProcessException (Exception ex)
        {
            if (IsMissingSubstrate(ex)) {
                MessageBox.Show(string.Format(Properties.Resources.ErrorMissingDependency,"Substrate"), 
                    Properties.Resources.ErrorTitle, MessageBoxButtons.OK, MessageBoxIcon.Error);
                Application.Exit();
                return;
            }

            if (IsMissingNBTModel(ex)) {
                MessageBox.Show(string.Format(Properties.Resources.ErrorMissingDependency,"NBTModel"),
                    Properties.Resources.ErrorTitle, MessageBoxButtons.OK, MessageBoxIcon.Error);
                Application.Exit();
                return;
            }

            StringBuilder errorText = new StringBuilder();
            errorText.AppendLine(Properties.Resources.ProcessExceptionMsg + ex.GetType().Name);
            errorText.AppendLine(Properties.Resources.MsgHead + ex.Message);

            Exception ix = ex;
            while (ix.InnerException != null) {
                ix = ix.InnerException;
                errorText.AppendLine();
                errorText.AppendLine(Properties.Resources.ProcessExceptionDetail + ix.GetType().Name);
                errorText.AppendLine(Properties.Resources.MsgHead + ix.Message);
            }

            try {
                string logDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "NBTExplorer");
                if (!Directory.Exists(logDir))
                    Directory.CreateDirectory(logDir);

                string logPath = Path.Combine(logDir, "error.log");
                using (var writer = new StreamWriter(logPath, true)) {
                    writer.WriteLine(Properties.Resources.ErrorLogTitle);
                    writer.WriteLine(DateTime.Now);
                    writer.WriteLine("-------");
                    writer.WriteLine(errorText);
                    writer.WriteLine("-------");

                    ix = ex;
                    while (ix != null) {
                        writer.WriteLine(ex.StackTrace);
                        writer.WriteLine("-------");
                        ix = ix.InnerException;
                    }

                    writer.WriteLine();
                }

                errorText.AppendLine();
                errorText.AppendLine(string.Format(Properties.Resources.MsgWriteErrorLog,logPath));
            }
            catch { }

            MessageBox.Show(errorText.ToString(), Properties.Resources.ErrorTitle, MessageBoxButtons.OK, MessageBoxIcon.Error);
            Application.Exit();
        }

        private static bool IsMissingSubstrate (Exception ex)
        {
            if (ex is TypeInitializationException && ex.InnerException != null)
                ex = ex.InnerException;
            if (ex is FileNotFoundException) {
                FileNotFoundException fileEx = ex as FileNotFoundException;
                if (fileEx.FileName.Contains("Substrate"))
                    return true;
            }

            return false;
        }

        private static bool IsMissingNBTModel (Exception ex)
        {
            if (ex is TypeInitializationException && ex.InnerException != null)
                ex = ex.InnerException;
            if (ex is FileNotFoundException) {
                FileNotFoundException fileEx = ex as FileNotFoundException;
                if (fileEx.FileName.Contains("NBTModel"))
                    return true;
            }

            return false;
        }
    }
}
