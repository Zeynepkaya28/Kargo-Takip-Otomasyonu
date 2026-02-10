using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using DevExpress.LookAndFeel;
using DevExpress.Skins;
using DevExpress.UserSkins;

namespace kargo
    {
        internal static class Program
        {
            [STAThread]
       
        static void Main()
        {
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);

            Application.ThreadException += (sender, e) =>
            {
                MessageBox.Show(
                    e.Exception.Message + "\n\n" + e.Exception.StackTrace,
                    "THREAD EXCEPTION"
                );
            };

            AppDomain.CurrentDomain.UnhandledException += (sender, e) =>
            {
                Exception ex = e.ExceptionObject as Exception;
                MessageBox.Show(
                    ex.Message + "\n\n" + ex.StackTrace,
                    "DOMAIN EXCEPTION"
                );
            };

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1()); // başlangıç formun buysa
        }

    }
}
    





